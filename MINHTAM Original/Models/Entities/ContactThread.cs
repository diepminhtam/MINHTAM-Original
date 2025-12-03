using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MINHTAM_Original.Models.Enums;

namespace MINHTAM_Original.Models.Entities
{
    [Table("ContactThreads")]
    public class ContactThread
    {
        [Key]
        public int ContactThreadId { get; set; }

        [Required]
        [MaxLength(30)]
        public string ThreadCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [Required]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        public ContactStatus Status { get; set; } = ContactStatus.New;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public DateTime? LastMessageAt { get; set; }

        public ContactSenderType LastMessageBy { get; set; } = ContactSenderType.Customer;

        public int? CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual User? Customer { get; set; }

        public virtual ICollection<ContactMessage> Messages { get; set; } = new List<ContactMessage>();
    }
}
