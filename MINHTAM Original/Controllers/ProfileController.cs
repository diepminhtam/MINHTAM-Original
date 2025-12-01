using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;
using System.Security.Claims;
using System.Linq;

namespace MINHTAM_Original.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IProfileService _profileService;
        private readonly IOrderService _orderService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            IProfileService profileService,
            IOrderService orderService,
            IFileUploadService fileUploadService,
            ILogger<ProfileController> logger)
        {
            _profileService = profileService;
            _orderService = orderService;
            _fileUploadService = fileUploadService;
            _logger = logger;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            var profile = await _profileService.GetProfileAsync(userId);
            
            if (profile == null)
            {
                return NotFound();
            }

            // Load recent orders
            var orderFilter = new OrderFilterDTO { PageSize = 5 };
            ViewBag.RecentOrders = await _orderService.GetUserOrdersAsync(userId, orderFilter);

            return View(profile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestDTO model)
        {
            try
            {
                var userId = GetUserId();
                if (userId == 0)
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập" });
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .Where(e => !string.IsNullOrWhiteSpace(e))
                        .ToList();

                    return Json(new
                    {
                        success = false,
                        message = "Vui lòng kiểm tra lại thông tin",
                        errors
                    });
                }

                var result = await _profileService.UpdateProfileAsync(userId, model);

                return Json(new
                {
                    success = result.Success,
                    message = result.Message,
                    errors = result.Errors
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for user");
                return Json(new { success = false, message = "Có lỗi xảy ra khi cập nhật thông tin" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Addresses()
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Unauthorized();
            }

            var addresses = await _profileService.GetAddressesAsync(userId);
            return View(addresses);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAddress(AddressRequestDTO model)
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

            var result = await _profileService.AddAddressAsync(userId, model);

            if (result.Success)
            {
                return Json(new { success = true, message = result.Message });
            }

            return Json(new { success = false, message = result.Message });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAddress(AddressRequestDTO model)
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

            var result = await _profileService.UpdateAddressAsync(userId, model);

            if (result.Success)
            {
                return Json(new { success = true, message = result.Message });
            }

            return Json(new { success = false, message = result.Message });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAddress(int addressId)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            var result = await _profileService.DeleteAddressAsync(userId, addressId);

            if (result)
            {
                return Json(new { success = true, message = "Xóa địa chỉ thành công" });
            }

            return Json(new { success = false, message = "Không thể xóa địa chỉ" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefaultAddress(int addressId)
        {
            var userId = GetUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập" });
            }

            var result = await _profileService.SetDefaultAddressAsync(userId, addressId);

            if (result)
            {
                return Json(new { success = true, message = "Đặt địa chỉ mặc định thành công" });
            }

            return Json(new { success = false, message = "Không thể đặt địa chỉ mặc định" });
        }

        /// <summary>
        /// Get user orders via AJAX
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetOrders(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var userId = GetUserId();
                if (userId == 0)
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập" });
                }

                var orderFilter = new OrderFilterDTO 
                { 
                    PageNumber = pageNumber,
                    PageSize = pageSize 
                };
                
                var orders = await _orderService.GetUserOrdersAsync(userId, orderFilter);

                return Json(new
                {
                    success = true,
                    data = orders.Items,
                    totalItems = orders.TotalItems,
                    currentPage = orders.CurrentPage,
                    totalPages = orders.TotalPages
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading orders for user");
                return Json(new { success = false, message = "Có lỗi khi tải đơn hàng" });
            }
        }

        /// <summary>
        /// Get user addresses via AJAX
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAddresses()
        {
            try
            {
                var userId = GetUserId();
                if (userId == 0)
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập" });
                }

                var addresses = await _profileService.GetAddressesAsync(userId);

                return Json(new
                {
                    success = true,
                    data = addresses
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading addresses for user");
                return Json(new { success = false, message = "Có lỗi khi tải địa chỉ" });
            }
        }

        /// <summary>
        /// Update user avatar
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAvatar(IFormFile avatar)
        {
            try
            {
                var userId = GetUserId();
                if (userId == 0)
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập" });
                }

                if (avatar == null || avatar.Length == 0)
                {
                    return Json(new { success = false, message = "Vui lòng chọn ảnh" });
                }

                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(avatar.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(extension))
                {
                    return Json(new { success = false, message = "Chỉ chấp nhận file ảnh (jpg, png, gif, webp)" });
                }

                // Validate file size (max 5MB)
                if (avatar.Length > 5 * 1024 * 1024)
                {
                    return Json(new { success = false, message = "Kích thước file không được vượt quá 5MB" });
                }

                // Upload avatar
                var avatarUrl = await _fileUploadService.UploadAndResizeImageAsync(avatar, "avatars", 400, 400);
                
                if (string.IsNullOrEmpty(avatarUrl))
                {
                    return Json(new { success = false, message = "Không thể tải ảnh lên" });
                }

                // Update user avatar in database
                var result = await _profileService.UpdateAvatarAsync(userId, avatarUrl);

                if (result.Success)
                {
                    return Json(new { success = true, message = result.Message, avatarUrl });
                }

                return Json(new { success = false, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating avatar for user");
                return Json(new { success = false, message = "Có lỗi khi cập nhật ảnh đại diện" });
            }
        }
    }
}
