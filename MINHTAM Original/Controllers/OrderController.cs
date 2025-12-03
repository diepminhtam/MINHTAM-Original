using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;
using System.Linq;
using System.Security.Claims;

namespace MINHTAM_Original.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IReviewService _reviewService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(
            IOrderService orderService,
            IReviewService reviewService,
            ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _reviewService = reviewService;
            _logger = logger;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        [HttpGet]
        public async Task<IActionResult> Index(OrderFilterDTO filter)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            var pagedOrders = await _orderService.GetUserOrdersAsync(userId, filter);

            var viewModel = new MINHTAM_Original.Models.ViewModels.OrderListViewModel
            {
                Orders = pagedOrders.Items.Select(o => new MINHTAM_Original.Models.Entities.Order
                {
                    OrderId = o.OrderId,
                    OrderCode = o.OrderCode,
                    OrderDate = o.OrderDate,
                    Status = o.Status.ToString(),
                    PaymentMethod = o.PaymentMethod.ToString(),
                    TotalAmount = o.TotalAmount,
                    RecipientName = o.RecipientName,
                    RecipientPhone = o.RecipientPhone,
                    IsPaid = o.IsPaid,
                    LoyaltyPointsUsed = o.LoyaltyPointsUsed,
                    // Thêm các trường khác nếu cần
                }).ToList(),
                TotalOrders = pagedOrders.TotalItems,
                CurrentPage = pagedOrders.CurrentPage,
                PageSize = pagedOrders.PageSize,
                StatusFilter = filter.Status
            };

            ViewBag.StatusFilter = filter.Status?.ToString() ?? "All";

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            var orderDto = await _orderService.GetOrderDetailAsync(id, userId);
            if (orderDto == null)
            {
                return NotFound();
            }

            // Map DTO to ViewModel, bổ sung đầy đủ thông tin sản phẩm
            var viewModel = new MINHTAM_Original.Models.ViewModels.OrderDetailViewModel
            {
                Order = new MINHTAM_Original.Models.Entities.Order
                {
                    OrderId = orderDto.OrderId,
                    OrderCode = orderDto.OrderCode,
                    OrderDate = orderDto.OrderDate,
                    Status = orderDto.OrderStatus,
                    PaymentMethod = orderDto.PaymentMethod,
                    IsPaid = orderDto.PaymentStatus == "Paid",
                    TotalAmount = orderDto.TotalAmount,
                    SubTotal = orderDto.SubTotal,
                    ShippingFee = orderDto.ShippingFee,
                    DiscountAmount = orderDto.DiscountAmount,
                    LoyaltyDiscountAmount = orderDto.LoyaltyDiscountAmount,
                    LoyaltyPointsUsed = orderDto.LoyaltyPointsUsed,
                    LoyaltyPointsEarned = orderDto.LoyaltyPointsEarned,
                    RecipientName = orderDto.RecipientName,
                    RecipientPhone = orderDto.RecipientPhone,
                    CustomerNote = orderDto.CustomerNote,
                    CouponId = orderDto.CouponId,
                    City = orderDto.City,
                    District = orderDto.District,
                    Ward = orderDto.Ward,
                    ShippingAddress = orderDto.ShippingAddress,
                    AdminNote = orderDto.AdminNote,
                    CancelReason = orderDto.CancelReason,
                    PaidDate = orderDto.PaidDate,
                    ConfirmedDate = orderDto.ConfirmedDate,
                    ShippedDate = orderDto.ShippedDate,
                    DeliveredDate = orderDto.DeliveredDate,
                    CancelledDate = orderDto.CancelledDate
                },
                OrderDetails = orderDto.Items.Select(i => new MINHTAM_Original.Models.Entities.OrderDetail
                {
                    OrderDetailId = i.OrderDetailId,
                    ProductId = i.ProductId,
                    VariantId = i.VariantId,
                    ProductName = i.ProductName,
                    VariantInfo = i.VariantInfo,
                    ProductImage = i.ProductImage,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    TotalPrice = i.TotalPrice,
                    // Bổ sung các trường mở rộng nếu có
                    // ProductSlug, ProductSKU, Size, Color, ...
                }).ToList(),
                // Map coupon nếu có
                ShippingAddress = orderDto.ShippingAddress != null ? new MINHTAM_Original.Models.Entities.Address {
                    RecipientName = orderDto.RecipientName,
                    Phone = orderDto.RecipientPhone,
                    AddressLine = orderDto.ShippingAddress,
                    Ward = orderDto.Ward,
                    District = orderDto.District,
                    City = orderDto.City
                } : null,
            };
            if (orderDto.CouponId.HasValue)
            {
                viewModel.Order.Coupon = new MINHTAM_Original.Models.Entities.Coupon {
                    CouponId = orderDto.CouponId.Value,
                    CouponCode = orderDto.CouponCode ?? ""
                };
            }
            // Map lịch sử trạng thái nếu có
            viewModel.StatusHistory = orderDto.StatusHistory?.Select(h => new MINHTAM_Original.Models.Entities.OrderStatusHistory {
                HistoryId = h.HistoryId,
                OrderId = orderDto.OrderId,
                OldStatus = Enum.TryParse<MINHTAM_Original.Models.Enums.OrderStatus>(h.OldStatus, out var oldSt) ? oldSt : MINHTAM_Original.Models.Enums.OrderStatus.Pending,
                NewStatus = Enum.TryParse<MINHTAM_Original.Models.Enums.OrderStatus>(h.NewStatus, out var newSt) ? newSt : MINHTAM_Original.Models.Enums.OrderStatus.Pending,
                Note = h.Note,
                ChangedDate = h.ChangedDate,
                ChangedByUserId = h.ChangedByUserId
            }).ToList() ?? new List<MINHTAM_Original.Models.Entities.OrderStatusHistory>();
            var canCancelStatuses = new[]
            {
                MINHTAM_Original.Models.Enums.OrderStatus.Pending,
                MINHTAM_Original.Models.Enums.OrderStatus.Confirmed,
                MINHTAM_Original.Models.Enums.OrderStatus.Packing,
                MINHTAM_Original.Models.Enums.OrderStatus.Processing
            };
            var orderStatusEnum = Enum.TryParse<MINHTAM_Original.Models.Enums.OrderStatus>(orderDto.OrderStatus, true, out var parsedStatus)
                ? parsedStatus
                : MINHTAM_Original.Models.Enums.OrderStatus.Pending;
            viewModel.CanCancel = canCancelStatuses.Contains(orderStatusEnum);
            viewModel.CanReturn = orderStatusEnum == MINHTAM_Original.Models.Enums.OrderStatus.Delivered;

            List<MINHTAM_Original.Models.DTOs.EligibleReviewItemDTO>? reviewableItems = null;
            if (orderStatusEnum == MINHTAM_Original.Models.Enums.OrderStatus.Delivered)
            {
                reviewableItems = await _reviewService.GetEligibleReviewItemsAsync(userId, orderDto.OrderId);
                viewModel.CanReview = reviewableItems.Any();
            }
            else
            {
                viewModel.CanReview = false;
            }

            ViewBag.ReviewableItemCount = reviewableItems?.Count ?? 0;

            // Map thêm các trường mở rộng cho từng sản phẩm nếu cần
            // Nếu muốn truyền sang View Razor, hãy mở rộng OrderDetail entity hoặc tạo ViewModel riêng cho sản phẩm

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel([FromBody] CancelOrderRequestDTO? model)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            if (model == null)
            {
                return Json(new { success = false, message = "Thiếu thông tin đơn hàng" });
            }

            model.CancelReason = model.CancelReason?.Trim() ?? string.Empty;

            if (!ModelState.IsValid)
            {
                var error = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Dữ liệu không hợp lệ";
                return Json(new { success = false, message = error });
            }

            try
            {
                var result = await _orderService.CancelOrderAsync(userId, model);

                if (result)
                {
                    return Json(new { success = true, message = "Đơn hàng đã được hủy." });
                }

                return Json(new { success = false, message = "Không thể hủy đơn hàng ở trạng thái hiện tại." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling order {OrderId} for user {UserId}", model.OrderId, userId);
                return Json(new { success = false, message = "Có lỗi xảy ra. Vui lòng thử lại sau." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return([FromBody] ReturnOrderRequestDTO? model)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            if (model == null)
            {
                return Json(new { success = false, message = "Thiếu thông tin đơn hàng" });
            }

            model.Reason = model.Reason?.Trim() ?? string.Empty;
            model.Note = model.Note?.Trim();

            if (string.IsNullOrWhiteSpace(model.Reason))
            {
                return Json(new { success = false, message = "Vui lòng nhập lý do trả hàng" });
            }

            if (!ModelState.IsValid)
            {
                var error = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Dữ liệu không hợp lệ";
                return Json(new { success = false, message = error });
            }

            try
            {
                var result = await _orderService.ReturnOrderAsync(userId, model);

                if (result)
                {
                    return Json(new { success = true, message = "Yêu cầu trả hàng đã được ghi nhận." });
                }

                return Json(new { success = false, message = "Không thể trả hàng cho đơn ở trạng thái hiện tại." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting return for order {OrderId} by user {UserId}", model.OrderId, userId);
                return Json(new { success = false, message = "Có lỗi xảy ra. Vui lòng thử lại sau." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WriteReview([FromBody] CreateReviewRequestDTO model)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Dữ liệu không hợp lệ" });
            }

            var result = await _reviewService.CreateReviewAsync(userId, model);

            if (result.Success)
            {
                return Json(new { success = true, message = result.Message });
            }

            return Json(new { success = false, message = result.Message });
        }

        [HttpGet]
        public async Task<IActionResult> TrackOrder(string orderCode)
        {
            if (string.IsNullOrWhiteSpace(orderCode))
            {
                return View();
            }

            var order = await _orderService.GetOrderByCodeAsync(orderCode);
            
            if (order == null)
            {
                ViewBag.ErrorMessage = "Không tìm thấy đơn hàng với mã này";
                return View();
            }

            return View(order);
        }

        [HttpGet]
        public async Task<IActionResult> Invoice(int id)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            var order = await _orderService.GetOrderDetailAsync(id, userId);
            
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
