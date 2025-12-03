using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.ViewModels.Settings
{
    public class GeneralSettingsViewModel
    {
        [Required(ErrorMessage = "Tên cửa hàng là bắt buộc")]
        [MaxLength(100, ErrorMessage = "Tên cửa hàng tối đa 100 ký tự")]
        [Display(Name = "Tên cửa hàng")]
        public string ShopName { get; set; } = string.Empty;

        [MaxLength(200)]
        [Display(Name = "Thông điệp ngắn")]
        public string? ShopTagline { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email hỗ trợ")]
        public string? SupportEmail { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Hotline hỗ trợ")]
        public string? SupportHotline { get; set; }

        [Display(Name = "Địa chỉ cửa hàng")]
        [MaxLength(300)]
        public string? SupportAddress { get; set; }
    }
}
