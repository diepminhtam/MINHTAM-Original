using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities;

namespace MINHTAM_Original.Services.Implementations
{
    public class ProfileService : IProfileService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProfileService> _logger;

        public ProfileService(ApplicationDbContext context, ILogger<ProfileService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ProfileDTO?> GetProfileAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return null;

            var orders = await _context.Orders.Where(o => o.UserId == userId).ToListAsync();
            var completedOrders = orders.Count(o => o.Status == nameof(OrderStatus.Delivered));
            var totalSpent = orders.Where(o => o.Status == nameof(OrderStatus.Delivered)).Sum(o => o.TotalAmount);

            return new ProfileDTO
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
                LoyaltyPoints = user.LoyaltyPoints,
                CreatedDate = user.CreatedDate,
                LastLoginDate = user.LastLoginDate,
                TotalOrders = orders.Count,
                CompletedOrders = completedOrders,
                TotalSpent = totalSpent
            };
        }

        public async Task<ProfileOperationResultDTO> UpdateProfileAsync(int userId, UpdateProfileRequestDTO request)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return new ProfileOperationResultDTO
                    {
                        Success = false,
                        Message = "Không tìm thấy người dùng"
                    };
                }

                user.FullName = request.FullName;
                user.Phone = request.Phone;
                user.DateOfBirth = request.DateOfBirth;
                user.Gender = request.Gender?.ToString();

                await _context.SaveChangesAsync();

                return new ProfileOperationResultDTO
                {
                    Success = true,
                    Message = "Cập nhật thông tin thành công"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for user {UserId}", userId);
                return new ProfileOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ProfileOperationResultDTO> UpdateAvatarAsync(int userId, string avatarUrl)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return new ProfileOperationResultDTO
                    {
                        Success = false,
                        Message = "Không tìm thấy người dùng"
                    };
                }

                user.Avatar = avatarUrl;
                await _context.SaveChangesAsync();

                return new ProfileOperationResultDTO
                {
                    Success = true,
                    Message = "Cập nhật avatar thành công"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating avatar for user {UserId}", userId);
                return new ProfileOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra"
                };
            }
        }

        public async Task<List<AddressDTO>> GetAddressesAsync(int userId)
        {
            return await _context.Addresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ThenByDescending(a => a.CreatedDate)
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
        }

        public async Task<AddressDTO?> GetDefaultAddressAsync(int userId)
        {
            var address = await _context.Addresses
                .Where(a => a.UserId == userId && a.IsDefault)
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
                .FirstOrDefaultAsync();

            return address;
        }

        public async Task<ProfileOperationResultDTO> AddAddressAsync(int userId, AddressRequestDTO request)
        {
            try
            {
                // Nếu là default, bỏ default của các địa chỉ khác
                if (request.IsDefault)
                {
                    var existingAddresses = await _context.Addresses.Where(a => a.UserId == userId).ToListAsync();
                    foreach (var addr in existingAddresses)
                    {
                        addr.IsDefault = false;
                    }
                }

                var address = new Address
                {
                    UserId = userId,
                    RecipientName = request.RecipientName,
                    Phone = request.Phone,
                    AddressLine = request.AddressLine,
                    Ward = request.Ward,
                    District = request.District,
                    City = request.City,
                    IsDefault = request.IsDefault,
                    CreatedDate = DateTime.Now
                };

                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();

                return new ProfileOperationResultDTO
                {
                    Success = true,
                    Message = "Thêm địa chỉ thành công"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding address for user {UserId}", userId);
                return new ProfileOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra"
                };
            }
        }

        public async Task<ProfileOperationResultDTO> UpdateAddressAsync(int userId, AddressRequestDTO request)
        {
            try
            {
                if (!request.AddressId.HasValue)
                {
                    return new ProfileOperationResultDTO
                    {
                        Success = false,
                        Message = "AddressId là bắt buộc"
                    };
                }

                var address = await _context.Addresses
                    .FirstOrDefaultAsync(a => a.AddressId == request.AddressId.Value && a.UserId == userId);

                if (address == null)
                {
                    return new ProfileOperationResultDTO
                    {
                        Success = false,
                        Message = "Không tìm thấy địa chỉ"
                    };
                }

                // Nếu là default, bỏ default của các địa chỉ khác
                if (request.IsDefault && !address.IsDefault)
                {
                    var existingAddresses = await _context.Addresses.Where(a => a.UserId == userId && a.AddressId != address.AddressId).ToListAsync();
                    foreach (var addr in existingAddresses)
                    {
                        addr.IsDefault = false;
                    }
                }

                address.RecipientName = request.RecipientName;
                address.Phone = request.Phone;
                address.AddressLine = request.AddressLine;
                address.Ward = request.Ward;
                address.District = request.District;
                address.City = request.City;
                address.IsDefault = request.IsDefault;
                address.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                return new ProfileOperationResultDTO
                {
                    Success = true,
                    Message = "Cập nhật địa chỉ thành công"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating address for user {UserId}", userId);
                return new ProfileOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra"
                };
            }
        }

        public async Task<bool> DeleteAddressAsync(int userId, int addressId)
        {
            try
            {
                var address = await _context.Addresses
                    .FirstOrDefaultAsync(a => a.AddressId == addressId && a.UserId == userId);

                if (address == null) return false;

                _context.Addresses.Remove(address);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting address {AddressId}", addressId);
                return false;
            }
        }

        public async Task<bool> SetDefaultAddressAsync(int userId, int addressId)
        {
            try
            {
                var address = await _context.Addresses
                    .FirstOrDefaultAsync(a => a.AddressId == addressId && a.UserId == userId);

                if (address == null) return false;

                // Bỏ default của tất cả địa chỉ
                var allAddresses = await _context.Addresses.Where(a => a.UserId == userId).ToListAsync();
                foreach (var addr in allAddresses)
                {
                    addr.IsDefault = false;
                }

                // Set default cho địa chỉ được chọn
                address.IsDefault = true;
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting default address {AddressId}", addressId);
                return false;
            }
        }

        public async Task<List<WishlistItemDTO>> GetWishlistAsync(int userId)
        {
            return await _context.Wishlists
                .Include(w => w.Product)
                    .ThenInclude(p => p.ProductImages)
                .Include(w => w.Product.ProductVariants)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedDate)
                .Select(w => new WishlistItemDTO
                {
                    WishlistId = w.WishlistId,
                    ProductId = w.ProductId,
                    ProductName = w.Product.ProductName,
                    ProductSlug = w.Product.Slug,
                    ProductImage = w.Product.ProductImages.FirstOrDefault(i => i.IsMain)!.ImageUrl ?? "/images/no-image.svg",
                    BasePrice = w.Product.BasePrice,
                    SalePrice = w.Product.SalePrice,
                    IsInStock = w.Product.TotalStock > 0,
                    AddedDate = w.AddedDate
                })
                .ToListAsync();
        }

        public async Task<bool> AddToWishlistAsync(int userId, int productId)
        {
            try
            {
                // Kiểm tra đã tồn tại chưa
                var exists = await _context.Wishlists
                    .AnyAsync(w => w.UserId == userId && w.ProductId == productId);

                if (exists) return false;

                var wishlist = new Wishlist
                {
                    UserId = userId,
                    ProductId = productId,
                    AddedDate = DateTime.Now
                };

                _context.Wishlists.Add(wishlist);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding to wishlist for user {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> RemoveFromWishlistAsync(int userId, int wishlistId)
        {
            try
            {
                var wishlist = await _context.Wishlists
                    .FirstOrDefaultAsync(w => w.WishlistId == wishlistId && w.UserId == userId);

                if (wishlist == null) return false;

                _context.Wishlists.Remove(wishlist);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing from wishlist {WishlistId}", wishlistId);
                return false;
            }
        }

        public async Task<bool> IsInWishlistAsync(int userId, int productId)
        {
            return await _context.Wishlists
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);
        }

        public async Task<ProfileOperationResultDTO> CreateReviewAsync(int userId, CreateReviewRequestDTO request)
        {
            try
            {
                // Kiểm tra user đã review sản phẩm này chưa
                var existingReview = await _context.Reviews
                    .AnyAsync(r => r.UserId == userId && r.ProductId == request.ProductId);

                if (existingReview)
                {
                    return new ProfileOperationResultDTO
                    {
                        Success = false,
                        Message = "Bạn đã đánh giá sản phẩm này rồi"
                    };
                }

                var review = new Review
                {
                    UserId = userId,
                    ProductId = request.ProductId,
                    OrderDetailId = request.OrderDetailId,
                    Rating = (int)request.Rating,
                    Title = request.Title,
                    Comment = request.Comment,
                    IsVerifiedPurchase = request.OrderDetailId.HasValue,
                    IsApproved = false, // Cần admin duyệt
                    CreatedDate = DateTime.Now
                };

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                // Thêm hình ảnh review
                foreach (var imageUrl in request.ImageUrls)
                {
                    var reviewImage = new ReviewImage
                    {
                        ReviewId = review.ReviewId,
                        ImageUrl = imageUrl,
                        CreatedDate = DateTime.Now
                    };
                    _context.ReviewImages.Add(reviewImage);
                }

                await _context.SaveChangesAsync();

                return new ProfileOperationResultDTO
                {
                    Success = true,
                    Message = "Gửi đánh giá thành công. Đánh giá của bạn sẽ được hiển thị sau khi được duyệt."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating review for user {UserId}", userId);
                return new ProfileOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra"
                };
            }
        }

        public async Task<List<ReviewDTO>> GetUserReviewsAsync(int userId)
        {
            return await _context.Reviews
                .Include(r => r.Product)
                    .ThenInclude(p => p.ProductImages)
                .Include(r => r.ReviewImages)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedDate)
                .Select(r => new ReviewDTO
                {
                    ReviewId = r.ReviewId,
                    ProductId = r.ProductId,
                    ProductName = r.Product.ProductName,
                    ProductImage = r.Product.ProductImages.FirstOrDefault(i => i.IsMain)!.ImageUrl ?? "/images/no-image.svg",
                    UserId = r.UserId,
                    UserName = r.User.FullName,
                    UserAvatar = r.User.Avatar,
                    Rating = (ReviewRating)r.Rating,
                    Title = r.Title,
                    Comment = r.Comment,
                    IsVerifiedPurchase = r.IsVerifiedPurchase,
                    IsApproved = r.IsApproved,
                    AdminReply = r.AdminReply,
                    RepliedDate = r.RepliedDate,
                    CreatedDate = r.CreatedDate,
                    ImageUrls = r.ReviewImages.Select(ri => ri.ImageUrl).ToList()
                })
                .ToListAsync();
        }

        public async Task<bool> UpdateLoyaltyPointsAsync(int userId, int points, bool isAdd)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return false;

                if (isAdd)
                {
                    user.LoyaltyPoints += points;
                }
                else
                {
                    if (user.LoyaltyPoints < points) return false;
                    user.LoyaltyPoints -= points;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loyalty points for user {UserId}", userId);
                return false;
            }
        }
    }
}
