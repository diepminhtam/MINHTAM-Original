using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Authorization;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [StaffOrAdmin]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(
            IOrderService orderService,
            ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        private int? GetCurrentUserId()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdValue, out var userId) ? userId : null;
        }

        [HttpGet]
        public async Task<IActionResult> Index(OrderFilterDTO filter)
        {
            var orders = await _orderService.GetAllOrdersAsync(filter);
            var statistics = await _orderService.GetOrderStatisticsByStatusAsync();

            PopulateStatusViewData(statistics);
            PopulateFilterViewData(filter);

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderDetailAdminAsync(id);
            
            if (order == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng";
                return RedirectToAction(nameof(Index));
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateOrderStatusRequestDTO? model)
        {
            if (model == null || !ModelState.IsValid)
            {
                return Json(new { success = false, message = "Dữ liệu không hợp lệ" });
            }

            try
            {
                model.ChangedByUserId = GetCurrentUserId();
                var result = await _orderService.UpdateOrderStatusAsync(model);

                if (result)
                {
                    return Json(new { success = true, message = "Cập nhật trạng thái thành công" });
                }

                return Json(new { success = false, message = "Không thể cập nhật trạng thái" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order status {OrderId}", model.OrderId);
                return Json(new { success = false, message = "Có lỗi khi cập nhật trạng thái" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CancelOrder([FromBody] CancelOrderRequest? request)
        {
            try
            {
                if (request == null || request.OrderId <= 0)
                {
                    return Json(new { success = false, message = "Thiếu thông tin đơn hàng" });
                }
                var dto = new UpdateOrderStatusRequestDTO
                {
                    OrderId = request.OrderId,
                    NewStatus = OrderStatus.Cancelled,
                    CancelReason = request.CancelReason,
                    ChangedByUserId = GetCurrentUserId()
                };

                var result = await _orderService.UpdateOrderStatusAsync(dto);

                if (result)
                {
                    return Json(new { success = true, message = "Hủy đơn hàng thành công" });
                }

                return Json(new { success = false, message = "Không thể hủy đơn hàng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling order {OrderId}", request?.OrderId);
                return Json(new { success = false, message = "Có lỗi khi hủy đơn hàng" });
            }
        }

        public class CancelOrderRequest
        {
            public int OrderId { get; set; }
            public string? CancelReason { get; set; }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Admin/Order/Confirm/{orderId}")]
        public async Task<IActionResult> ConfirmOrder(int orderId)
        {
            try
            {
                var request = new UpdateOrderStatusRequestDTO
                {
                    OrderId = orderId,
                    NewStatus = OrderStatus.Confirmed,
                    ChangedByUserId = GetCurrentUserId()
                };

                var result = await _orderService.UpdateOrderStatusAsync(request);

                if (result)
                {
                    return Json(new { success = true, message = "Xác nhận đơn hàng thành công" });
                }

                return Json(new { success = false, message = "Không thể xác nhận đơn hàng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming order {OrderId}", orderId);
                return Json(new { success = false, message = "Có lỗi khi xác nhận đơn hàng" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessOrder(int orderId, string? adminNote)
        {
            try
            {
                var request = new UpdateOrderStatusRequestDTO
                {
                    OrderId = orderId,
                    NewStatus = OrderStatus.Processing,
                    AdminNote = adminNote,
                    ChangedByUserId = GetCurrentUserId()
                };

                var result = await _orderService.UpdateOrderStatusAsync(request);

                if (result)
                {
                    return Json(new { success = true, message = "Đơn hàng đang được xử lý" });
                }

                return Json(new { success = false, message = "Không thể cập nhật đơn hàng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing order {OrderId}", orderId);
                return Json(new { success = false, message = "Có lỗi khi xử lý đơn hàng" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShipOrder(int orderId, string? adminNote)
        {
            try
            {
                var request = new UpdateOrderStatusRequestDTO
                {
                    OrderId = orderId,
                    NewStatus = OrderStatus.Shipping,
                    AdminNote = adminNote,
                    ChangedByUserId = GetCurrentUserId()
                };

                var result = await _orderService.UpdateOrderStatusAsync(request);

                if (result)
                {
                    return Json(new { success = true, message = "Đơn hàng đang được vận chuyển" });
                }

                return Json(new { success = false, message = "Không thể cập nhật đơn hàng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error shipping order {OrderId}", orderId);
                return Json(new { success = false, message = "Có lỗi khi cập nhật đơn hàng" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeliverOrder(int orderId, string? adminNote)
        {
            try
            {
                var request = new UpdateOrderStatusRequestDTO
                {
                    OrderId = orderId,
                    NewStatus = OrderStatus.Delivered,
                    AdminNote = adminNote,
                    ChangedByUserId = GetCurrentUserId()
                };

                var result = await _orderService.UpdateOrderStatusAsync(request);

                if (result)
                {
                    return Json(new { success = true, message = "Đơn hàng đã giao thành công" });
                }

                return Json(new { success = false, message = "Không thể cập nhật đơn hàng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error delivering order {OrderId}", orderId);
                return Json(new { success = false, message = "Có lỗi khi cập nhật đơn hàng" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnOrder(int orderId, string? adminNote)
        {
            try
            {
                var request = new UpdateOrderStatusRequestDTO
                {
                    OrderId = orderId,
                    NewStatus = OrderStatus.Returned,
                    AdminNote = adminNote,
                    ChangedByUserId = GetCurrentUserId()
                };

                var result = await _orderService.UpdateOrderStatusAsync(request);

                if (result)
                {
                    return Json(new { success = true, message = "Đơn hàng đã chuyển sang Trả hàng" });
                }

                return Json(new { success = false, message = "Không thể cập nhật đơn hàng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error returning order {OrderId}", orderId);
                return Json(new { success = false, message = "Có lỗi khi cập nhật đơn hàng" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RefundOrder(int orderId, string? adminNote)
        {
            try
            {
                var request = new UpdateOrderStatusRequestDTO
                {
                    OrderId = orderId,
                    NewStatus = OrderStatus.Refunded,
                    AdminNote = adminNote,
                    ChangedByUserId = GetCurrentUserId()
                };

                var result = await _orderService.UpdateOrderStatusAsync(request);

                if (result)
                {
                    return Json(new { success = true, message = "Đơn hàng đã chuyển sang trạng thái Hoàn tiền" });
                }

                return Json(new { success = false, message = "Không thể cập nhật đơn hàng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refunding order {OrderId}", orderId);
                return Json(new { success = false, message = "Có lỗi khi cập nhật đơn hàng" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Admin/Order/MarkAsPaid/{orderId}")]
        public async Task<IActionResult> MarkAsPaid(int orderId)
        {
            try
            {
            var result = await _orderService.MarkOrderAsPaidAsync(orderId, GetCurrentUserId());

                if (result)
                {
                    return Json(new { success = true, message = "Đánh dấu đã thanh toán thành công" });
                }

                return Json(new { success = false, message = "Không thể cập nhật trạng thái thanh toán" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking order as paid {OrderId}", orderId);
                return Json(new { success = false, message = "Có lỗi khi cập nhật trạng thái thanh toán" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchByCode(string orderCode)
        {
            if (string.IsNullOrWhiteSpace(orderCode))
            {
                return Json(new { success = false, message = "Vui lòng nhập mã đơn hàng" });
            }

            try
            {
                var order = await _orderService.GetOrderByCodeAsync(orderCode);

                if (order == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng" });
                }

                return Json(new { success = true, message = "Tìm thấy đơn hàng thành công", data = order });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching order by code {OrderCode}", orderCode);
                return Json(new { success = false, message = "Có lỗi khi tìm kiếm" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Statistics()
        {
            try
            {
                var statistics = await _orderService.GetOrderStatisticsByStatusAsync();
                return Json(new { success = true, message = "Tải thống kê đơn hàng thành công", data = statistics });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading order statistics");
                return Json(new { success = false, message = "Có lỗi khi tải thống kê" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Print(int id)
        {
            var order = await _orderService.GetOrderDetailAdminAsync(id);
            
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpGet]
        public IActionResult ExportExcel(OrderFilterDTO filter)
        {
            // TODO: Implement Excel export
            TempData["InfoMessage"] = "Chức năng xuất Excel đang được phát triển";
            return RedirectToAction(nameof(Index), filter);
        }

        [HttpGet]
        public async Task<IActionResult> PendingOrders()
        {
            var filter = new OrderFilterDTO
            {
                Status = OrderStatus.Pending,
                PageSize = 50
            };

            var orders = await _orderService.GetAllOrdersAsync(filter);
            return View("Index", orders);
        }

        [HttpGet]
        public async Task<IActionResult> ProcessingOrders()
        {
            var filter = new OrderFilterDTO
            {
                Status = OrderStatus.Processing,
                PageSize = 50
            };

            var orders = await _orderService.GetAllOrdersAsync(filter);
            return View("Index", orders);
        }

        [HttpGet]
        public async Task<IActionResult> ShippingOrders()
        {
            var filter = new OrderFilterDTO
            {
                Status = OrderStatus.Shipping,
                PageSize = 50
            };

            var orders = await _orderService.GetAllOrdersAsync(filter);
            return View("Index", orders);
        }

        private void PopulateStatusViewData(Dictionary<string, int>? statistics)
        {
            var stats = statistics ?? new Dictionary<string, int>();
            ViewBag.PendingCount = GetStatusCount(stats, OrderStatus.Pending);
            ViewBag.ProcessingCount = GetStatusCount(stats, OrderStatus.Processing);
            ViewBag.ShippingCount = GetStatusCount(stats, OrderStatus.Shipping);
            ViewBag.DeliveredCount = GetStatusCount(stats, OrderStatus.Delivered);
        }

        private static int GetStatusCount(IReadOnlyDictionary<string, int> statistics, OrderStatus status)
        {
            return statistics.TryGetValue(status.ToString(), out var count) ? count : 0;
        }

        private void PopulateFilterViewData(OrderFilterDTO filter)
        {
            ViewBag.SearchTerm = filter.OrderCode;
            ViewBag.Status = filter.Status.HasValue ? (int)filter.Status.Value : (int?)null;
            ViewBag.PaymentStatus = filter.PaymentStatus.HasValue ? (int)filter.PaymentStatus.Value : (int?)null;
            ViewBag.FromDate = filter.FromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = filter.ToDate?.ToString("yyyy-MM-dd");
        }
    }
}
