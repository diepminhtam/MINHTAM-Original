using System.ComponentModel.DataAnnotations;
using MINHTAM_Original.Models.Enums;

namespace MINHTAM_Original.Models.DTOs
{
    public class CreateContactRequestDTO
    {
        public int? UserId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập chủ đề")]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;
    }

    public class ContactMessageRequestDTO
    {
        [Required]
        public int ContactThreadId { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        public ContactSenderType SenderType { get; set; } = ContactSenderType.Admin;

        public int? UserId { get; set; }
    }

    public class ContactThreadFilterDTO
    {
        public string? Keyword { get; set; }
        public ContactStatus? Status { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class ContactThreadDTO
    {
        public int ContactThreadId { get; set; }
        public string ThreadCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Subject { get; set; } = string.Empty;
        public ContactStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public ContactSenderType LastMessageBy { get; set; }
        public int? CustomerId { get; set; }
        public string? LatestMessageSnippet { get; set; }
        public int UnreadAdminMessages { get; set; }
        public int UnreadCustomerMessages { get; set; }
    }

    public class ContactMessageDTO
    {
        public int ContactMessageId { get; set; }
        public int ContactThreadId { get; set; }
        public string Message { get; set; } = string.Empty;
        public ContactSenderType SenderType { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
        public int? UserId { get; set; }
        public string? SenderName { get; set; }
    }

    public class ContactThreadDetailDTO
    {
        public ContactThreadDTO Thread { get; set; } = new();
        public List<ContactMessageDTO> Messages { get; set; } = new();
    }
}
