using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities;
using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace MINHTAM_Original.Services.Implementations
{
        public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;
        private readonly ILogger<OrderService> _logger;
        private readonly IEmailService _emailService;
        private readonly ISettingService _settingService;
        private static readonly OrderStatus[] CustomerCancellableStatuses = new[]
        {
            OrderStatus.Pending,
            OrderStatus.Confirmed,
            OrderStatus.Packing,
            OrderStatus.Processing
        };
        private static readonly OrderStatus[] CustomerReturnableStatuses = new[]
        {
            OrderStatus.Delivered
        };
        private static readonly OrderStatus[] AdminCancellableStatuses = new[]
        {
            OrderStatus.Pending,
            OrderStatus.Confirmed,
            OrderStatus.Packing,
            OrderStatus.Processing,
            OrderStatus.Shipping
        };

        public OrderService(
            ApplicationDbContext context,
            ICartService cartService,
            ILogger<OrderService> logger,
            IEmailService emailService,
            ISettingService settingService)
        {
            _context = context;
            _cartService = cartService;
            _logger = logger;
            _emailService = emailService;
            _settingService = settingService;
        }

            public async Task<CreateOrderResultDTO> CreateOrderAsync(int userId, CreateOrderRequestDTO request)
            {
                try
                {
                    var selectedCartItemIds = request.SelectedCartItemIds?
                        .Where(id => id > 0)
                        .Distinct()
                        .ToList();

                    var cart = await _cartService.GetCartAsync(userId, selectedCartItemIds);
                    if (cart?.Items == null || !cart.Items.Any())
                    {
                        return new CreateOrderResultDTO
                        {
                            Success = false,
                            Message = selectedCartItemIds != null && selectedCartItemIds.Any()
                                ? "Không tìm thấy sản phẩm đã chọn trong giỏ hàng. Vui lòng thử lại."
                                : "Giỏ hàng của bạn đang trống!"
                        };
                    }

                    if (selectedCartItemIds != null && selectedCartItemIds.Any() && cart.Items.Count != selectedCartItemIds.Count)
                    {
                        return new CreateOrderResultDTO
                        {
                            Success = false,
                            Message = "Một số sản phẩm đã không còn trong giỏ hàng. Vui lòng kiểm tra lại."
                        };
                    }

                    var variantIds = cart.Items.Select(i => i.VariantId).Distinct().ToList();
                    if (!variantIds.Any())
                    {
                        return new CreateOrderResultDTO
                        {
                            Success = false,
                            Message = "Không tìm thấy phiên bản sản phẩm hợp lệ."
                        };
                    }

                    var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
                    if (user == null)
                    {
                        return new CreateOrderResultDTO
                        {
                            Success = false,
                            Message = "Không tìm thấy thông tin tài khoản."
                        };
                    }

                    var (pointsPerAmount, pointRedeemValue) = await GetLoyaltySettingsInternalAsync();

                    var variantLookup = await _context.ProductVariants
                        .Include(v => v.Product)
                        .Where(v => variantIds.Contains(v.VariantId))
                        .ToDictionaryAsync(v => v.VariantId);

                    decimal discountAmount = 0;
                    int? couponId = null;

                    if (!string.IsNullOrWhiteSpace(request.CouponCode))
                    {
                        var orderAmount = cart.SubTotal + cart.ShippingFee;
                        var couponValidation = await _cartService.ValidateCouponAsync(request.CouponCode.Trim(), orderAmount);

                        if (!couponValidation.IsValid)
                        {
                            return new CreateOrderResultDTO
                            {
                                Success = false,
                                Message = couponValidation.Message
                            };
                        }

                        discountAmount = couponValidation.DiscountAmount;
                        couponId = couponValidation.CouponId;
                    }

                    foreach (var item in cart.Items)
                    {
                        if (!variantLookup.TryGetValue(item.VariantId, out var variant))
                        {
                            return new CreateOrderResultDTO
                            {
                                Success = false,
                                Message = $"Phiên bản sản phẩm không tồn tại: {item.ProductName}"
                            };
                        }

                        if (variant.Stock < item.Quantity)
                        {
                            return new CreateOrderResultDTO
                            {
                                Success = false,
                                Message = $"Sản phẩm \"{item.ProductName}\" hiện chỉ còn {variant.Stock} sản phẩm."
                            };
                        }
                    }

                    string cityName = !string.IsNullOrWhiteSpace(request.City)
                        ? request.City
                        : LookupCityName(request.CityCode);
                    string districtName = !string.IsNullOrWhiteSpace(request.District)
                        ? request.District
                        : LookupDistrictName(request.DistrictCode);
                    string wardName = request.Ward;

                    var strategy = _context.Database.CreateExecutionStrategy();
                    return await strategy.ExecuteAsync(async () =>
                    {
                        await using var transaction = await _context.Database.BeginTransactionAsync();
                        try
                        {
                            var totalBeforeLoyalty = Math.Max(cart.SubTotal + cart.ShippingFee - discountAmount, 0);
                            var requestedPoints = Math.Max(0, request.PointsToRedeem);
                            var (appliedPoints, loyaltyDiscount) = CalculateLoyaltyRedemption(
                                requestedPoints,
                                user.LoyaltyPoints,
                                pointRedeemValue,
                                totalBeforeLoyalty);
                            var totalAmount = Math.Max(totalBeforeLoyalty - loyaltyDiscount, 0);
                            var earnedPoints = CalculateEarnedPoints(totalAmount, pointsPerAmount);

                            var order = new Order
                            {
                                OrderCode = await GenerateOrderCodeAsync(),
                                OrderDate = DateTime.Now,
                                Status = nameof(OrderStatus.Pending),
                                PaymentMethod = request.PaymentMethod.ToString(),
                                PaymentStatus = nameof(PaymentStatus.Unpaid),
                                RecipientName = request.RecipientName,
                                RecipientPhone = request.RecipientPhone,
                                ShippingAddress = request.ShippingAddress,
                                City = cityName,
                                District = districtName,
                                Ward = wardName,
                                CustomerNote = request.CustomerNote,
                                UserId = userId,
                                SubTotal = cart.SubTotal,
                                ShippingFee = cart.ShippingFee,
                                DiscountAmount = discountAmount,
                                LoyaltyDiscountAmount = loyaltyDiscount,
                                LoyaltyPointsUsed = appliedPoints,
                                LoyaltyPointsEarned = earnedPoints,
                                TotalAmount = totalAmount,
                                CouponId = couponId
                            };

                            foreach (var item in cart.Items)
                            {
                                var detail = new OrderDetail
                                {
                                    ProductId = item.ProductId,
                                    VariantId = item.VariantId,
                                    ProductName = item.ProductName,
                                    VariantInfo = $"{item.Size} {item.Color}".Trim(),
                                    ProductImage = item.ProductImage,
                                    UnitPrice = item.Price,
                                    Quantity = item.Quantity,
                                    TotalPrice = item.TotalPrice
                                };
                                order.OrderDetails.Add(detail);

                                if (variantLookup.TryGetValue(item.VariantId, out var variant))
                                {
                                    DeductInventoryForVariant(variant, item.Quantity);
                                }
                            }

                            order.OrderStatusHistories.Add(new OrderStatusHistory
                            {
                                OldStatus = OrderStatus.Pending,
                                NewStatus = OrderStatus.Pending,
                                Note = "Đơn hàng được tạo",
                                ChangedDate = DateTime.Now,
                                ChangedByUserId = userId
                            });

                            user.LoyaltyPoints = Math.Max(0, user.LoyaltyPoints - appliedPoints + earnedPoints);

                            _context.Orders.Add(order);
                            await _context.SaveChangesAsync();

                            var purchasedCartItemIds = cart.Items.Select(i => i.CartItemId).ToList();
                            if (!await _cartService.RemoveCartItemsAsync(userId, purchasedCartItemIds))
                            {
                                await _cartService.ClearCartAsync(userId);
                            }

                            await transaction.CommitAsync();

                            return new CreateOrderResultDTO
                            {
                                Success = true,
                                Message = "Đặt hàng thành công!",
                                OrderId = order.OrderId,
                                OrderCode = order.OrderCode
                            };
                        }
                        catch (Exception ex)
                        {
                            await transaction.RollbackAsync();
                            _logger.LogError(ex, "Error creating order for user {UserId}", userId);
                            return new CreateOrderResultDTO
                            {
                                Success = false,
                                Message = $"Có lỗi khi tạo đơn hàng: {ex.Message}",
                                Errors = new List<string> { ex.ToString() }
                            };
                        }
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error creating order for user {UserId}", userId);
                    return new CreateOrderResultDTO
                    {
                        Success = false,
                        Message = $"Có lỗi khi tạo đơn hàng: {ex.Message}",
                        Errors = new List<string> { ex.ToString() }
                    };
                }
            }

        // Hàm tra cứu tên từ mã code (giả lập, bạn nên thay bằng dữ liệu thực tế hoặc gọi API/dictionary)
        private string LookupCityName(string? code)
        {
            if (string.IsNullOrEmpty(code)) return "";
            return code switch
            {
                "01" => "Hà Nội",
                "79" => "TP. Hồ Chí Minh",
                _ => code
            };
        }

        private string LookupDistrictName(string? code)
        {
            if (string.IsNullOrEmpty(code)) return "";
            return code switch
            {
                "001" => "Quận Ba Đình",
                "760" => "Quận 1",
                _ => code
            };
        }

        private async Task<(int pointsPerAmount, decimal pointRedeemValue)> GetLoyaltySettingsInternalAsync()
        {
            var settings = await _settingService.GetValuesAsync(new[] { "PointsPerAmount", "PointRedeemValue" });

            settings.TryGetValue("PointsPerAmount", out var pointsPerAmountRaw);
            settings.TryGetValue("PointRedeemValue", out var pointRedeemValueRaw);

            if (!int.TryParse(pointsPerAmountRaw, out var pointsPerAmount) || pointsPerAmount <= 0)
            {
                pointsPerAmount = 10000;
            }

            if (!decimal.TryParse(pointRedeemValueRaw, out var pointRedeemValue) || pointRedeemValue <= 0)
            {
                pointRedeemValue = 1000;
            }

            return (pointsPerAmount, pointRedeemValue);
        }

        private static (int appliedPoints, decimal discountAmount) CalculateLoyaltyRedemption(
            int requestedPoints,
            int availablePoints,
            decimal redeemValue,
            decimal baseAmount)
        {
            if (requestedPoints <= 0 || availablePoints <= 0 || redeemValue <= 0 || baseAmount <= 0)
            {
                return (0, 0);
            }

            var usablePoints = Math.Min(requestedPoints, availablePoints);
            var discount = usablePoints * redeemValue;

            if (discount > baseAmount)
            {
                usablePoints = (int)Math.Floor(baseAmount / redeemValue);
                discount = usablePoints * redeemValue;
            }

            return (usablePoints, discount);
        }

        private static int CalculateEarnedPoints(decimal totalAmount, int pointsPerAmount)
        {
            if (pointsPerAmount <= 0 || totalAmount <= 0)
            {
                return 0;
            }

            return (int)Math.Floor(totalAmount / pointsPerAmount);
        }

        public async Task<OrderDetailDTO?> GetOrderDetailAsync(int orderId, int userId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.OrderStatusHistories)
                .Include(o => o.User)
                .Include(o => o.Coupon)
                .Where(o => o.OrderId == orderId && o.UserId == userId)
                .FirstOrDefaultAsync();

            if (order == null) return null;

            var statusEnum = ResolveOrderStatus(order.Status) ?? OrderStatus.Pending;
            var paymentMethodEnum = ResolveEnumValue<PaymentMethod>(order.PaymentMethod) ?? PaymentMethod.COD;
            var paymentStatusEnum = ResolveEnumValue<PaymentStatus>(order.PaymentStatus) ?? PaymentStatus.Unpaid;

            return new OrderDetailDTO
            {
                OrderId = order.OrderId,
                OrderCode = order.OrderCode,
                OrderDate = order.OrderDate,
                OrderStatus = statusEnum.ToString(),
                StatusDisplay = EnumMapper.GetDisplayName(statusEnum),
                PaymentMethod = paymentMethodEnum.ToString(),
                PaymentMethodDisplay = EnumMapper.GetDisplayName(paymentMethodEnum),
                PaymentStatus = paymentStatusEnum.ToString(),
                PaymentStatusDisplay = EnumMapper.GetDisplayName(paymentStatusEnum),
                ConfirmedDate = order.ConfirmedDate,
                ShippedDate = order.ShippedDate,
                DeliveredDate = order.DeliveredDate,
                CancelledDate = order.CancelledDate,
                RecipientName = order.RecipientName,
                RecipientPhone = order.RecipientPhone,
                ShippingAddress = order.ShippingAddress,
                Ward = order.Ward,
                District = order.District,
                City = order.City,
                CustomerNote = order.CustomerNote,
                AdminNote = order.AdminNote,
                SubTotal = order.SubTotal,
                DiscountAmount = order.DiscountAmount,
                LoyaltyDiscountAmount = order.LoyaltyDiscountAmount,
                LoyaltyPointsUsed = order.LoyaltyPointsUsed,
                LoyaltyPointsEarned = order.LoyaltyPointsEarned,
                ShippingFee = order.ShippingFee,
                TotalAmount = order.TotalAmount,
                UserId = order.UserId,
                CustomerEmail = order.User?.Email ?? "",
                CustomerName = order.User?.FullName ?? "",
                CustomerPhone = order.RecipientPhone,
                CouponId = order.CouponId,
                CouponCode = order.Coupon?.CouponCode,
                Items = order.OrderDetails.Select(od => new OrderItemDTO
                {
                    OrderDetailId = od.OrderDetailId,
                    ProductId = od.ProductId,
                    VariantId = od.VariantId,
                    ProductName = od.ProductName,
                    VariantInfo = od.VariantInfo,
                    ProductImage = od.ProductImage,
                    ProductSKU = "",
                    Size = "",
                    Color = "",
                    UnitPrice = od.UnitPrice,
                    Quantity = od.Quantity,
                    TotalPrice = od.TotalPrice
                }).ToList(),
                OrderItems = order.OrderDetails.Select(od => new OrderItemDTO
                {
                    OrderDetailId = od.OrderDetailId,
                    ProductId = od.ProductId,
                    VariantId = od.VariantId,
                    ProductName = od.ProductName,
                    VariantInfo = od.VariantInfo,
                    ProductImage = od.ProductImage,
                    ProductSKU = "",
                    Size = "",
                    Color = "",
                    UnitPrice = od.UnitPrice,
                    Quantity = od.Quantity,
                    TotalPrice = od.TotalPrice
                }).ToList(),
                StatusHistory = order.OrderStatusHistories
                    .OrderByDescending(h => h.ChangedDate)
                    .Select(history => new OrderStatusHistoryDTO
                    {
                        HistoryId = history.HistoryId,
                        OldStatus = history.OldStatus.ToString(),
                        NewStatus = history.NewStatus.ToString(),
                        Note = history.Note,
                        ChangedDate = history.ChangedDate,
                        ChangedByUserId = history.ChangedByUserId
                    })
                    .ToList()
            };
        }

        public async Task<PagedResultDTO<OrderListDTO>> GetUserOrdersAsync(int userId, OrderFilterDTO filter)
        {

            // Chỉ lấy OrderDetails khi thực sự cần, không Include toàn bộ để tránh nặng DB
            var query = _context.Orders
                .Where(o => o.UserId == userId);

            if (filter.Status.HasValue)
            {
                query = query.Where(o => o.Status == filter.Status.Value.ToString());
            }

            if (filter.PaymentStatus.HasValue)
            {
                query = query.Where(o => o.PaymentStatus == filter.PaymentStatus.Value.ToString());
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= filter.ToDate.Value);
            }

            if (!string.IsNullOrEmpty(filter.OrderCode))
            {
                query = query.Where(o => o.OrderCode.Contains(filter.OrderCode));
            }

            var totalCount = await query.CountAsync();
            

            var orderProjections = await query
                .OrderByDescending(o => o.OrderDate)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.OrderDate,
                    o.Status,
                    o.PaymentMethod,
                    o.PaymentStatus,
                    o.TotalAmount,
                    o.LoyaltyPointsUsed,
                    TotalItems = _context.OrderDetails.Where(od => od.OrderId == o.OrderId).Sum(od => (int?)od.Quantity) ?? 0,
                    o.RecipientName,
                    o.RecipientPhone
                })
                .AsNoTracking()
                .ToListAsync();

            var orders = orderProjections.Select(o =>
            {
                var statusEnum = ResolveOrderStatus(o.Status) ?? OrderStatus.Pending;
                var paymentMethodEnum = ResolveEnumValue<PaymentMethod>(o.PaymentMethod) ?? PaymentMethod.COD;
                var paymentStatusEnum = ResolveEnumValue<PaymentStatus>(o.PaymentStatus) ?? PaymentStatus.Unpaid;

                return new OrderListDTO
                {
                    OrderId = o.OrderId,
                    OrderCode = o.OrderCode,
                    OrderDate = o.OrderDate,
                    Status = statusEnum,
                    StatusDisplay = EnumMapper.GetDisplayName(statusEnum),
                    PaymentMethod = paymentMethodEnum,
                    PaymentMethodDisplay = EnumMapper.GetDisplayName(paymentMethodEnum),
                    TotalAmount = o.TotalAmount,
                    TotalItems = o.TotalItems,
                    RecipientName = o.RecipientName,
                    RecipientPhone = o.RecipientPhone,
                    IsPaid = paymentStatusEnum == PaymentStatus.Paid,
                    LoyaltyPointsUsed = o.LoyaltyPointsUsed
                };
            }).ToList();

            return new PagedResultDTO<OrderListDTO>
            {
                Items = orders,
                TotalItems = totalCount,
                CurrentPage = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize)
            };
        }

        // Lấy tất cả đơn hàng cho admin với filter (phân trang, lọc trạng thái, mã đơn, ngày...)
        public async Task<PagedResultDTO<OrderListDTO>> GetAllOrdersAsync(OrderFilterDTO filter)
        {
            var query = _context.Orders.AsQueryable();

            if (filter.Status.HasValue)
            {
                query = query.Where(o => o.Status == filter.Status.Value.ToString());
            }
            if (filter.PaymentStatus.HasValue)
            {
                query = query.Where(o => o.PaymentStatus == filter.PaymentStatus.Value.ToString());
            }
            if (filter.FromDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= filter.FromDate.Value);
            }
            if (filter.ToDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= filter.ToDate.Value);
            }
            if (!string.IsNullOrEmpty(filter.OrderCode))
            {
                query = query.Where(o => o.OrderCode.Contains(filter.OrderCode));
            }

            var totalCount = await query.CountAsync();
            var adminOrderProjections = await query
                .OrderByDescending(o => o.OrderDate)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.OrderDate,
                    o.Status,
                    o.PaymentMethod,
                    o.PaymentStatus,
                    o.TotalAmount,
                    o.LoyaltyPointsUsed,
                    TotalItems = _context.OrderDetails.Where(od => od.OrderId == o.OrderId).Sum(od => (int?)od.Quantity) ?? 0,
                    o.RecipientName,
                    o.RecipientPhone
                })
                .AsNoTracking()
                .ToListAsync();

            var orders = adminOrderProjections.Select(o =>
            {
                var statusEnum = ResolveOrderStatus(o.Status) ?? OrderStatus.Pending;
                var paymentMethodEnum = ResolveEnumValue<PaymentMethod>(o.PaymentMethod) ?? PaymentMethod.COD;
                var paymentStatusEnum = ResolveEnumValue<PaymentStatus>(o.PaymentStatus) ?? PaymentStatus.Unpaid;

                return new OrderListDTO
                {
                    OrderId = o.OrderId,
                    OrderCode = o.OrderCode,
                    OrderDate = o.OrderDate,
                    Status = statusEnum,
                    StatusDisplay = EnumMapper.GetDisplayName(statusEnum),
                    PaymentMethod = paymentMethodEnum,
                    PaymentMethodDisplay = EnumMapper.GetDisplayName(paymentMethodEnum),
                    TotalAmount = o.TotalAmount,
                    TotalItems = o.TotalItems,
                    RecipientName = o.RecipientName,
                    RecipientPhone = o.RecipientPhone,
                    IsPaid = paymentStatusEnum == PaymentStatus.Paid,
                    LoyaltyPointsUsed = o.LoyaltyPointsUsed
                };
            }).ToList();

            return new PagedResultDTO<OrderListDTO>
            {
                Items = orders,
                TotalItems = totalCount,
                CurrentPage = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize)
            };
        }

        public async Task<bool> CancelOrderAsync(int userId, CancelOrderRequestDTO request)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                .Include(o => o.OrderStatusHistories)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.OrderId == request.OrderId && o.UserId == userId);

            if (order == null) return false;

            var currentStatus = ResolveOrderStatus(order.Status);
            if (!currentStatus.HasValue)
            {
                _logger.LogWarning("[CancelOrderAsync] Không nhận diện được trạng thái {Status} của đơn {OrderId}", order.Status, order.OrderId);
                return false;
            }

            if (currentStatus.Value == OrderStatus.Cancelled)
            {
                _logger.LogInformation("[CancelOrderAsync] Đơn {OrderId} đã được hủy trước đó", order.OrderId);
                return true;
            }

            if (!CustomerCancellableStatuses.Contains(currentStatus.Value))
            {
                _logger.LogWarning("[CancelOrderAsync] Không thể hủy đơn hàng {OrderId} vì trạng thái hiện tại là {Status}", order.OrderId, order.Status);
                return false;
            }

            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var cancelReason = string.IsNullOrWhiteSpace(request.CancelReason)
                        ? null
                        : request.CancelReason.Trim();

                    order.Status = nameof(OrderStatus.Cancelled);
                    order.CancelledDate = DateTime.Now;
                    order.CancelReason = cancelReason;

                    if (StatusCountsTowardsSold(currentStatus.Value))
                    {
                        AdjustSoldQuantities(order, -1);
                    }

                    if (IsOrderPaid(order))
                    {
                        MarkOrderAsRefunded(order);
                    }

                    RestoreInventory(order);

                    order.OrderStatusHistories.Add(new MINHTAM_Original.Models.Entities.OrderStatusHistory
                    {
                        OrderId = order.OrderId,
                        OldStatus = currentStatus.Value,
                        NewStatus = MINHTAM_Original.Models.Enums.OrderStatus.Cancelled,
                        Note = !string.IsNullOrWhiteSpace(cancelReason)
                            ? $"Khách hủy: {cancelReason}"
                            : "Khách yêu cầu hủy đơn hàng",
                        ChangedDate = DateTime.Now,
                        ChangedByUserId = userId
                    });

                    RevertLoyaltyForOrder(order);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    if (order.User != null && !string.IsNullOrEmpty(order.User.Email))
                    {
                        await _emailService.SendOrderCancelledEmailAsync(
                            order.User.Email,
                            order.User.FullName,
                            order.OrderCode,
                            cancelReason ?? "Khách hủy đơn hàng"
                        );
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error canceling order {OrderId}", request.OrderId);
                    return false;
                }
            });
        }

        public async Task<bool> ReturnOrderAsync(int userId, ReturnOrderRequestDTO request)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                .Include(o => o.OrderStatusHistories)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.OrderId == request.OrderId && o.UserId == userId);

            if (order == null)
            {
                return false;
            }

            var currentStatus = ResolveOrderStatus(order.Status);
            if (!currentStatus.HasValue)
            {
                return false;
            }

            if (currentStatus.Value == OrderStatus.Returned)
            {
                return true;
            }

            if (!CustomerReturnableStatuses.Contains(currentStatus.Value))
            {
                return false;
            }

            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var trimmedReason = string.IsNullOrWhiteSpace(request.Reason)
                        ? null
                        : request.Reason.Trim();

                    order.Status = nameof(OrderStatus.Returned);
                    if (!string.IsNullOrWhiteSpace(request.Note))
                    {
                        AppendAdminNote(order, request.Note);
                    }

                    if (StatusCountsTowardsSold(currentStatus.Value))
                    {
                        AdjustSoldQuantities(order, -1);
                    }

                    RestoreInventory(order);

                    var note = trimmedReason != null
                        ? $"Khách yêu cầu trả hàng: {trimmedReason}"
                        : "Khách yêu cầu trả hàng";

                    order.OrderStatusHistories.Add(new MINHTAM_Original.Models.Entities.OrderStatusHistory
                    {
                        OrderId = order.OrderId,
                        OldStatus = currentStatus.Value,
                        NewStatus = OrderStatus.Returned,
                        Note = note,
                        ChangedDate = DateTime.Now,
                        ChangedByUserId = userId
                    });

                    RevertLoyaltyForOrder(order);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return true;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error returning order {OrderId}", request.OrderId);
                    return false;
                }
            });
        }

        public async Task<bool> UpdateOrderStatusAsync(UpdateOrderStatusRequestDTO request)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                .Include(o => o.OrderStatusHistories)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.OrderId == request.OrderId);

            if (order == null)
            {
                _logger.LogError("Order not found for update. OrderId: {OrderId}", request.OrderId);
                return false;
            }

            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var currentStatus = ResolveOrderStatus(order.Status) ?? OrderStatus.Pending;

                    if (currentStatus == request.NewStatus)
                    {
                        _logger.LogInformation("[UpdateOrderStatusAsync] Đơn {OrderId} đã ở trạng thái {Status}", order.OrderId, order.Status);
                        return true;
                    }

                    if (!IsTransitionAllowed(currentStatus, request.NewStatus))
                    {
                        _logger.LogWarning("[UpdateOrderStatusAsync] Không thể chuyển đơn {OrderId} từ {Current} sang {New}", order.OrderId, currentStatus, request.NewStatus);
                        return false;
                    }

                    string? historyNote = null;

                    switch (request.NewStatus)
                    {
                        case OrderStatus.Confirmed:
                            order.ConfirmedDate ??= DateTime.Now;
                            historyNote = string.IsNullOrWhiteSpace(request.AdminNote)
                                ? "Admin xác nhận đơn hàng"
                                : request.AdminNote.Trim();
                            break;

                        case OrderStatus.Packing:
                            historyNote = request.AdminNote ?? "Đơn hàng đang được đóng gói";
                            break;

                        case OrderStatus.Shipping:
                            order.ShippedDate = DateTime.Now;
                            historyNote = request.AdminNote;
                            break;

                        case OrderStatus.Delivered:
                            ApplyDeliveredState(order);
                            historyNote = request.AdminNote ?? "Đơn hàng đã giao thành công";
                            break;

                        case OrderStatus.Refunded:
                            MarkOrderAsRefunded(order);
                            historyNote = request.AdminNote ?? "Đã hoàn tiền cho khách hàng";
                            break;

                        case OrderStatus.Returned:
                            RestoreInventory(order);
                            historyNote = request.AdminNote ?? "Đơn hàng chuyển sang trả hàng";
                            break;

                        case OrderStatus.Cancelled:
                            historyNote = HandleAdminCancellation(order, request.CancelReason, request.AdminNote);
                            break;

                        default:
                            historyNote = request.AdminNote;
                            break;
                    }

                    var currentCounts = StatusCountsTowardsSold(currentStatus);
                    var nextCounts = StatusCountsTowardsSold(request.NewStatus);
                    if (currentCounts != nextCounts)
                    {
                        AdjustSoldQuantities(order, nextCounts ? 1 : -1);
                    }

                    if (request.NewStatus != OrderStatus.Cancelled)
                    {
                        AppendAdminNote(order, request.AdminNote);
                    }

                    order.Status = request.NewStatus.ToString();

                    var history = new MINHTAM_Original.Models.Entities.OrderStatusHistory
                    {
                        OrderId = order.OrderId,
                        OldStatus = currentStatus,
                        NewStatus = request.NewStatus,
                        Note = historyNote,
                        ChangedDate = DateTime.Now,
                        ChangedByUserId = request.ChangedByUserId
                    };
                    order.OrderStatusHistories.Add(history);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return true;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error updating order status {OrderId}. Exception: {Exception}", request.OrderId, ex.ToString());
                    return false;
                }
            });
        }

        public async Task<OrderDetailDTO?> GetOrderDetailAdminAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductVariant)
                .Include(o => o.User)
                .Include(o => o.Coupon)
                .Include(o => o.OrderStatusHistories)
                    .ThenInclude(h => h.ChangedByUser)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null) return null;

            var statusEnum = ResolveOrderStatus(order.Status) ?? OrderStatus.Pending;
            var paymentMethodEnum = ResolveEnumValue<PaymentMethod>(order.PaymentMethod) ?? PaymentMethod.COD;
            var paymentStatusEnum = ResolveEnumValue<PaymentStatus>(order.PaymentStatus) ?? PaymentStatus.Unpaid;

            return new OrderDetailDTO
            {
                OrderId = order.OrderId,
                OrderCode = order.OrderCode,
                OrderDate = order.OrderDate,
                OrderStatus = statusEnum.ToString(),
                StatusDisplay = EnumMapper.GetDisplayName(statusEnum),
                PaymentMethod = paymentMethodEnum.ToString(),
                PaymentMethodDisplay = EnumMapper.GetDisplayName(paymentMethodEnum),
                PaymentStatus = paymentStatusEnum.ToString(),
                PaymentStatusDisplay = EnumMapper.GetDisplayName(paymentStatusEnum),
                RecipientName = order.RecipientName,
                RecipientPhone = order.RecipientPhone,
                ShippingAddress = order.ShippingAddress,
                Ward = order.Ward,
                District = order.District,
                City = order.City,
                CustomerNote = order.CustomerNote,
                AdminNote = order.AdminNote,
                SubTotal = order.SubTotal,
                DiscountAmount = order.DiscountAmount,
                LoyaltyDiscountAmount = order.LoyaltyDiscountAmount,
                LoyaltyPointsUsed = order.LoyaltyPointsUsed,
                LoyaltyPointsEarned = order.LoyaltyPointsEarned,
                ShippingFee = order.ShippingFee,
                TotalAmount = order.TotalAmount,
                UserId = order.UserId,
                CustomerEmail = order.User?.Email ?? "",
                CustomerName = order.User?.FullName ?? "",
                CustomerPhone = order.User?.Phone ?? order.RecipientPhone,
                CustomerGender = order.User?.Gender ?? string.Empty,
                CustomerAvatar = order.User?.Avatar ?? string.Empty,
                CustomerDateOfBirth = order.User?.DateOfBirth,
                CouponId = order.CouponId,
                CouponCode = order.Coupon?.CouponCode,
                Items = order.OrderDetails.Select(od => new OrderItemDTO
                {
                    OrderDetailId = od.OrderDetailId,
                    ProductId = od.ProductId,
                    VariantId = od.VariantId,
                    ProductName = od.ProductName,
                    VariantInfo = od.VariantInfo,
                    ProductImage = od.ProductImage,
                    ProductSKU = "",
                    Size = od.ProductVariant != null ? od.ProductVariant.Size : string.Empty,
                    Color = od.ProductVariant != null ? od.ProductVariant.Color : string.Empty,
                    UnitPrice = od.UnitPrice,
                    Quantity = od.Quantity,
                    TotalPrice = od.TotalPrice
                }).ToList(),
                OrderItems = order.OrderDetails.Select(od => new OrderItemDTO
                {
                    OrderDetailId = od.OrderDetailId,
                    ProductId = od.ProductId,
                    VariantId = od.VariantId,
                    ProductName = od.ProductName,
                    VariantInfo = od.VariantInfo,
                    ProductImage = od.ProductImage,
                    ProductSKU = "",
                    Size = od.ProductVariant != null ? od.ProductVariant.Size : string.Empty,
                    Color = od.ProductVariant != null ? od.ProductVariant.Color : string.Empty,
                    UnitPrice = od.UnitPrice,
                    Quantity = od.Quantity,
                    TotalPrice = od.TotalPrice
                }).ToList(),
                StatusHistory = order.OrderStatusHistories
                    .OrderBy(h => h.ChangedDate)
                    .Select(h => new OrderStatusHistoryDTO
                    {
                        HistoryId = h.HistoryId,
                        OldStatus = h.OldStatus.ToString(),
                        NewStatus = h.NewStatus.ToString(),
                        Note = h.Note,
                        ChangedDate = h.ChangedDate,
                        ChangedByUserId = h.ChangedByUserId,
                        ChangedByName = h.ChangedByUser != null ? h.ChangedByUser.FullName : null
                    }).ToList()
            };
        }

        public async Task<OrderDetailDTO?> GetOrderByCodeAsync(string orderCode)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.User)
                .Include(o => o.Coupon)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null) return null;

            var statusEnum = ResolveOrderStatus(order.Status) ?? OrderStatus.Pending;
            var paymentMethodEnum = ResolveEnumValue<PaymentMethod>(order.PaymentMethod) ?? PaymentMethod.COD;
            var paymentStatusEnum = ResolveEnumValue<PaymentStatus>(order.PaymentStatus) ?? PaymentStatus.Unpaid;

            return new OrderDetailDTO
            {
                OrderId = order.OrderId,
                OrderCode = order.OrderCode,
                OrderDate = order.OrderDate,
                OrderStatus = statusEnum.ToString(),
                StatusDisplay = EnumMapper.GetDisplayName(statusEnum),
                PaymentMethod = paymentMethodEnum.ToString(),
                PaymentMethodDisplay = EnumMapper.GetDisplayName(paymentMethodEnum),
                PaymentStatus = paymentStatusEnum.ToString(),
                PaymentStatusDisplay = EnumMapper.GetDisplayName(paymentStatusEnum),
                RecipientName = order.RecipientName,
                RecipientPhone = order.RecipientPhone,
                ShippingAddress = order.ShippingAddress,
                Ward = order.Ward,
                District = order.District,
                City = order.City,
                CustomerNote = order.CustomerNote,
                AdminNote = order.AdminNote,
                SubTotal = order.SubTotal,
                DiscountAmount = order.DiscountAmount,
                LoyaltyDiscountAmount = order.LoyaltyDiscountAmount,
                LoyaltyPointsUsed = order.LoyaltyPointsUsed,
                LoyaltyPointsEarned = order.LoyaltyPointsEarned,
                ShippingFee = order.ShippingFee,
                TotalAmount = order.TotalAmount,
                UserId = order.UserId,
                CustomerEmail = order.User?.Email ?? "",
                CustomerName = order.User?.FullName ?? "",
                CouponId = order.CouponId,
                CouponCode = order.Coupon?.CouponCode,
                Items = order.OrderDetails.Select(od => new OrderItemDTO
                {
                    OrderDetailId = od.OrderDetailId,
                    ProductId = od.ProductId,
                    VariantId = od.VariantId,
                    ProductName = od.ProductName,
                    VariantInfo = od.VariantInfo,
                    ProductImage = od.ProductImage,
                    UnitPrice = od.UnitPrice,
                    Quantity = od.Quantity,
                    TotalPrice = od.TotalPrice
                }).ToList()
            };
        }

        public async Task<bool> MarkOrderAsPaidAsync(int orderId, int? changedByUserId = null)
        {
            var order = await _context.Orders
                .Include(o => o.OrderStatusHistories)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                return false;
            }

            var previousStatus = order.Status;
            var alreadyDelivered = string.Equals(previousStatus, nameof(OrderStatus.Delivered), StringComparison.OrdinalIgnoreCase);

            order.PaymentStatus = nameof(PaymentStatus.Paid);
            order.IsPaid = true;
            order.PaidDate ??= DateTime.Now;

            if (!alreadyDelivered)
            {
                order.Status = nameof(OrderStatus.Delivered);
                order.DeliveredDate = DateTime.Now;
            }
            else if (!order.DeliveredDate.HasValue)
            {
                order.DeliveredDate = DateTime.Now;
            }

            if (!alreadyDelivered)
            {
                var history = new OrderStatusHistory
                {
                    OrderId = order.OrderId,
                    OldStatus = Enum.TryParse<OrderStatus>(previousStatus, true, out var oldStatusEnum)
                        ? oldStatusEnum
                        : OrderStatus.Pending,
                    NewStatus = OrderStatus.Delivered,
                    Note = "Admin đánh dấu đã thanh toán",
                    ChangedDate = DateTime.Now,
                    ChangedByUserId = changedByUserId
                };
                order.OrderStatusHistories.Add(history);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Dictionary<string, int>> GetOrderStatisticsByStatusAsync()
        {
            // Đếm số lượng đơn theo từng trạng thái
			// Sử dụng đúng các trạng thái có trong enum OrderStatus
            var statuses = new[]
            {
                nameof(OrderStatus.Pending),
                nameof(OrderStatus.Confirmed),
                nameof(OrderStatus.Processing),
                nameof(OrderStatus.Shipping),
                nameof(OrderStatus.Delivered),
                nameof(OrderStatus.Cancelled),
                nameof(OrderStatus.Returned)
            };

            var result = new Dictionary<string, int>();
            foreach (var status in statuses)
            {
                result[status] = await _context.Orders.CountAsync(o => o.Status == status);
            }
            return result;
        }

        public async Task<string> GenerateOrderCodeAsync()
        {
            // TODO: Implement actual logic
            return Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();
        }

        private void ApplyDeliveredState(Order order)
        {
            order.DeliveredDate ??= DateTime.Now;
            order.PaymentStatus = nameof(PaymentStatus.Paid);
            order.IsPaid = true;
            order.PaidDate ??= DateTime.Now;
        }

        private string HandleAdminCancellation(Order order, string? cancelReason, string? adminNote)
        {
            order.CancelledDate = DateTime.Now;
            var trimmedReason = string.IsNullOrWhiteSpace(cancelReason) ? null : cancelReason.Trim();
            order.CancelReason = trimmedReason;

            if (IsOrderPaid(order))
            {
                MarkOrderAsRefunded(order);
            }

            RestoreInventory(order);
            RevertLoyaltyForOrder(order);

            if (!string.IsNullOrWhiteSpace(adminNote))
            {
                AppendAdminNote(order, adminNote);
            }

            var reasonNote = trimmedReason != null ? $"Admin hủy: {trimmedReason}" : "Admin hủy đơn hàng";
            AppendAdminNote(order, reasonNote);
            return reasonNote;
        }

        private static void AppendAdminNote(Order order, string? note)
        {
            if (string.IsNullOrWhiteSpace(note))
            {
                return;
            }

            var cleaned = note.Trim();
            order.AdminNote = string.IsNullOrEmpty(order.AdminNote)
                ? cleaned
                : $"{order.AdminNote}\n{cleaned}";
        }

        private void RevertLoyaltyForOrder(Order order)
        {
            if (order?.User == null)
            {
                return;
            }

            var delta = order.LoyaltyPointsUsed - order.LoyaltyPointsEarned;
            if (delta == 0)
            {
                return;
            }

            order.User.LoyaltyPoints = Math.Max(0, order.User.LoyaltyPoints + delta);
        }

        private void RestoreInventory(Order order)
        {
            foreach (var detail in order.OrderDetails)
            {
                if (detail.ProductVariant == null)
                {
                    continue;
                }

                detail.ProductVariant.Stock += detail.Quantity;
                if (detail.ProductVariant.Product == null)
                {
                    continue;
                }

                detail.ProductVariant.Product.TotalStock += detail.Quantity;
                detail.ProductVariant.Product.TotalSold = Math.Max(0, detail.ProductVariant.Product.TotalSold - detail.Quantity);
            }

        }

        private static void DeductInventoryForVariant(ProductVariant variant, int quantity)
        {
            if (variant == null || quantity <= 0)
            {
                return;
            }

            variant.Stock = Math.Max(0, variant.Stock - quantity);

            if (variant.Product == null)
            {
                return;
            }

            variant.Product.TotalStock = Math.Max(0, variant.Product.TotalStock - quantity);
        }

        private static bool StatusCountsTowardsSold(OrderStatus status)
        {
            return status == OrderStatus.Confirmed || status == OrderStatus.Packing ||
                   status == OrderStatus.Processing || status == OrderStatus.Shipping ||
                   status == OrderStatus.Delivered;
        }

        private void AdjustSoldQuantities(Order order, int direction)
        {
            if (direction == 0)
            {
                return;
            }

            foreach (var detail in order.OrderDetails)
            {
                var product = detail.ProductVariant?.Product ?? detail.Product;
                if (product == null)
                {
                    continue;
                }

                var delta = direction * detail.Quantity;
                var newValue = product.TotalSold + delta;
                product.TotalSold = Math.Max(0, newValue);
            }
        }

        private void MarkOrderAsRefunded(Order order)
        {
            order.PaymentStatus = nameof(PaymentStatus.Refunded);
            order.IsPaid = false;
            order.PaidDate = null;
        }

        private static bool IsOrderPaid(Order order)
        {
            return order.IsPaid || string.Equals(order.PaymentStatus, nameof(PaymentStatus.Paid), StringComparison.OrdinalIgnoreCase);
        }

        private bool IsTransitionAllowed(OrderStatus current, OrderStatus target)
        {
            if (current == target)
            {
                return true;
            }

            if (current == OrderStatus.Cancelled)
            {
                return false;
            }

            if (current == OrderStatus.Delivered)
            {
                return target == OrderStatus.Returned;
            }

            if (current == OrderStatus.Returned)
            {
                return target == OrderStatus.Refunded;
            }

            if (current == OrderStatus.Refunded)
            {
                return false;
            }

            return target switch
            {
                OrderStatus.Pending => false,
                OrderStatus.Confirmed => current == OrderStatus.Pending,
                OrderStatus.Packing => current == OrderStatus.Confirmed,
                OrderStatus.Processing => current == OrderStatus.Confirmed || current == OrderStatus.Packing,
                OrderStatus.Shipping => current == OrderStatus.Processing || current == OrderStatus.Packing || current == OrderStatus.Confirmed,
                OrderStatus.Delivered => current == OrderStatus.Shipping,
                OrderStatus.Cancelled => AdminCancellableStatuses.Contains(current),
                OrderStatus.Returned => current == OrderStatus.Delivered,
                OrderStatus.Refunded => current == OrderStatus.Returned || current == OrderStatus.Cancelled,
                _ => true
            };
        }

        private OrderStatus? ResolveOrderStatus(string? statusValue)
        {
            if (string.IsNullOrWhiteSpace(statusValue))
            {
                return null;
            }

            var normalized = statusValue.Trim();

            if (Enum.TryParse<OrderStatus>(normalized, true, out var parsed))
            {
                return parsed;
            }

            foreach (var status in Enum.GetValues(typeof(OrderStatus)).Cast<OrderStatus>())
            {
                var displayName = EnumMapper.GetDisplayName(status);
                if (string.Equals(displayName, normalized, StringComparison.OrdinalIgnoreCase))
                {
                    return status;
                }

                if (!string.IsNullOrEmpty(displayName) &&
                    string.Equals(NormalizeStatusKey(displayName), NormalizeStatusKey(normalized), StringComparison.OrdinalIgnoreCase))
                {
                    return status;
                }
            }

            return null;
        }

        private static TEnum? ResolveEnumValue<TEnum>(string? value) where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var normalized = value.Trim();
            return Enum.TryParse<TEnum>(normalized, true, out var parsed) ? parsed : null;
        }

        private static string NormalizeStatusKey(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var decomposed = value.Trim().Normalize(NormalizationForm.FormD);
            var filtered = decomposed
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && !char.IsWhiteSpace(c))
                .Select(char.ToLowerInvariant)
                .ToArray();

            return new string(filtered);
        }
    }
}