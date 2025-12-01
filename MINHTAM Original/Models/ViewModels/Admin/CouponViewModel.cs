using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.ViewModels.Admin;

public class CouponListViewModel
{
    public List<Coupon> Coupons { get; set; } = new();
    public CouponFilterViewModel Filter { get; set; } = new();
    public PaginationViewModel Pagination { get; set; } = new();
}

public class CouponFilterViewModel
{
    public DiscountType? DiscountType { get; set; }
    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}

public class CreateCouponViewModel
{
    [Required(ErrorMessage = "Mã giảm giá là bắt buộc")]
    [Display(Name = "Mã giảm giá")]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mô tả là bắt buộc")]
    [Display(Name = "Mô tả")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Loại giảm giá là bắt buộc")]
    [Display(Name = "Loại giảm giá")]
    public DiscountType DiscountType { get; set; }

    [Required(ErrorMessage = "Giá trị giảm là bắt buộc")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá trị phải lớn hơn 0")]
    [Display(Name = "Giá trị giảm")]
    public decimal DiscountValue { get; set; }

    [Display(Name = "Đơn hàng tối thiểu")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá trị không hợp lệ")]
    public decimal? MinOrderAmount { get; set; }

    [Display(Name = "Giảm tối đa")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá trị không hợp lệ")]
    public decimal? MaxDiscountAmount { get; set; }

    [Display(Name = "Giới hạn sử dụng")]
    public int? UsageLimit { get; set; }

    [Display(Name = "Ngày bắt đầu")]
    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [Display(Name = "Ngày kết thúc")]
    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Kích hoạt")]
    public bool IsActive { get; set; } = true;
}

public class EditCouponViewModel
{
    public int CouponId { get; set; }

    [Required(ErrorMessage = "Mã giảm giá là bắt buộc")]
    [Display(Name = "Mã giảm giá")]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mô tả là bắt buộc")]
    [Display(Name = "Mô tả")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Loại giảm giá là bắt buộc")]
    [Display(Name = "Loại giảm giá")]
    public DiscountType DiscountType { get; set; }

    [Required(ErrorMessage = "Giá trị giảm là bắt buộc")]
    [Display(Name = "Giá trị giảm")]
    public decimal DiscountValue { get; set; }

    [Display(Name = "Đơn hàng tối thiểu")]
    public decimal? MinOrderAmount { get; set; }

    [Display(Name = "Giảm tối đa")]
    public decimal? MaxDiscountAmount { get; set; }

    [Display(Name = "Giới hạn sử dụng")]
    public int? UsageLimit { get; set; }

    [Display(Name = "Ngày bắt đầu")]
    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [Display(Name = "Ngày kết thúc")]
    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Kích hoạt")]
    public bool IsActive { get; set; }

    public int UsedCount { get; set; }
}
