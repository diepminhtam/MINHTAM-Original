using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Authorization;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [StaffOrAdmin]
    public class CouponController : Controller
    {
        private readonly ICouponService _couponService;
        private readonly ILogger<CouponController> _logger;

        public CouponController(
            ICouponService couponService,
            ILogger<CouponController> logger)
        {
            _couponService = couponService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 20, bool? isActive = null, bool? isExpired = null, bool? expiringSoon = null)
        {
            var coupons = await _couponService.GetCouponsAsync(pageNumber, pageSize, isActive);
            
            // Get statistics for all coupons (not just current page)
            var allCoupons = await _couponService.GetCouponsAsync(1, int.MaxValue, null);
            
            var now = DateTime.Now;
            var soonThreshold = now.AddDays(7); // Coupons expiring within 7 days
            
            // Calculate statistics
            ViewBag.ActiveCount = allCoupons.Items.Count(c => c.IsActive && !c.IsExpired);
            ViewBag.ExpiringSoonCount = allCoupons.Items.Count(c => 
                c.IsActive && 
                !c.IsExpired && 
                c.EndDate <= soonThreshold && 
                c.EndDate > now);
            ViewBag.ExpiredCount = allCoupons.Items.Count(c => c.IsExpired);
            
            // Apply additional filters
            var filteredItems = coupons.Items.AsEnumerable();
            
            if (isExpired.HasValue)
            {
                filteredItems = isExpired.Value 
                    ? filteredItems.Where(c => c.IsExpired)
                    : filteredItems.Where(c => !c.IsExpired);
            }
            
            if (expiringSoon == true)
            {
                filteredItems = filteredItems.Where(c => 
                    c.IsActive && 
                    !c.IsExpired && 
                    c.EndDate <= soonThreshold && 
                    c.EndDate > now);
            }
            
            // Update filtered result
            coupons.Items = filteredItems.ToList();
            coupons.TotalItems = filteredItems.Count();
            
            ViewBag.IsActive = isActive;
            ViewBag.IsExpired = isExpired;
            ViewBag.ExpiringSoon = expiringSoon;
            
            return View(coupons);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var coupon = await _couponService.GetCouponByIdAsync(id);
            
            if (coupon == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã giảm giá";
                return RedirectToAction(nameof(Index));
            }

            return View(coupon);
        }

        [HttpGet]
        public async Task<IActionResult> GetCouponDetails(int id)
        {
            try
            {
                var coupon = await _couponService.GetCouponByIdAsync(id);
                
                if (coupon == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy mã giảm giá" });
                }

                return Json(new 
                { 
                    success = true,
                    message = "Tải thông tin mã giảm giá thành công",
                    data = new
                    {
                        couponId = coupon.CouponId,
                        couponCode = coupon.CouponCode,
                        couponName = coupon.CouponName,
                        description = coupon.Description,
                        discountType = coupon.DiscountType.ToString(),
                        discountTypeDisplay = coupon.DiscountTypeDisplay,
                        discountValue = coupon.DiscountValue,
                        maxDiscountAmount = coupon.MaxDiscountAmount,
                        minOrderAmount = coupon.MinOrderAmount,
                        usageLimit = coupon.UsageLimit,
                        maxUsage = coupon.MaxUsage,
                        usedCount = coupon.UsedCount,
                        startDate = coupon.StartDate.ToString("yyyy-MM-dd"),
                        endDate = coupon.EndDate.ToString("yyyy-MM-dd"),
                        isActive = coupon.IsActive,
                        isExpired = coupon.IsExpired,
                        isNotStarted = coupon.IsNotStarted,
                        createdDate = coupon.CreatedDate.ToString("dd/MM/yyyy HH:mm")
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading coupon details {CouponId}", id);
                return Json(new { success = false, message = "Có lỗi khi tải thông tin" });
            }
        }

        [HttpGet]
        [AdminOnly]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminOnly]
        public async Task<IActionResult> Create(CouponRequestDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _couponService.CreateCouponAsync(model);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating coupon");
                ModelState.AddModelError(string.Empty, "Có lỗi khi tạo mã giảm giá");
            }

            return View(model);
        }

        [HttpGet]
        [AdminOnly]
        public async Task<IActionResult> Edit(int id)
        {
            var coupon = await _couponService.GetCouponByIdAsync(id);
            
            if (coupon == null)
            {
                return NotFound();
            }

            var model = new CouponRequestDTO
            {
                CouponId = coupon.CouponId,
                CouponCode = coupon.CouponCode,
                Description = coupon.Description,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                MinOrderAmount = coupon.MinOrderAmount,
                MaxDiscountAmount = coupon.MaxDiscountAmount,
                UsageLimit = coupon.UsageLimit,
                StartDate = coupon.StartDate,
                EndDate = coupon.EndDate,
                IsActive = coupon.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminOnly]
        public async Task<IActionResult> Edit(int id, CouponRequestDTO model)
        {
            if (id != model.CouponId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _couponService.UpdateCouponAsync(model);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating coupon {CouponId}", id);
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật mã giảm giá");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminOnly]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _couponService.DeleteCouponAsync(id);

                if (result)
                {
                    return Json(new { success = true, message = "Xóa mã giảm giá thành công" });
                }

                return Json(new { success = false, message = "Không thể xóa mã giảm giá" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting coupon {CouponId}", id);
                return Json(new { success = false, message = "Có lỗi khi xóa mã giảm giá" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            try
            {
                var result = await _couponService.ToggleCouponActiveAsync(id);

                if (result)
                {
                    return Json(new { success = true, message = "Cập nhật trạng thái thành công" });
                }

                return Json(new { success = false, message = "Không thể cập nhật trạng thái" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling coupon active status {CouponId}", id);
                return Json(new { success = false, message = "Có lỗi khi cập nhật trạng thái" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ValidateCoupon(string code, decimal orderAmount)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return Json(new { success = false, message = "Vui lòng nhập mã giảm giá" });
            }

            try
            {
                var result = await _couponService.ValidateCouponAsync(code, orderAmount);

                if (result.IsValid)
                {
                    return Json(new 
                    { 
                        success = true, 
                        message = "Mã giảm giá hợp lệ",
                        discountAmount = result.DiscountAmount,
                        finalAmount = orderAmount - result.DiscountAmount
                    });
                }

                return Json(new { success = false, message = result.ErrorMessage });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating coupon {Code}", code);
                return Json(new { success = false, message = "Có lỗi khi kiểm tra mã giảm giá" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> UsageHistory(int couponId, int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                var history = await _couponService.GetCouponUsageHistoryAsync(couponId);
                return View(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading coupon usage history {CouponId}", couponId);
                TempData["ErrorMessage"] = "Có lỗi khi tải lịch sử sử dụng";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> ActiveCoupons()
        {
            var coupons = await _couponService.GetCouponsAsync(1, 50, true);
            ViewBag.Title = "Mã Giảm Giá Đang Hoạt Động";
            return View("Index", coupons);
        }

        [HttpGet]
        public async Task<IActionResult> ExpiredCoupons()
        {
            var coupons = await _couponService.GetCouponsAsync(1, 50, false);
            ViewBag.Title = "Mã Giảm Giá Đã Hết Hạn";
            return View("Index", coupons);
        }

        [HttpGet]
        public async Task<IActionResult> Statistics(int couponId)
        {
            try
            {
                var statistics = await _couponService.GetCouponStatisticsAsync(couponId);
                return Json(new { success = true, message = "Tải thống kê thành công", data = statistics });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading coupon statistics");
                return Json(new { success = false, message = "Có lỗi khi tải thống kê" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminOnly]
        public async Task<IActionResult> ExtendExpiry(int id, DateTime newEndDate)
        {
            try
            {
                var coupon = await _couponService.GetCouponByIdAsync(id);
                if (coupon == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy mã giảm giá" });
                }

                var model = new CouponRequestDTO
                {
                    CouponId = coupon.CouponId,
                    CouponCode = coupon.CouponCode,
                    Description = coupon.Description,
                    DiscountType = coupon.DiscountType,
                    DiscountValue = coupon.DiscountValue,
                    MinOrderAmount = coupon.MinOrderAmount,
                    MaxDiscountAmount = coupon.MaxDiscountAmount,
                    UsageLimit = coupon.UsageLimit,
                    StartDate = coupon.StartDate,
                    EndDate = newEndDate,
                    IsActive = coupon.IsActive
                };

                var result = await _couponService.UpdateCouponAsync(model);

                if (result.Success)
                {
                    return Json(new { success = true, message = "Gia hạn thành công" });
                }

                return Json(new { success = false, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extending coupon expiry {CouponId}", id);
                return Json(new { success = false, message = "Có lỗi khi gia hạn" });
            }
        }
    }
}
