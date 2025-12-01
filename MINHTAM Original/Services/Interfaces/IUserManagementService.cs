using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho User Management Service - Quản lý users (Admin)
    /// </summary>
    public interface IUserManagementService
    {
        /// <summary>
        /// Lấy danh sách users có phân trang
        /// </summary>
        Task<PagedResultDTO<UserDTO>> GetUsersAsync(int pageNumber = 1, int pageSize = 20, string? searchKeyword = null, int? roleId = null);

        /// <summary>
        /// Lấy user theo ID
        /// </summary>
        Task<UserDTO?> GetUserByIdAsync(int userId);

        /// <summary>
        /// Tạo user mới
        /// </summary>
        Task<AdminOperationResultDTO> CreateUserAsync(UserManagementRequestDTO request);

        /// <summary>
        /// Cập nhật user
        /// </summary>
        Task<AdminOperationResultDTO> UpdateUserAsync(UserManagementRequestDTO request);

        /// <summary>
        /// Xóa user
        /// </summary>
        Task<bool> DeleteUserAsync(int userId);

        /// <summary>
        /// Kích hoạt/Vô hiệu hóa user
        /// </summary>
        Task<bool> ToggleUserStatusAsync(int userId);

        /// <summary>
        /// Reset mật khẩu user
        /// </summary>
        Task<AdminOperationResultDTO> ResetUserPasswordAsync(int userId, string newPassword);

        /// <summary>
        /// Lấy thống kê users
        /// </summary>
        Task<Dictionary<string, int>> GetUserStatisticsAsync();

        /// <summary>
        /// Lấy danh sách tất cả các roles
        /// </summary>
        Task<List<RoleDTO>> GetAllRolesAsync();
    }
}
