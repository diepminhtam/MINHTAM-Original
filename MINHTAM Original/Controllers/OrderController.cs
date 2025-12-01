using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;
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
                    // Thêm các trường khác nếu cần
                }).ToList(),
                TotalOrders = pagedOrders.TotalItems,
                CurrentPage = pagedOrders.CurrentPage,
                PageSize = pagedOrders.PageSize,
                // Có thể set StatusFilter nếu cần
            };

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
            viewModel.CanCancel = orderDto.OrderStatus == "Pending" || orderDto.OrderStatus == "Confirmed";
            viewModel.CanReview = orderDto.OrderStatus == "Delivered";

            // Map thêm các trường mở rộng cho từng sản phẩm nếu cần
            // Nếu muốn truyền sang View Razor, hãy mở rộng OrderDetail entity hoặc tạo ViewModel riêng cho sản phẩm

            return View(viewModel);
        }

        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel([FromBody] CancelOrderRequestDTO model)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            // Không kiểm tra ModelState, cho phép CancelReason rỗng
            var result = await _orderService.CancelOrderAsync(userId, model);

            if (result)
            {
                // Gửi email thông báo hủy đơn nếu cần (gọi EmailService)
                // TODO: Gửi email ở đây nếu muốn
                return Json(new { success = true, message = "Hủy đơn hàng thành công" });
            }

            return Json(new { success = false, message = "Không thể hủy đơn hàng này" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WriteReview(CreateReviewRequestDTO model)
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
