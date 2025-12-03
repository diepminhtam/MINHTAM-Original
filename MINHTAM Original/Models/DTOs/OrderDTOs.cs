using System.Collections.Generic;
using MINHTAM_Original.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MINHTAM_Original.Models.DTOs
{
    #region Request DTOs

    /// <summary>
    /// DTO cho tạo đơn hàng mới (checkout)
    /// </summary>
    public class CreateOrderRequestDTO
    {
        [Required(ErrorMessage = "Tên người nhận là bắt buộc")]
        [MaxLength(100)]
        public string RecipientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [MaxLength(20)]
        public string RecipientPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Địa chỉ là bắt buộc")]
        [MaxLength(255)]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phường/Xã là bắt buộc")]
        [MaxLength(100)]
        public string Ward { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quận/Huyện là bắt buộc")]
        [MaxLength(100)]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tỉnh/Thành phố là bắt buộc")]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phương thức thanh toán là bắt buộc")]
        public PaymentMethod PaymentMethod { get; set; }

        [MaxLength(500)]
        public string? CustomerNote { get; set; }

        public string? CouponCode { get; set; }

        // Nếu lưu địa chỉ làm mặc định
        public bool SaveAsDefaultAddress { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số điểm không hợp lệ")]
        public int PointsToRedeem { get; set; }

        // Mã code tỉnh/thành (dùng cho combobox động)
        public string? CityCode { get; set; }
        // Mã code quận/huyện (dùng cho combobox động)
        public string? DistrictCode { get; set; }

        // Id địa chỉ đã lưu (nếu chọn)
        public int? SavedAddressId { get; set; }

        /// <summary>
        /// Danh sách CartItemId mà khách chọn để thanh toán
        /// </summary>
        public List<int>? SelectedCartItemIds { get; set; }
    }

    /// <summary>
    /// DTO cho cập nhật trạng thái đơn hàng (Admin/Staff)
    /// </summary>
    public class UpdateOrderStatusRequestDTO
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public OrderStatus NewStatus { get; set; }

        [MaxLength(500)]
        public string? AdminNote { get; set; }

        [MaxLength(500)]
        public string? CancelReason { get; set; }

        [JsonIgnore]
        public int? ChangedByUserId { get; set; }
    }

    /// <summary>
    /// DTO cho hủy đơn hàng (Customer)
    /// </summary>
    public class CancelOrderRequestDTO
    {
        [Required]
        public int OrderId { get; set; }

        [MaxLength(500)]
        public string CancelReason { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO cho yêu cầu trả hàng của khách
    /// </summary>
    public class ReturnOrderRequestDTO
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Note { get; set; }
    }

    /// <summary>
    /// DTO cho bộ lọc đơn hàng
    /// </summary>
    public class OrderFilterDTO
    {
        public string? OrderCode { get; set; }
        public OrderStatus? Status { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public string? CustomerEmail { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    #endregion

    #region Response DTOs

    /// <summary>
    /// DTO trả về thông tin đơn hàng chi tiết
    /// </summary>
    public class OrderDetailDTO
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; } = string.Empty;
        public string StatusDisplay { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentMethodDisplay { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public string PaymentStatusDisplay { get; set; } = string.Empty;
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }

        // Pricing
        public decimal SubTotal { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal LoyaltyDiscountAmount { get; set; }
        public int LoyaltyPointsUsed { get; set; }
        public int LoyaltyPointsEarned { get; set; }

        // Shipping info
        public string RecipientName { get; set; } = string.Empty;
        public string RecipientPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string Ward { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string FullAddress => $"{ShippingAddress}, {Ward}, {District}, {City}";

        // Notes
        public string? Note { get; set; }
        public string? CustomerNote { get; set; }
        public string? AdminNote { get; set; }
        public string? CancelReason { get; set; }

        // Timeline
        public DateTime? ConfirmedDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public DateTime? CancelledDate { get; set; }

        // Customer info
        public int UserId { get; set; }
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;

        // Coupon
        public int? CouponId { get; set; }
        public string? CouponCode { get; set; }

        // Order items
        public List<OrderItemDTO> OrderItems { get; set; } = new();
        public List<OrderItemDTO> Items { get; set; } = new();

        // Status history
        public List<OrderStatusHistoryDTO> StatusHistory { get; set; } = new();

        // Thông tin khách hàng bổ sung cho quản trị
        public string? CustomerGender { get; set; }
        public string? CustomerAvatar { get; set; }
        public DateTime? CustomerDateOfBirth { get; set; }
    }

    /// <summary>
    /// DTO cho lịch sử thay đổi trạng thái đơn hàng
    /// </summary>
    public class OrderStatusHistoryDTO
    {
        public int HistoryId { get; set; }
        public string OldStatus { get; set; } = string.Empty;
        public string NewStatus { get; set; } = string.Empty;
        public string? Note { get; set; }
        public DateTime ChangedDate { get; set; }
        public int? ChangedByUserId { get; set; }
        public string? ChangedByName { get; set; }
    }

    /// <summary>
    /// DTO cho danh sách đơn hàng (dạng list/table)
    /// </summary>
    public class OrderListDTO
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public string StatusDisplay { get; set; } = string.Empty;
        public PaymentMethod PaymentMethod { get; set; }
        public string PaymentMethodDisplay { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public int TotalItems { get; set; }
        public string RecipientName { get; set; } = string.Empty;
        public string RecipientPhone { get; set; } = string.Empty;
        public bool IsPaid { get; set; }
        public int LoyaltyPointsUsed { get; set; }
    }

    /// <summary>
    /// DTO cho Admin Order Management (bảng đơn hàng)
    /// </summary>
    public class OrderDTO
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public int TotalItems { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public bool IsPaid { get; set; }
        public int LoyaltyPointsUsed { get; set; }
        public int LoyaltyPointsEarned { get; set; }
        public decimal LoyaltyDiscountAmount { get; set; }
    }

    /// <summary>
    /// DTO cho item trong đơn hàng
    /// </summary>
    public class OrderItemDTO
    {
        public int OrderDetailId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public string ProductSlug { get; set; } = string.Empty;
        public string ProductSKU { get; set; } = string.Empty;
        public int VariantId { get; set; }
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string VariantInfo { get; set; } = string.Empty; // "Size: M, Color: Đen"
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public bool CanReview { get; set; } // Đã giao hàng và chưa đánh giá
    }

    /// <summary>
    /// DTO trả về kết quả tạo đơn hàng
    /// </summary>
    public class CreateOrderResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? OrderId { get; set; }
        public string? OrderCode { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    #endregion
}
