using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MINHTAM_Original.Services.Interfaces;

namespace MINHTAM_Original.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(
                    _configuration["EmailSettings:SenderName"],
                    _configuration["EmailSettings:SenderEmail"]
                ));
                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = subject;

                var builder = new BodyBuilder { HtmlBody = htmlBody };
                email.Body = builder.ToMessageBody();

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(
                    _configuration["EmailSettings:SmtpServer"],
                    int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587"),
                    SecureSocketOptions.StartTls
                );

                await smtp.AuthenticateAsync(
                    _configuration["EmailSettings:SmtpUsername"],
                    _configuration["EmailSettings:SmtpPassword"]
                );

                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {Email}", toEmail);
                return false;
            }
        }

        public async Task<bool> SendEmailVerificationAsync(string toEmail, string userName, string verificationLink)
        {
            var subject = "Xác thực email - MINHTAM Original";
            var htmlBody = $@"
                <h2>Xin chào {userName},</h2>
                <p>Cảm ơn bạn đã đăng ký tài khoản tại MINHTAM Original Fashion Store.</p>
                <p>Vui lòng click vào link dưới đây để xác thực email của bạn:</p>
                <p><a href='{verificationLink}'>Xác thực email</a></p>
                <p>Link này sẽ hết hạn sau 24 giờ.</p>
                <p>Trân trọng,<br>MINHTAM Original Team</p>
            ";

            return await SendEmailAsync(toEmail, subject, htmlBody);
        }

        public async Task<bool> SendPasswordResetEmailAsync(string toEmail, string userName, string resetLink)
        {
            var subject = "Reset mật khẩu - MINHTAM Original";
            var htmlBody = $@"
                <h2>Xin chào {userName},</h2>
                <p>Chúng tôi nhận được yêu cầu reset mật khẩu cho tài khoản của bạn.</p>
                <p>Vui lòng click vào link dưới đây để đặt lại mật khẩu:</p>
                <p><a href='{resetLink}'>Reset mật khẩu</a></p>
                <p>Link này sẽ hết hạn sau 1 giờ.</p>
                <p>Nếu bạn không yêu cầu reset mật khẩu, vui lòng bỏ qua email này.</p>
                <p>Trân trọng,<br>MINHTAM Original Team</p>
            ";

            return await SendEmailAsync(toEmail, subject, htmlBody);
        }

        public async Task<bool> SendOrderConfirmationEmailAsync(string toEmail, string userName, string orderCode, decimal totalAmount)
        {
            var subject = $"Xác nhận đơn hàng #{orderCode} - MINHTAM Original";
            var htmlBody = $@"
                <h2>Xin chào {userName},</h2>
                <p>Cảm ơn bạn đã đặt hàng tại MINHTAM Original Fashion Store!</p>
                <p><strong>Mã đơn hàng:</strong> {orderCode}</p>
                <p><strong>Tổng tiền:</strong> {totalAmount:N0} VNĐ</p>
                <p>Chúng tôi sẽ xử lý đơn hàng của bạn trong thời gian sớm nhất.</p>
                <p>Bạn có thể theo dõi đơn hàng tại trang <a href='https://yourdomain.com/profile/orders'>Đơn hàng của tôi</a></p>
                <p>Trân trọng,<br>MINHTAM Original Team</p>
            ";

            return await SendEmailAsync(toEmail, subject, htmlBody);
        }

        public async Task<bool> SendOrderStatusUpdateEmailAsync(string toEmail, string userName, string orderCode, string status)
        {
            var subject = $"Cập nhật đơn hàng #{orderCode} - MINHTAM Original";
            var htmlBody = $@"
                <h2>Xin chào {userName},</h2>
                <p>Đơn hàng #{orderCode} của bạn đã được cập nhật trạng thái: <strong>{status}</strong></p>
                <p>Bạn có thể xem chi tiết đơn hàng tại trang <a href='https://yourdomain.com/profile/orders'>Đơn hàng của tôi</a></p>
                <p>Trân trọng,<br>MINHTAM Original Team</p>
            ";

            return await SendEmailAsync(toEmail, subject, htmlBody);
        }

        public async Task<bool> SendOrderShippedEmailAsync(string toEmail, string userName, string orderCode, string trackingNumber)
        {
            var subject = $"Đơn hàng #{orderCode} đã được giao cho đơn vị vận chuyển - MINHTAM Original";
            var htmlBody = $@"
                <h2>Xin chào {userName},</h2>
                <p>Đơn hàng #{orderCode} của bạn đã được giao cho đơn vị vận chuyển.</p>
                <p><strong>Mã vận đơn:</strong> {trackingNumber}</p>
                <p>Đơn hàng sẽ được giao đến bạn trong 2-3 ngày làm việc.</p>
                <p>Trân trọng,<br>MINHTAM Original Team</p>
            ";

            return await SendEmailAsync(toEmail, subject, htmlBody);
        }

        public async Task<bool> SendOrderDeliveredEmailAsync(string toEmail, string userName, string orderCode)
        {
            var subject = $"Đơn hàng #{orderCode} đã được giao thành công - MINHTAM Original";
            var htmlBody = $@"
                <h2>Xin chào {userName},</h2>
                <p>Đơn hàng #{orderCode} của bạn đã được giao thành công!</p>
                <p>Cảm ơn bạn đã mua sắm tại MINHTAM Original Fashion Store.</p>
                <p>Hãy để lại đánh giá sản phẩm để giúp chúng tôi cải thiện dịch vụ nhé!</p>
                <p>Trân trọng,<br>MINHTAM Original Team</p>
            ";

            return await SendEmailAsync(toEmail, subject, htmlBody);
        }

        public async Task<bool> SendOrderCancelledEmailAsync(string toEmail, string userName, string orderCode, string cancelReason)
        {
            var subject = $"Đơn hàng #{orderCode} đã bị hủy - MINHTAM Original";
            var htmlBody = $@"
                <h2>Xin chào {userName},</h2>
                <p>Đơn hàng #{orderCode} của bạn đã bị hủy.</p>
                <p><strong>Lý do hủy:</strong> {cancelReason}</p>
                <p>Nếu có bất kỳ thắc mắc nào, vui lòng liên hệ với chúng tôi.</p>
                <p>Trân trọng,<br>MINHTAM Original Team</p>
            ";

            return await SendEmailAsync(toEmail, subject, htmlBody);
        }

        public async Task<bool> SendWelcomeEmailAsync(string toEmail, string userName)
        {
            var subject = "Chào mừng đến với MINHTAM Original Fashion Store!";
            var htmlBody = $@"
                <h2>Xin chào {userName},</h2>
                <p>Chào mừng bạn đến với MINHTAM Original Fashion Store!</p>
                <p>Cảm ơn bạn đã đăng ký tài khoản. Chúng tôi rất vui được phục vụ bạn.</p>
                <p>Khám phá các sản phẩm thời trang mới nhất tại <a href='https://yourdomain.com'>website của chúng tôi</a></p>
                <p>Trân trọng,<br>MINHTAM Original Team</p>
            ";

            return await SendEmailAsync(toEmail, subject, htmlBody);
        }
    }
}
