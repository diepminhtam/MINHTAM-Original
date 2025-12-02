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
        private readonly ILogger<ReviewController> _logger;

        public ReviewController(IReviewService reviewService, ILogger<ReviewController> logger)
        {
            _reviewService = reviewService;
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
    }
}
