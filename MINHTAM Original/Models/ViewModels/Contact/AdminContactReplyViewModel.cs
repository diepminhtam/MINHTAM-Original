using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.ViewModels.Contact
{
    public class AdminContactReplyViewModel
    {
        [Required]
        public int ContactThreadId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung phản hồi")]
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;
    }
}
