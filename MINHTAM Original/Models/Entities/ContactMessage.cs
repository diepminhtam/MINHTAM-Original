using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MINHTAM_Original.Models.Enums;

namespace MINHTAM_Original.Models.Entities
{
    [Table("ContactMessages")]
    public class ContactMessage
    {
        [Key]
        public int ContactMessageId { get; set; }

        [Required]
        public int ContactThreadId { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        public ContactSenderType SenderType { get; set; } = ContactSenderType.Customer;

        public int? UserId { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? ReadAt { get; set; }

        [ForeignKey(nameof(ContactThreadId))]
        public virtual ContactThread ContactThread { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }
    }
}
