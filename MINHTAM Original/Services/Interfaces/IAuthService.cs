using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Authentication Service - Xử lý đăng ký, đăng nhập, quên mật khẩu
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Đăng ký tài khoản mới
        /// </summary>
        Task<AuthResultDTO> RegisterAsync(RegisterRequestDTO request);

        /// <summary>
        /// Đăng nhập
        /// </summary>
        Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request);

        /// <summary>
        /// Đổi mật khẩu
        /// </summary>
        Task<AuthResultDTO> ChangePasswordAsync(int userId, ChangePasswordRequestDTO request);

        /// <summary>
        /// Gửi email quên mật khẩu
        /// </summary>
        Task<AuthResultDTO> ForgotPasswordAsync(ForgotPasswordRequestDTO request);

        /// <summary>
        /// Reset mật khẩu
        /// </summary>
        Task<AuthResultDTO> ResetPasswordAsync(ResetPasswordRequestDTO request);

        /// <summary>
        /// Xác thực email
        /// </summary>
        Task<AuthResultDTO> VerifyEmailAsync(string email, string token);

        /// <summary>
        /// Kiểm tra email đã tồn tại chưa
        /// </summary>
        Task<bool> IsEmailExistAsync(string email);

        /// <summary>
        /// Lấy thông tin user theo ID
        /// </summary>
        Task<AuthResponseDTO?> GetUserByIdAsync(int userId);

        /// <summary>
        /// Lấy thông tin user theo Email
        /// </summary>
        Task<AuthResponseDTO?> GetUserByEmailAsync(string email);
    }
}
