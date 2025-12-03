using System.ComponentModel.DataAnnotations;
using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Models.ViewModels.Contact
{
    public class ContactConversationViewModel
    {
        public ContactThreadDetailDTO ThreadDetail { get; set; } = new();

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string ThreadCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nội dung")] 
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;
    }
}
