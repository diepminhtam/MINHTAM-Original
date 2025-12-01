using MINHTAM_Original.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.ViewModels;

public class ProfileViewModel
{
    public User User { get; set; } = null!;
    public List<Address> Addresses { get; set; } = new();
    public OrderStatisticsViewModel OrderStats { get; set; } = new();
}

public class EditProfileViewModel
{
    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email là bắt buộc")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [Display(Name = "Số điện thoại")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Display(Name = "Ngày sinh")]
    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [Display(Name = "Giới tính")]
    public string? Gender { get; set; }

    [Display(Name = "Ảnh đại diện")]
    public IFormFile? AvatarFile { get; set; }
    
    public string? CurrentAvatar { get; set; }
}

public class AddressViewModel
{
    public int AddressId { get; set; }

    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    [Display(Name = "Họ và tên")]
    public string RecipientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
    [Display(Name = "Số điện thoại")]
    public string RecipientPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Địa chỉ là bắt buộc")]
    [Display(Name = "Địa chỉ")]
    public string AddressLine { get; set; } = string.Empty;

    [Required(ErrorMessage = "Thành phố/Tỉnh là bắt buộc")]
    [Display(Name = "Thành phố/Tỉnh")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Quận/Huyện là bắt buộc")]
    [Display(Name = "Quận/Huyện")]
    public string District { get; set; } = string.Empty;

    [Display(Name = "Phường/Xã")]
    public string? Ward { get; set; }

    [Display(Name = "Đặt làm địa chỉ mặc định")]
    public bool IsDefault { get; set; }
}

public class OrderStatisticsViewModel
{
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal TotalSpent { get; set; }
}
