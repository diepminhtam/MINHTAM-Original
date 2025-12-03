using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Services.Interfaces;
using System.Security.Claims;

namespace MINHTAM_Original.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<ReviewController> _logger;

        public ReviewController(
            IReviewService reviewService,
            IFileUploadService fileUploadService,
            ILogger<ReviewController> logger)
        {
            _reviewService = reviewService;
            _fileUploadService = fileUploadService;
            _logger = logger;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        [HttpGet]
        public async Task<IActionResult> MyReviews(int pageNumber = 1, int pageSize = 10)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }
            var reviews = await _reviewService.GetUserReviewsAsync(userId, pageNumber, pageSize);
            return View(reviews);
        }

        [HttpGet]
        public async Task<IActionResult> Eligible(int orderId)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var eligibleItems = await _reviewService.GetEligibleReviewItemsAsync(userId, orderId);
            return View(eligibleItems);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImages(List<IFormFile>? images)
        {
            if (images == null || !images.Any())
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một hình ảnh" });
            }

            if (images.Count > 5)
            {
                return Json(new { success = false, message = "Bạn chỉ có thể tải tối đa 5 hình ảnh cho mỗi đánh giá" });
            }

            var uploadedUrls = new List<string>();

            foreach (var image in images)
            {
                if (!_fileUploadService.ValidateFile(image))
                {
                    return Json(new { success = false, message = $"Hình ảnh {image.FileName} không hợp lệ hoặc vượt quá 5MB" });
                }
            }

            try
            {
                foreach (var image in images)
                {
                    var url = await _fileUploadService.UploadImageAsync(image, "reviews");
                    if (string.IsNullOrEmpty(url))
                    {
                        return Json(new { success = false, message = "Không thể tải một số hình ảnh lên máy chủ. Vui lòng thử lại." });
                    }
                    uploadedUrls.Add(url);
                }

                return Json(new { success = true, urls = uploadedUrls });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading review images for user {UserId}", GetUserId());
                return Json(new { success = false, message = "Có lỗi xảy ra khi tải hình ảnh. Vui lòng thử lại." });
            }
        }
    }
}
