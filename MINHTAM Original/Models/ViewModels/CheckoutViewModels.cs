using System.Collections.Generic;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.ViewModels;

public class CheckoutViewModel
{
    // Thông tin giao hàng
    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    [Display(Name = "Họ và tên")]
    public string RecipientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [Display(Name = "Số điện thoại")]
    public string RecipientPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Địa chỉ là bắt buộc")]
    [Display(Name = "Địa chỉ")]
    public string ShippingAddress { get; set; } = string.Empty;


    [Required(ErrorMessage = "Thành phố/Tỉnh là bắt buộc")]
    [Display(Name = "Thành phố/Tỉnh")]
    public string City { get; set; } = string.Empty;
    // Mã code tỉnh/thành (dùng cho combobox động)
    public string? CityCode { get; set; }

    [Required(ErrorMessage = "Quận/Huyện là bắt buộc")]
    [Display(Name = "Quận/Huyện")]
    public string District { get; set; } = string.Empty;
    // Mã code quận/huyện (dùng cho combobox động)
    public string? DistrictCode { get; set; }

    [Display(Name = "Phường/Xã")]
    public string? Ward { get; set; }

    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    // Phương thức thanh toán
    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
    public PaymentMethod PaymentMethod { get; set; }

    // Mã giảm giá
    public string? CouponCode { get; set; }
    public int? CouponId { get; set; }

    // Lưu địa chỉ
    [Display(Name = "Lưu địa chỉ này")]
    public bool SaveAddress { get; set; }

    // Địa chỉ đã lưu
    public int? SavedAddressId { get; set; }
    public List<AddressDTO> SavedAddresses { get; set; } = new();

    // Thông tin giỏ hàng
    public CartViewModel Cart { get; set; } = new();
    public List<int> SelectedCartItemIds { get; set; } = new();

    // Loyalty
    public int AvailablePoints { get; set; }
    public int PointsToRedeem { get; set; }
    public int PointsEarnedPreview { get; set; }
    public int PointsPerAmount { get; set; } = 10000;
    public decimal PointRedeemValue { get; set; }
    public decimal LoyaltyDiscountAmount { get; set; }
}

public class CheckoutSuccessViewModel
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public DateTime OrderDate { get; set; }
    public int LoyaltyPointsEarned { get; set; }
    public int LoyaltyPointsUsed { get; set; }
    public decimal LoyaltyDiscountAmount { get; set; }
}
