using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities;

namespace MINHTAM_Original.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            ApplicationDbContext context,
            IEmailService emailService,
            ILogger<AuthService> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<AuthResultDTO> RegisterAsync(RegisterRequestDTO request)
        {
            try
            {
                // Kiểm tra email đã tồn tại
                if (await IsEmailExistAsync(request.Email))
                {
                    return new AuthResultDTO
                    {
                        Success = false,
                        Message = "Email đã được sử dụng"
                    };
                }

                // Validate password
                if (!PasswordHelper.IsPasswordValid(request.Password, out var passwordErrors))
                {
                    return new AuthResultDTO
                    {
                        Success = false,
                        Message = "Mật khẩu không hợp lệ",
                        Errors = passwordErrors
                    };
                }

                // Hash password
                var passwordHash = PasswordHelper.HashPassword(request.Password);

                // Tạo user mới với role Customer (RoleId = 3)
                var user = new User
                {
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    FullName = request.FullName,
                    Phone = request.Phone,
                    RoleId = 3, // Customer
                    EmailVerified = false,
                    IsActive = true,
                    LoyaltyPoints = 0,
                    CreatedDate = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Tạo Shopping Cart cho user
                var cart = new ShoppingCart
                {
                    UserId = user.UserId,
                    CreatedDate = DateTime.Now
                };
                _context.ShoppingCarts.Add(cart);
                await _context.SaveChangesAsync();

                // Gửi email chào mừng
                await _emailService.SendWelcomeEmailAsync(user.Email, user.FullName);

                return new AuthResultDTO
                {
                    Success = true,
                    Message = "Đăng ký thành công!"
                };
            }
            catch (Exception ex)
            {
                return new AuthResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra khi đăng ký",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request)
        {
            try
            {
                // Tìm user theo email
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Email == request.Email);

                if (user == null)
                {
                    return new AuthResponseDTO
                    {
                        Success = false,
                        Message = "Tài khoản không tồn tại. Vui lòng kiểm tra lại email hoặc đăng ký tài khoản mới."
                    };
                }

                // Kiểm tra tài khoản có active không
                if (!user.IsActive)
                {
                    return new AuthResponseDTO
                    {
                        Success = false,
                        Message = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên để được hỗ trợ."
                    };
                }

                // Verify password
                if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
                {
                    return new AuthResponseDTO
                    {
                        Success = false,
                        Message = "Mật khẩu không chính xác. Vui lòng thử lại."
                    };
                }

                // Cập nhật last login
                user.LastLoginDate = DateTime.Now;
                await _context.SaveChangesAsync();

                return new AuthResponseDTO
                {
                    Success = true,
                    Message = $"Chào mừng {user.FullName}! Đăng nhập thành công.",
                    UserId = user.UserId,
                    Email = user.Email,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    Avatar = user.Avatar,
                    RoleName = user.Role.RoleName,
                    LoyaltyPoints = user.LoyaltyPoints,
                    EmailVerified = user.EmailVerified
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error for email: {Email}", request.Email);
                return new AuthResponseDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra khi đăng nhập. Vui lòng thử lại sau."
                };
            }
        }

        public async Task<AuthResultDTO> ChangePasswordAsync(int userId, ChangePasswordRequestDTO request)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return new AuthResultDTO { Success = false, Message = "Không tìm thấy người dùng" };
                }

                // Verify current password
                if (!PasswordHelper.VerifyPassword(request.CurrentPassword, user.PasswordHash))
                {
                    return new AuthResultDTO { Success = false, Message = "Mật khẩu hiện tại không đúng" };
                }

                // Validate new password
                if (!PasswordHelper.IsPasswordValid(request.NewPassword, out var passwordErrors))
                {
                    return new AuthResultDTO
                    {
                        Success = false,
                        Message = "Mật khẩu mới không hợp lệ",
                        Errors = passwordErrors
                    };
                }

                // Hash new password and update
                user.PasswordHash = PasswordHelper.HashPassword(request.NewPassword);
                
                // Mark as modified to ensure EF tracks the change
                _context.Users.Update(user);
                
                var result = await _context.SaveChangesAsync();
                
                if (result > 0)
                {
                    return new AuthResultDTO { Success = true, Message = "Đổi mật khẩu thành công" };
                }
                else
                {
                    return new AuthResultDTO { Success = false, Message = "Không thể lưu mật khẩu mới" };
                }
            }
            catch (Exception ex)
            {
                return new AuthResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra: " + ex.Message,
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<AuthResultDTO> ForgotPasswordAsync(ForgotPasswordRequestDTO request)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (user == null)
                {
                    // Không tiết lộ email có tồn tại hay không
                    return new AuthResultDTO
                    {
                        Success = true,
                        Message = "Nếu email tồn tại, link reset mật khẩu đã được gửi"
                    };
                }

                // Generate reset token (trong thực tế nên lưu vào DB với expiry time)
                var token = Guid.NewGuid().ToString();
                var resetLink = $"https://yourdomain.com/reset-password?email={user.Email}&token={token}";

                // Gửi email
                await _emailService.SendPasswordResetEmailAsync(user.Email, user.FullName, resetLink);

                return new AuthResultDTO
                {
                    Success = true,
                    Message = "Link reset mật khẩu đã được gửi đến email của bạn"
                };
            }
            catch (Exception ex)
            {
                return new AuthResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<AuthResultDTO> ResetPasswordAsync(ResetPasswordRequestDTO request)
        {
            try
            {
                // Trong thực tế, cần verify token từ DB
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (user == null)
                {
                    return new AuthResultDTO { Success = false, Message = "Token không hợp lệ" };
                }

                // Validate new password
                if (!PasswordHelper.IsPasswordValid(request.NewPassword, out var passwordErrors))
                {
                    return new AuthResultDTO
                    {
                        Success = false,
                        Message = "Mật khẩu mới không hợp lệ",
                        Errors = passwordErrors
                    };
                }

                user.PasswordHash = PasswordHelper.HashPassword(request.NewPassword);
                await _context.SaveChangesAsync();

                return new AuthResultDTO { Success = true, Message = "Reset mật khẩu thành công" };
            }
            catch (Exception ex)
            {
                return new AuthResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<AuthResultDTO> VerifyEmailAsync(string email, string token)
        {
            try
            {
                // Trong thực tế, verify token
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
                if (user == null)
                {
                    return new AuthResultDTO { Success = false, Message = "Token không hợp lệ" };
                }

                user.EmailVerified = true;
                await _context.SaveChangesAsync();

                return new AuthResultDTO { Success = true, Message = "Xác thực email thành công" };
            }
            catch (Exception ex)
            {
                return new AuthResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<bool> IsEmailExistAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<AuthResponseDTO?> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return null;

            return new AuthResponseDTO
            {
                Success = true,
                UserId = user.UserId,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                Avatar = user.Avatar,
                RoleName = user.Role.RoleName,
                LoyaltyPoints = user.LoyaltyPoints,
                EmailVerified = user.EmailVerified
            };
        }

        public async Task<AuthResponseDTO?> GetUserByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return null;

            return new AuthResponseDTO
            {
                Success = true,
                UserId = user.UserId,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                Avatar = user.Avatar,
                RoleName = user.Role.RoleName,
                LoyaltyPoints = user.LoyaltyPoints,
                EmailVerified = user.EmailVerified
            };
        }
    }
}
