namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho Email Service - Gửi email
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Gửi email đơn giản
        /// </summary>
        Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody);

        /// <summary>
        /// Gửi email xác thực tài khoản
        /// </summary>
        Task<bool> SendEmailVerificationAsync(string toEmail, string userName, string verificationLink);

        /// <summary>
        /// Gửi email quên mật khẩu
        /// </summary>
        Task<bool> SendPasswordResetEmailAsync(string toEmail, string userName, string resetLink);

        /// <summary>
        /// Gửi email xác nhận đơn hàng
        /// </summary>
        Task<bool> SendOrderConfirmationEmailAsync(string toEmail, string userName, string orderCode, decimal totalAmount);

        /// <summary>
        /// Gửi email cập nhật trạng thái đơn hàng
        /// </summary>
        Task<bool> SendOrderStatusUpdateEmailAsync(string toEmail, string userName, string orderCode, string status);

        /// <summary>
        /// Gửi email thông báo ship hàng
        /// </summary>
        Task<bool> SendOrderShippedEmailAsync(string toEmail, string userName, string orderCode, string trackingNumber);

        /// <summary>
        /// Gửi email thông báo giao hàng thành công
        /// </summary>
        Task<bool> SendOrderDeliveredEmailAsync(string toEmail, string userName, string orderCode);

        /// <summary>
        /// Gửi email hủy đơn hàng
        /// </summary>
        Task<bool> SendOrderCancelledEmailAsync(string toEmail, string userName, string orderCode, string cancelReason);

        /// <summary>
        /// Gửi email chào mừng user mới
        /// </summary>
        Task<bool> SendWelcomeEmailAsync(string toEmail, string userName);
    }
}
