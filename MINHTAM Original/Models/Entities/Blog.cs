using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MINHTAM_Original.Models.Entities
{
    [Table("Blogs")]
    public class Blog
    {
        [Key]
        public int BlogId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Slug { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ShortDescription { get; set; }

        [Column(TypeName = "nvarchar(MAX)")]
        public string? Content { get; set; }

        [MaxLength(255)]
        public string? FeaturedImage { get; set; }

        public int ViewCount { get; set; } = 0;

        public bool IsPublished { get; set; } = false;

        public DateTime? PublishedDate { get; set; }

        [MaxLength(200)]
        public string? MetaTitle { get; set; }

        [MaxLength(500)]
        public string? MetaDescription { get; set; }

        [MaxLength(200)]
        public string? MetaKeywords { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        // Foreign Keys
        public int AuthorId { get; set; }

        // Navigation properties
        [ForeignKey("AuthorId")]
        public virtual User Author { get; set; } = null!;
    }
}
