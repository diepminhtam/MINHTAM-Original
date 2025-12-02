using MINHTAM_Original.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.DTOs
{
    #region Request DTOs

    /// <summary>
    /// DTO cho cập nhật thông tin cá nhân
    /// </summary>
    public class UpdateProfileRequestDTO
    {
        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [MaxLength(20)]
        public string? Phone { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public Gender? Gender { get; set; }

        // Avatar sẽ được xử lý riêng qua upload file
    }

    /// <summary>
    /// DTO cho thêm/cập nhật địa chỉ giao hàng
    /// </summary>
    public class AddressRequestDTO
    {
        public int? AddressId { get; set; }

        [Required(ErrorMessage = "Tên người nhận là bắt buộc")]
        [MaxLength(100)]
        public string RecipientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Địa chỉ là bắt buộc")]
        [MaxLength(255)]
        public string AddressLine { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phường/Xã là bắt buộc")]
        [MaxLength(100)]
        public string Ward { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quận/Huyện là bắt buộc")]
        [MaxLength(100)]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tỉnh/Thành phố là bắt buộc")]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        public bool IsDefault { get; set; }
    }

    /// <summary>
    /// DTO cho thêm sản phẩm vào wishlist
    /// </summary>
    public class AddToWishlistRequestDTO
    {
        [Required]
        public int ProductId { get; set; }
    }

    /// <summary>
    /// DTO cho đánh giá sản phẩm
    /// </summary>
    public class CreateReviewRequestDTO
    {
        [Required]
        public int ProductId { get; set; }

        public int? OrderDetailId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Đánh giá từ 1-5 sao")]
        public ReviewRating Rating { get; set; }

        [MaxLength(200)]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Nội dung đánh giá là bắt buộc")]
        [MaxLength(1000)]
        public string Comment { get; set; } = string.Empty;

        // Danh sách hình ảnh đánh giá (URLs)
        public List<string> ImageUrls { get; set; } = new();
    }

    #endregion

    #region Response DTOs

    /// <summary>
    /// DTO trả về thông tin profile
    /// </summary>
    public class ProfileDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? GenderDisplay { get; set; }
        public string? Avatar { get; set; }
        public bool EmailVerified { get; set; }
        public int LoyaltyPoints { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }

        // Statistics
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public decimal TotalSpent { get; set; }
    }

    /// <summary>
    /// DTO cho địa chỉ giao hàng
    /// </summary>
    public class AddressDTO
    {
        public int AddressId { get; set; }
        public string RecipientName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string AddressLine { get; set; } = string.Empty;
        public string Ward { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string FullAddress => $"{AddressLine}, {Ward}, {District}, {City}";
        public bool IsDefault { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// DTO cho wishlist item
    /// </summary>
    public class WishlistItemDTO
    {
        public int WishlistId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSlug { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal DisplayPrice => SalePrice ?? BasePrice;
        public int? DiscountPercent => SalePrice.HasValue ? (int)((BasePrice - SalePrice.Value) / BasePrice * 100) : null;
        public bool IsInStock { get; set; }
        public DateTime AddedDate { get; set; }
    }

    /// <summary>
    /// DTO cho đánh giá sản phẩm
    /// </summary>
    public class ReviewDTO
    {
        public int ReviewId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserAvatar { get; set; }
        public ReviewRating Rating { get; set; }
        public int RatingValue => (int)Rating;
        public string? Title { get; set; }
        public string Comment { get; set; } = string.Empty;
        public bool IsVerifiedPurchase { get; set; }
        public bool IsApproved { get; set; }
        public string? AdminReply { get; set; }
        public DateTime? RepliedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<string> ImageUrls { get; set; } = new();
    }

    /// <summary>
    /// DTO hiển thị sản phẩm đủ điều kiện đánh giá
    /// </summary>
    public class EligibleReviewItemDTO
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime? DeliveredDate { get; set; }
        public int ProductId { get; set; }
        public int OrderDetailId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public string VariantInfo { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
    }

    /// <summary>
    /// DTO cho tổng hợp đánh giá sản phẩm
    /// </summary>
    public class ProductReviewSummaryDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public int TotalReviews { get; set; }
        public double AverageRating { get; set; }
        public int FiveStarCount { get; set; }
        public int FourStarCount { get; set; }
        public int ThreeStarCount { get; set; }
        public int TwoStarCount { get; set; }
        public int OneStarCount { get; set; }
    }

    /// <summary>
    /// DTO trả về kết quả thao tác
    /// </summary>
    public class ProfileOperationResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();
    }

    #endregion

    // Alias for backward compatibility
    public class UserProfileDTO : ProfileDTO { }
}
