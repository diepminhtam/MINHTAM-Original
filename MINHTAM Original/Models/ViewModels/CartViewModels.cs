using System.Collections.Generic;
using MINHTAM_Original.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.ViewModels;

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal ShippingFlatRate { get; set; }
    public decimal FreeShippingThreshold { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public string? CouponCode { get; set; }
}

public class CartItemViewModel
{
    public int CartItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSlug { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ProductImage { get; set; }
    public string? Image { get; set; }
    public int VariantId { get; set; }
    public string Size { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int StockQuantity { get; set; }
    public decimal Subtotal => Price * Quantity;
}

public class AddToCartViewModel
{
    [Required]
    public int ProductId { get; set; }
    
    [Required]
    public int VariantId { get; set; }
    
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
    public int Quantity { get; set; } = 1;
}
