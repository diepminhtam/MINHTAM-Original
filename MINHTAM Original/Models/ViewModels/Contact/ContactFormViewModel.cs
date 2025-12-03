using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.ViewModels.Contact
{
    public class ContactFormViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        [Display(Name = "Số điện thoại")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập chủ đề")]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        [MaxLength(2000)]
        [Display(Name = "Nội dung tin nhắn")]
        public string Message { get; set; } = string.Empty;

        public bool SubmittedSuccessfully { get; set; }
        public string? ThreadCode { get; set; }
    }
}
