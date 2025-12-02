using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities;

namespace MINHTAM_Original.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReviewService> _logger;

        public ReviewService(ApplicationDbContext context, ILogger<ReviewService> logger)
        {
            _context = context;
            _logger = logger;
        }


        public async Task<List<MINHTAM_Original.Models.DTOs.ReviewDTO>> GetUserReviewsAsync(int userId, int pageNumber = 1, int pageSize = 10)
        {
            var reviews = await _context.Reviews
                .Include(r => r.Product)
                .Include(r => r.ReviewImages)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new MINHTAM_Original.Models.DTOs.ReviewDTO
                {
                    ReviewId = r.ReviewId,
                    ProductId = r.ProductId,
                    ProductName = r.Product.ProductName,
                    ProductImage = r.Product.ProductImages.FirstOrDefault(i => i.IsMain) != null ? r.Product.ProductImages.FirstOrDefault(i => i.IsMain).ImageUrl : "/images/no-image.svg",
                    UserId = r.UserId,
                    UserName = r.User.FullName,
                    UserAvatar = r.User.Avatar,
                    Rating = (MINHTAM_Original.Models.Enums.ReviewRating)r.Rating,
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
            return reviews;
        }

        public async Task<List<EligibleReviewItemDTO>> GetEligibleReviewItemsAsync(int userId, int orderId)
        {
            var deliveredOrder = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Where(o => o.OrderId == orderId && o.UserId == userId && o.Status == nameof(OrderStatus.Delivered))
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.DeliveredDate,
                    Items = o.OrderDetails.Select(od => new
                    {
                        od.OrderDetailId,
                        od.ProductId,
                        od.ProductName,
                        ProductImage = od.ProductImage
                            ?? od.Product.ProductImages
                                .Where(i => i.IsMain)
                                .Select(i => i.ImageUrl)
                                .FirstOrDefault()
                            ?? "/images/no-image.svg",
                        od.VariantInfo,
                        od.TotalPrice
                    })
                })
                .FirstOrDefaultAsync();

            if (deliveredOrder == null)
            {
                return new List<EligibleReviewItemDTO>();
            }

            var reviewedItems = await _context.Reviews
                .Where(r => r.OrderDetailId.HasValue && r.UserId == userId)
                .Select(r => r.OrderDetailId!.Value)
                .ToListAsync();

            return deliveredOrder.Items
                .Where(item => !reviewedItems.Contains(item.OrderDetailId))
                .Select(item => new EligibleReviewItemDTO
                {
                    OrderId = deliveredOrder.OrderId,
                    OrderCode = deliveredOrder.OrderCode,
                    DeliveredDate = deliveredOrder.DeliveredDate,
                    ProductId = item.ProductId,
                    OrderDetailId = item.OrderDetailId,
                    ProductName = item.ProductName,
                    ProductImage = item.ProductImage,
                    VariantInfo = item.VariantInfo,
                    TotalPrice = item.TotalPrice
                })
                .ToList();
        }

        public async Task<PagedResultDTO<ReviewDTO>> GetProductReviewsAsync(int productId, int pageNumber = 1, int pageSize = 10, bool onlyApproved = true)
        {
            var query = _context.Reviews
                .Include(r => r.User)
                .Include(r => r.ReviewImages)
                .Where(r => r.ProductId == productId);

            if (onlyApproved)
            {
                query = query.Where(r => r.IsApproved);
            }

            var totalCount = await query.CountAsync();
            var reviews = await query
                .OrderByDescending(r => r.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new ReviewDTO
                {
                    ReviewId = r.ReviewId,
                    ProductId = r.ProductId,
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

            return new PagedResultDTO<ReviewDTO>
            {
                Items = reviews,
                TotalItems = totalCount,
                CurrentPage = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PagedResultDTO<ReviewDTO>> GetAllReviewsAsync(int pageNumber = 1, int pageSize = 20, bool? isApproved = null)
        {
            var query = _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Product)
                    .ThenInclude(p => p.ProductImages)
                .Include(r => r.ReviewImages)
                .AsQueryable();

            if (isApproved.HasValue)
            {
                query = query.Where(r => r.IsApproved == isApproved.Value);
            }

            var totalCount = await query.CountAsync();
            var reviews = await query
                .OrderByDescending(r => r.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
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

            return new PagedResultDTO<ReviewDTO>
            {
                Items = reviews,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                CurrentPage = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<ReviewDTO?> GetReviewByIdAsync(int reviewId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Product)
                    .ThenInclude(p => p.ProductImages)
                .Include(r => r.ReviewImages)
                .Where(r => r.ReviewId == reviewId)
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
                .FirstOrDefaultAsync();
        }

        public async Task<ProfileOperationResultDTO> CreateReviewAsync(int userId, CreateReviewRequestDTO request)
        {
            try
            {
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
                    IsApproved = false,
                    CreatedDate = DateTime.Now
                };

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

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

        public async Task<bool> ApproveReviewAsync(int reviewId)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(reviewId);
                if (review == null) return false;

                review.IsApproved = true;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving review {ReviewId}", reviewId);
                return false;
            }
        }

        public async Task<bool> RejectReviewAsync(int reviewId)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(reviewId);
                if (review == null) return false;

                review.IsApproved = false;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting review {ReviewId}", reviewId);
                return false;
            }
        }

        public async Task<bool> ReplyReviewAsync(int reviewId, string adminReply)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(reviewId);
                if (review == null) return false;

                review.AdminReply = adminReply;
                review.RepliedDate = DateTime.Now;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error replying to review {ReviewId}", reviewId);
                return false;
            }
        }

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            try
            {
                var review = await _context.Reviews
                    .Include(r => r.ReviewImages)
                    .FirstOrDefaultAsync(r => r.ReviewId == reviewId);

                if (review == null) return false;

                _context.ReviewImages.RemoveRange(review.ReviewImages);
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting review {ReviewId}", reviewId);
                return false;
            }
        }

        public async Task<double> GetAverageRatingAsync(int productId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.ProductId == productId && r.IsApproved)
                .ToListAsync();

            if (!reviews.Any()) return 0;

            return Math.Round(reviews.Average(r => (int)r.Rating), 1);
        }

        public async Task<Dictionary<int, int>> GetRatingCountAsync(int productId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.ProductId == productId && r.IsApproved)
                .ToListAsync();

            return new Dictionary<int, int>
            {
                { 5, reviews.Count(r => (int)r.Rating == 5) },
                { 4, reviews.Count(r => (int)r.Rating == 4) },
                { 3, reviews.Count(r => (int)r.Rating == 3) },
                { 2, reviews.Count(r => (int)r.Rating == 2) },
                { 1, reviews.Count(r => (int)r.Rating == 1) }
            };
        }

        public async Task<bool> HasUserReviewedProductAsync(int userId, int productId)
        {
            return await _context.Reviews
                .AnyAsync(r => r.UserId == userId && r.ProductId == productId);
        }
    }
}










