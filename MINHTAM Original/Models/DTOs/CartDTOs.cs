using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.DTOs
{
    #region Request DTOs

    /// <summary>
    /// DTO cho thêm sản phẩm vào giỏ hàng
    /// </summary>
    public class AddToCartRequestDTO
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        public int VariantId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }
    }

    /// <summary>
    /// DTO cho cập nhật số lượng trong giỏ hàng
    /// </summary>
    public class UpdateCartItemRequestDTO
    {
        [Required]
        public int CartItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }
    }

    /// <summary>
    /// DTO cho xóa sản phẩm khỏi giỏ hàng
    /// </summary>
    public class RemoveCartItemRequestDTO
    {
        [Required]
        public int CartItemId { get; set; }
    }

    /// <summary>
    /// DTO cho áp dụng mã giảm giá
    /// </summary>
    public class ApplyCouponRequestDTO
    {
        [Required]
        [MaxLength(50)]
        public string CouponCode { get; set; } = string.Empty;

        public decimal OrderAmount { get; set; }
    }

    #endregion

    #region Response DTOs

    /// <summary>
    /// DTO trả về giỏ hàng
    /// </summary>
    public class CartResponseDTO
    {
        public int CartId { get; set; }
        public List<CartItemDTO> Items { get; set; } = new();
        public int TotalItems => Items.Sum(i => i.Quantity);
        public decimal SubTotal => Items.Sum(i => i.TotalPrice);
        public decimal ShippingFee { get; set; }
        public decimal ShippingFlatRate { get; set; }
        public decimal FreeShippingThreshold { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount => SubTotal + ShippingFee - DiscountAmount;
        public int? AppliedCouponId { get; set; }
        public string? AppliedCouponCode { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    /// <summary>
    /// DTO cho item trong giỏ hàng
    /// </summary>
    public class CartItemDTO
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSlug { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public int VariantId { get; set; }
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string? ColorCode { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice => Quantity * Price;
        public int MaxStock { get; set; }
        public bool IsInStock => MaxStock > 0;
        public DateTime AddedDate { get; set; }
    }

    /// <summary>
    /// DTO trả về kết quả thao tác giỏ hàng
    /// </summary>
    public class CartOperationResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public CartResponseDTO? Cart { get; set; }
    }

    /// <summary>
    /// DTO trả về kết quả xác thực coupon
    /// </summary>
    public class CouponValidationResultDTO
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? CouponId { get; set; }
        public decimal DiscountAmount { get; set; }
    }

    #endregion
}
