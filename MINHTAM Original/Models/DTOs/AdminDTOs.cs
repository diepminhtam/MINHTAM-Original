using MINHTAM_Original.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.DTOs
{
    #region Category DTOs

    /// <summary>
    /// DTO cho tạo/cập nhật danh mục
    /// </summary>
    public class CategoryRequestDTO
    {
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
        [MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Slug { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public int? ParentCategoryId { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class CategoryDTO
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public string? Icon { get; set; }
        public int? ParentCategoryId { get; set; }
        public string? ParentCategoryName { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public int ProductCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class CategoryReorderDTO
    {
        public int CategoryId { get; set; }
        public int DisplayOrder { get; set; }
    }

    #endregion

    #region Brand DTOs

    /// <summary>
    /// DTO cho tạo/cập nhật thương hiệu
    /// </summary>
    public class BrandRequestDTO
    {
        public int? BrandId { get; set; }

        [Required(ErrorMessage = "Tên thương hiệu là bắt buộc")]
        [MaxLength(100)]
        public string BrandName { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Slug { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public string? LogoUrl { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class BrandDTO
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? LogoUrl { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int ProductCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class BrandReorderDTO
    {
        public int BrandId { get; set; }
        public int DisplayOrder { get; set; }
    }

    #endregion

    #region User Management DTOs

    /// <summary>
    /// DTO cho tạo/cập nhật user (Admin)
    /// </summary>
    public class UserManagementRequestDTO
    {
        public int? UserId { get; set; }

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Password { get; set; } // Null nếu update

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [MaxLength(20)]
        public string? Phone { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public Gender? Gender { get; set; }

        [Required(ErrorMessage = "Vai trò là bắt buộc")]
        public int RoleId { get; set; }

        public bool EmailVerified { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UserDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? GenderDisplay { get; set; }
        public string? Avatar { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool EmailVerified { get; set; }
        public bool EmailConfirmed { get; set; }
        public bool IsActive { get; set; }
        public int LoyaltyPoints { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }

    public class UserDetailDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? GenderDisplay { get; set; }
        public string? Avatar { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool EmailVerified { get; set; }
        public bool IsActive { get; set; }
        public int LoyaltyPoints { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public List<AddressDTO> Addresses { get; set; } = new();
    }

    public class UserFilterDTO
    {
        public int? RoleId { get; set; }
        public string? SearchTerm { get; set; }
        public bool? EmailVerified { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
        public string? SortBy { get; set; } = "CreatedDate";
        public bool SortDescending { get; set; } = true;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class RoleDTO
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int UserCount { get; set; }
    }

    public class UserStatisticsDTO
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }
        public int VerifiedUsers { get; set; }
        public int UnverifiedUsers { get; set; }
        public int NewUsersThisMonth { get; set; }
        public Dictionary<string, int> UsersByRole { get; set; } = new();
    }

    #endregion

    #region Coupon DTOs

    /// <summary>
    /// DTO cho tạo/cập nhật coupon
    /// </summary>
    public class CouponRequestDTO
    {
        public int? CouponId { get; set; }

        [Required(ErrorMessage = "Mã giảm giá là bắt buộc")]
        [MaxLength(50)]
        public string CouponCode { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }

        [Required]
        public DiscountType DiscountType { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Giá trị giảm giá phải lớn hơn 0")]
        public decimal DiscountValue { get; set; }

        public decimal? MaxDiscountAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal MinOrderAmount { get; set; }

        public int? UsageLimit { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class CouponManagementDTO
    {
        public int CouponId { get; set; }
        public string CouponCode { get; set; } = string.Empty;
        public string CouponName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DiscountType DiscountType { get; set; }
        public string DiscountTypeDisplay { get; set; } = string.Empty;
        public decimal DiscountValue { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public decimal MinOrderAmount { get; set; }
        public int? UsageLimit { get; set; }
        public int? MaxUsage { get; set; }
        public int UsedCount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsExpired => DateTime.Now > EndDate;
        public bool IsNotStarted => DateTime.Now < StartDate;
        public DateTime CreatedDate { get; set; }
        // For validation result (admin and API)
        public bool IsValid { get; set; } = false;
        public decimal DiscountAmount { get; set; } = 0;
        public string ErrorMessage { get; set; } = string.Empty;
    }


    public class CouponFilterDTO
    {
        public bool? IsActive { get; set; }
        public bool? IsExpired { get; set; }
        public string? SearchTerm { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class CouponUsageDTO
    {
        public int UsageId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal OrderAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime UsedDate { get; set; }
    }

    public class CouponStatisticsDTO
    {
        public int CouponId { get; set; }
        public string CouponCode { get; set; } = string.Empty;
        public int TotalUsed { get; set; }
        public decimal TotalDiscountAmount { get; set; }
        public decimal AverageDiscountAmount { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalOrderValue { get; set; }
    }

    #endregion

    #region Banner DTOs

    /// <summary>
    /// DTO cho tạo/cập nhật banner
    /// </summary>
    public class BannerRequestDTO
    {
        public int? BannerId { get; set; }

        [Required(ErrorMessage = "Tiêu đề là bắt buộc")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Hình ảnh là bắt buộc")]
        [MaxLength(255)]
        public string ImageUrl { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? LinkUrl { get; set; }

        [Required]
        public BannerPosition Position { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }

    public class BannerDTO
    {
        public int BannerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? LinkUrl { get; set; }
        public BannerPosition Position { get; set; }
        public string PositionDisplay { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class BannerReorderDTO
    {
        public int BannerId { get; set; }
        public int DisplayOrder { get; set; }
    }

    #endregion

    #region Dashboard DTOs

    /// <summary>
    /// DTO cho dashboard thống kê
    /// </summary>
    public class DashboardStatisticsDTO
    {
        // Thống kê tổng quan
        public decimal TodayRevenue { get; set; }
        public decimal MonthRevenue { get; set; }
        public decimal YearRevenue { get; set; }
        public int TodayOrders { get; set; }
        public int MonthOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int TotalProducts { get; set; }
        public int OutOfStockProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int TotalCustomers { get; set; }
        public int NewCustomersThisMonth { get; set; }
        public int TotalReviews { get; set; }
        public int PendingReviews { get; set; }

        // Biểu đồ doanh thu 7 ngày gần nhất
        public List<DailyRevenueDTO> Last7DaysRevenue { get; set; } = new();

        // Top 5 sản phẩm bán chạy
        public List<TopProductDTO> TopSellingProducts { get; set; } = new();

        // Đơn hàng gần nhất
        public List<OrderListDTO> RecentOrders { get; set; } = new();
    }

    public class DashboardOverviewDTO
    {
        public int TotalOrders { get; set; }
        public int OrdersThisMonth { get; set; }
        public double OrderGrowthPercentage { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public double RevenueGrowthPercentage { get; set; }
        public int TotalUsers { get; set; }
        public int NewUsersThisMonth { get; set; }
        public double UserGrowthPercentage { get; set; }
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int PendingOrders { get; set; }
    }

    public class OrderStatisticDTO
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
    }

    public class RevenueStatisticDTO
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
    }

    public class CategoryStatisticDTO
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalSold { get; set; }
    }

    public class BrandStatisticDTO
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalSold { get; set; }
    }

    public class RecentOrderDTO
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public string StatusDisplay { get; set; } = string.Empty;
        public PaymentMethod PaymentMethod { get; set; }
        public string PaymentMethodDisplay { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
    }

    public class LowStockProductDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public int TotalStock { get; set; }
        public decimal BasePrice { get; set; }
        public decimal? SalePrice { get; set; }
    }

    public class DailyRevenueDTO
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }

    public class TopProductDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    #endregion

    #region Report DTOs

    /// <summary>
    /// DTO cho báo cáo bán hàng
    /// </summary>
    public class SalesReportDTO
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public int PendingOrders { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalShippingFee { get; set; }
        public int TotalItemsSold { get; set; }
        public decimal AverageOrderValue { get; set; }
        public List<CategoryRevenueDTO> RevenueByCategory { get; set; } = new();
        public List<DailyRevenueDTO> DailyRevenue { get; set; } = new();
    }

    public class CategoryRevenueDTO
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int ProductsSold { get; set; }
        public int OrderCount { get; set; }
    }

    #endregion

    #region Common DTOs

    /// <summary>
    /// DTO trả về kết quả thao tác Admin
    /// </summary>
    public class AdminOperationResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();
        public object? Data { get; set; }
    }

    #endregion
}
