using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Authorization;

namespace MINHTAM_Original.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminOnly]
    public class UserController : Controller
    {
        private readonly IUserManagementService _userManagementService;
        private readonly ILogger<UserController> _logger;

        public UserController(
            IUserManagementService userManagementService,
            ILogger<UserController> logger)
        {
            _userManagementService = userManagementService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 20, string? searchKeyword = null, int? roleId = null)
        {
            var users = await _userManagementService.GetUsersAsync(pageNumber, pageSize, searchKeyword, roleId);
            
            // Populate ViewBag for filters
            ViewBag.Roles = await _userManagementService.GetAllRolesAsync();
            ViewBag.SearchTerm = searchKeyword;
            ViewBag.RoleId = roleId;
            
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManagementService.GetUserByIdAsync(id);
            
            if (user == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy người dùng";
                return RedirectToAction(nameof(Index));
            }

            return View(user);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserManagementRequestDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _userManagementService.CreateUserAsync(model);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                ModelState.AddModelError(string.Empty, "Có lỗi khi tạo người dùng");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManagementService.GetUserByIdAsync(id);
            
            if (user == null)
            {
                return NotFound();
            }

            var model = new UserManagementRequestDTO
            {
                UserId = user.UserId,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                RoleId = user.RoleId,
                IsActive = user.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserManagementRequestDTO model)
        {
            if (id != model.UserId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _userManagementService.UpdateUserAsync(model);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId}", id);
                ModelState.AddModelError(string.Empty, "Có lỗi khi cập nhật người dùng");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _userManagementService.DeleteUserAsync(id);

                if (result)
                {
                    return Json(new { success = true, message = "Xóa người dùng thành công" });
                }

                return Json(new { success = false, message = "Không thể xóa người dùng" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", id);
                return Json(new { success = false, message = "Có lỗi khi xóa người dùng" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            try
            {
                var result = await _userManagementService.ToggleUserStatusAsync(id);

                if (result)
                {
                    return Json(new { success = true, message = "Cập nhật trạng thái thành công" });
                }

                return Json(new { success = false, message = "Không thể cập nhật trạng thái" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling user active status {UserId}", id);
                return Json(new { success = false, message = "Có lỗi khi cập nhật trạng thái" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id, string newPassword)
        {
            try
            {
                var result = await _userManagementService.ResetUserPasswordAsync(id, newPassword);

                if (result.Success)
                {
                    return Json(new { success = true, message = result.Message });
                }

                return Json(new { success = false, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password for user {UserId}", id);
                return Json(new { success = false, message = "Có lỗi khi reset mật khẩu" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Statistics()
        {
            try
            {
                var statistics = await _userManagementService.GetUserStatisticsAsync();
                return Json(new { success = true, message = "Tải thống kê người dùng thành công", data = statistics });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user statistics");
                return Json(new { success = false, message = "Có lỗi khi tải thống kê" });
            }
        }

        /// <summary>
        /// Get user data for editing (AJAX)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetUser(int id)
        {
            try
            {
                var user = await _userManagementService.GetUserByIdAsync(id);

                if (user == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy người dùng" });
                }

                return Json(new
                {
                    success = true,
                    message = "Tải thông tin người dùng thành công",
                    data = new
                    {
                        user.UserId,
                        user.Email,
                        user.FullName,
                        PhoneNumber = user.Phone,
                        user.DateOfBirth,
                        user.Gender,
                        user.RoleId,
                        user.IsActive
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user {UserId}", id);
                return Json(new { success = false, message = "Có lỗi khi tải thông tin người dùng" });
            }
        }

        /// <summary>
        /// Get user details for view modal (AJAX)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetUserDetails(int id)
        {
            try
            {
                var user = await _userManagementService.GetUserByIdAsync(id);

                if (user == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy người dùng" });
                }

                return Json(new
                {
                    success = true,
                    message = "Tải chi tiết người dùng thành công",
                    data = new
                    {
                        user.UserId,
                        user.Email,
                        user.FullName,
                        PhoneNumber = user.Phone,
                        user.DateOfBirth,
                        user.Gender,
                        user.RoleId,
                        user.RoleName,
                        user.IsActive,
                        EmailConfirmed = true, // TODO: Add to UserDTO if available
                        user.CreatedDate,
                        Avatar = (string?)null, // TODO: Add avatar support
                        TotalOrders = 0, // TODO: Get from order service
                        TotalSpent = 0, // TODO: Get from order service
                        TotalReviews = 0 // TODO: Get from review service
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user details {UserId}", id);
                return Json(new { success = false, message = "Có lỗi khi tải chi tiết người dùng" });
            }
        }

        /// <summary>
        /// Update user via AJAX (for modal)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateRequest request)
        {
            try
            {
                var model = new UserManagementRequestDTO
                {
                    UserId = id,
                    Email = request.Email,
                    FullName = request.FullName,
                    Phone = request.PhoneNumber,
                    RoleId = request.RoleId,
                    IsActive = request.IsActive,
                    Password = request.Password // Optional for update
                };

                var result = await _userManagementService.UpdateUserAsync(model);

                if (result.Success)
                {
                    return Json(new { success = true, message = result.Message });
                }

                return Json(new { success = false, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId}", id);
                return Json(new { success = false, message = "Có lỗi khi cập nhật người dùng" });
            }
        }

        /// <summary>
        /// Create user via AJAX (for modal)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserUpdateRequest request)
        {
            try
            {
                var model = new UserManagementRequestDTO
                {
                    Email = request.Email,
                    FullName = request.FullName,
                    Phone = request.PhoneNumber,
                    RoleId = request.RoleId,
                    IsActive = request.IsActive,
                    Password = request.Password
                };

                var result = await _userManagementService.CreateUserAsync(model);

                if (result.Success)
                {
                    return Json(new { success = true, message = result.Message });
                }

                return Json(new { success = false, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return Json(new { success = false, message = "Có lỗi khi tạo người dùng" });
            }
        }

        /// <summary>
        /// Change user role via AJAX
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ChangeRole(int id, [FromBody] ChangeRoleRequest request)
        {
            try
            {
                var user = await _userManagementService.GetUserByIdAsync(id);
                
                if (user == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy người dùng" });
                }

                var model = new UserManagementRequestDTO
                {
                    UserId = id,
                    Email = user.Email,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    RoleId = request.RoleId,
                    IsActive = user.IsActive
                };

                var result = await _userManagementService.UpdateUserAsync(model);

                if (result.Success)
                {
                    return Json(new { success = true, message = "Thay đổi vai trò thành công" });
                }

                return Json(new { success = false, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing role for user {UserId}", id);
                return Json(new { success = false, message = "Có lỗi khi thay đổi vai trò" });
            }
        }
    }

    /// <summary>
    /// Request model for AJAX user create/update
    /// </summary>
    public class UserUpdateRequest
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public int RoleId { get; set; }
        public string? Password { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// Request model for changing user role
    /// </summary>
    public class ChangeRoleRequest
    {
        public int RoleId { get; set; }
    }
}
