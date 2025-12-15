using System.ComponentModel.DataAnnotations;

namespace ApiNotice.Models
{
    public class News
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string Summary { get; set; } = string.Empty;
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? ImageUrl { get; set; }
        
        public bool IsPublished { get; set; } = false;
        public DateTime? PublishedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Foreign Keys
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public int CountryId { get; set; }

        // Navigation properties
        public virtual User Author { get; set; } = null!;
        public virtual Category Category { get; set; } = null!;
        public virtual Country Country { get; set; } = null!;
    }
}
