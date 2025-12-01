using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities;

namespace MINHTAM_Original.Services.Implementations
{
    public class UserManagementService : IUserManagementService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserManagementService> _logger;

        public UserManagementService(ApplicationDbContext context, ILogger<UserManagementService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<PagedResultDTO<UserDTO>> GetUsersAsync(int pageNumber = 1, int pageSize = 20, string? searchKeyword = null, int? roleId = null)
        {
            var query = _context.Users
                .Include(u => u.Role)
                .AsQueryable();

            if (roleId.HasValue)
            {
                query = query.Where(u => u.RoleId == roleId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                var searchTerm = searchKeyword.ToLower();
                query = query.Where(u => u.Email.ToLower().Contains(searchTerm) ||
                                        u.FullName.ToLower().Contains(searchTerm) ||
                                        (u.Phone != null && u.Phone.Contains(searchTerm)));
            }

            query = query.OrderByDescending(u => u.CreatedDate);

            var totalCount = await query.CountAsync();
            var users = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserDTO
                {
                    UserId = u.UserId,
                    Email = u.Email,
                    FullName = u.FullName,
                    Phone = u.Phone,
                    DateOfBirth = u.DateOfBirth,
                    Gender = !string.IsNullOrEmpty(u.Gender) ? Enum.Parse<Gender>(u.Gender) : null,
                    GenderDisplay = !string.IsNullOrEmpty(u.Gender) ? EnumMapper.GetDisplayName(Enum.Parse<Gender>(u.Gender)) : null,
                    Avatar = u.Avatar,
                    EmailVerified = u.EmailVerified,
                    IsActive = u.IsActive,
                    LoyaltyPoints = u.LoyaltyPoints,
                    RoleId = u.RoleId,
                    RoleName = u.Role.RoleName,
                    CreatedDate = u.CreatedDate,
                    LastLoginDate = u.LastLoginDate
                })
                .ToListAsync();

            return new PagedResultDTO<UserDTO>
            {
                Items = users,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                CurrentPage = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<UserDTO?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .Where(u => u.UserId == userId)
                .Select(u => new UserDTO
                {
                    UserId = u.UserId,
                    Email = u.Email,
                    FullName = u.FullName,
                    Phone = u.Phone,
                    DateOfBirth = u.DateOfBirth,
                    Gender = !string.IsNullOrEmpty(u.Gender) ? Enum.Parse<Gender>(u.Gender) : null,
                    GenderDisplay = !string.IsNullOrEmpty(u.Gender) ? EnumMapper.GetDisplayName(Enum.Parse<Gender>(u.Gender)) : null,
                    Avatar = u.Avatar,
                    EmailVerified = u.EmailVerified,
                    IsActive = u.IsActive,
                    LoyaltyPoints = u.LoyaltyPoints,
                    RoleId = u.RoleId,
                    RoleName = u.Role.RoleName,
                    CreatedDate = u.CreatedDate,
                    LastLoginDate = u.LastLoginDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<AdminOperationResultDTO> CreateUserAsync(UserManagementRequestDTO request)
        {
            try
            {
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (existingUser != null)
                {
                    return new AdminOperationResultDTO
                    {
                        Success = false,
                        Message = "Email đã tồn tại"
                    };
                }

                if (!PasswordHelper.IsPasswordValid(request.Password, out var passwordErrors))
                {
                    return new AdminOperationResultDTO
                    {
                        Success = false,
                        Message = "Mật khẩu không hợp lệ: " + string.Join(", ", passwordErrors)
                    };
                }

                var user = new User
                {
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    FullName = request.FullName,
                    Phone = request.Phone,
                    DateOfBirth = request.DateOfBirth,
                    Gender = request.Gender?.ToString(),
                    EmailVerified = request.EmailVerified,
                    IsActive = request.IsActive,
                    RoleId = request.RoleId,
                    CreatedDate = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return new AdminOperationResultDTO
                {
                    Success = true,
                    Message = "Tạo user thành công",
                    Data = user.UserId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return new AdminOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra khi tạo user"
                };
            }
        }

        public async Task<AdminOperationResultDTO> UpdateUserAsync(UserManagementRequestDTO request)
        {
            try
            {
                var user = await _context.Users.FindAsync(request.UserId);
                if (user == null)
                {
                    return new AdminOperationResultDTO
                    {
                        Success = false,
                        Message = "Không tìm thấy user"
                    };
                }

                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == request.Email && u.UserId != request.UserId);
                if (existingUser != null)
                {
                    return new AdminOperationResultDTO
                    {
                        Success = false,
                        Message = "Email đã tồn tại"
                    };
                }

                user.Email = request.Email;
                user.FullName = request.FullName;
                user.Phone = request.Phone;
                user.DateOfBirth = request.DateOfBirth;
                user.Gender = request.Gender?.ToString();
                user.EmailVerified = request.EmailVerified;
                user.IsActive = request.IsActive;
                user.RoleId = request.RoleId;

                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    if (!PasswordHelper.IsPasswordValid(request.Password, out var passwordErrors))
                    {
                        return new AdminOperationResultDTO
                        {
                            Success = false,
                            Message = "Mật khẩu không hợp lệ: " + string.Join(", ", passwordErrors)
                        };
                    }
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                }

                await _context.SaveChangesAsync();

                return new AdminOperationResultDTO
                {
                    Success = true,
                    Message = "Cập nhật user thành công"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId}", request.UserId);
                return new AdminOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra khi cập nhật user"
                };
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return false;

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", userId);
                return false;
            }
        }

        public async Task<UserDetailDTO?> GetUserDetailAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return null;

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .ToListAsync();

            var addresses = await _context.Addresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .Select(a => new AddressDTO
                {
                    AddressId = a.AddressId,
                    RecipientName = a.RecipientName,
                    Phone = a.Phone,
                    AddressLine = a.AddressLine,
                    Ward = a.Ward,
                    District = a.District,
                    City = a.City,
                    IsDefault = a.IsDefault,
                    CreatedDate = a.CreatedDate
                })
                .ToListAsync();

            return new UserDetailDTO
            {
                UserId = user.UserId,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                DateOfBirth = user.DateOfBirth,
                Gender = !string.IsNullOrEmpty(user.Gender) ? Enum.Parse<Gender>(user.Gender) : null,
                GenderDisplay = !string.IsNullOrEmpty(user.Gender) ? EnumMapper.GetDisplayName(Enum.Parse<Gender>(user.Gender)) : null,
                Avatar = user.Avatar,
                EmailVerified = user.EmailVerified,
                IsActive = user.IsActive,
                LoyaltyPoints = user.LoyaltyPoints,
                RoleId = user.RoleId,
                RoleName = user.Role.RoleName,
                CreatedDate = user.CreatedDate,
                LastLoginDate = user.LastLoginDate,
                TotalOrders = orders.Count,
                CompletedOrders = orders.Count(o => o.Status == nameof(OrderStatus.Delivered)),
                TotalSpent = orders.Where(o => o.Status == nameof(OrderStatus.Delivered)).Sum(o => o.TotalAmount),
                Addresses = addresses
            };
        }

        public async Task<bool> UpdateUserRoleAsync(int userId, int roleId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return false;

                var role = await _context.Roles.FindAsync(roleId);
                if (role == null) return false;

                user.RoleId = roleId;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user role {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> ToggleUserStatusAsync(int userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return false;

                user.IsActive = !user.IsActive;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling user status {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> VerifyUserEmailAsync(int userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return false;

                user.EmailVerified = true;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying user email {UserId}", userId);
                return false;
            }
        }

        public async Task<AdminOperationResultDTO> ResetUserPasswordAsync(int userId, string newPassword)
        {
            try
            {
                if (!PasswordHelper.IsPasswordValid(newPassword, out var passwordErrors))
                {
                    return new AdminOperationResultDTO
                    {
                        Success = false,
                        Message = "Mật khẩu không hợp lệ: " + string.Join(", ", passwordErrors)
                    };
                }

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return new AdminOperationResultDTO
                    {
                        Success = false,
                        Message = "Không tìm thấy user"
                    };
                }

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

                await _context.SaveChangesAsync();

                return new AdminOperationResultDTO
                {
                    Success = true,
                    Message = "Reset mật khẩu thành công"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password for user {UserId}", userId);
                return new AdminOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra khi reset mật khẩu"
                };
            }
        }

        public async Task<List<RoleDTO>> GetAllRolesAsync()
        {
            return await _context.Roles
                .OrderBy(r => r.RoleId)
                .Select(r => new RoleDTO
                {
                    RoleId = r.RoleId,
                    RoleName = r.RoleName,
                    Description = r.Description,
                    UserCount = r.Users.Count
                })
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetUserStatisticsAsync()
        {
            var totalUsers = await _context.Users.CountAsync();
            var activeUsers = await _context.Users.CountAsync(u => u.IsActive);
            var verifiedUsers = await _context.Users.CountAsync(u => u.EmailVerified);
            var newUsersThisMonth = await _context.Users
                .CountAsync(u => u.CreatedDate.Month == DateTime.Now.Month && u.CreatedDate.Year == DateTime.Now.Year);

            return new Dictionary<string, int>
            {
                { "TotalUsers", totalUsers },
                { "ActiveUsers", activeUsers },
                { "InactiveUsers", totalUsers - activeUsers },
                { "VerifiedUsers", verifiedUsers },
                { "UnverifiedUsers", totalUsers - verifiedUsers },
                { "NewUsersThisMonth", newUsersThisMonth }
            };
        }
    }
}

