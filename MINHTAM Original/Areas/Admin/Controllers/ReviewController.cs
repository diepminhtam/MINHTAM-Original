using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Authorization;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [StaffOrAdmin]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly ILogger<ReviewController> _logger;

        public ReviewController(
            IReviewService reviewService,
            ILogger<ReviewController> logger)
        {
            _reviewService = reviewService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 20, int? productId = null, int? rating = null, bool? isApproved = null)
        {
            var reviews = await _reviewService.GetAllReviewsAsync(pageNumber, pageSize, isApproved);
            return View(reviews);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);
            
            if (review == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đánh giá";
                return RedirectToAction(nameof(Index));
            }

            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var result = await _reviewService.ApproveReviewAsync(id);

                if (result)
                {
                    return Json(new { success = true, message = "Duyệt đánh giá thành công" });
                }

                return Json(new { success = false, message = "Không thể duyệt đánh giá" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving review {ReviewId}", id);
                return Json(new { success = false, message = "Có lỗi khi duyệt đánh giá" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            try
            {
                var result = await _reviewService.RejectReviewAsync(id);

                if (result)
                {
                    return Json(new { success = true, message = "Từ chối đánh giá thành công" });
                }

                return Json(new { success = false, message = "Không thể từ chối đánh giá" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting review {ReviewId}", id);
                return Json(new { success = false, message = "Có lỗi khi từ chối đánh giá" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _reviewService.DeleteReviewAsync(id);

                if (result)
                {
                    return Json(new { success = true, message = "Xóa đánh giá thành công" });
                }

                return Json(new { success = false, message = "Không thể xóa đánh giá" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting review {ReviewId}", id);
                return Json(new { success = false, message = "Có lỗi khi xóa đánh giá" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> PendingReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync(1, 50, false);
            ViewBag.Title = "Đánh giá chờ duyệt";
            return View("Index", reviews);
        }

        [HttpGet]
        public async Task<IActionResult> ApprovedReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync(1, 50, true);
            ViewBag.Title = "Đánh giá đã duyệt";
            return View("Index", reviews);
        }
    }
}
