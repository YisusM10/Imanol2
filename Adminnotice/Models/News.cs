using System.ComponentModel.DataAnnotations;

namespace AdminNoticias.Models
{
    public class News
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(255, ErrorMessage = "El título no puede exceder 255 caracteres")]
        [Display(Name = "Título")]
        public string Title { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "El resumen es requerido")]
        [StringLength(500, ErrorMessage = "El resumen no puede exceder 500 caracteres")]
        [Display(Name = "Resumen")]
        public string Summary { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "El contenido es requerido")]
        [Display(Name = "Contenido")]
        public string Content { get; set; } = string.Empty;
        
        [StringLength(500, ErrorMessage = "La URL de imagen no puede exceder 500 caracteres")]
        [Display(Name = "URL de Imagen")]
        [Url(ErrorMessage = "Debe ser una URL válida")]
        public string? ImageUrl { get; set; }
        
        [Display(Name = "Publicada")]
        public bool IsPublished { get; set; } = false;
        
        [Display(Name = "Fecha de Publicación")]
        public DateTime? PublishedAt { get; set; }
        
        [Display(Name = "Fecha de Creación")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Display(Name = "Fecha de Actualización")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Foreign Keys
        [Required(ErrorMessage = "El autor es requerido")]
        [Display(Name = "Autor")]
        public int AuthorId { get; set; }
        
        [Required(ErrorMessage = "La categoría es requerida")]
        [Display(Name = "Categoría")]
        public int CategoryId { get; set; }
        
        [Required(ErrorMessage = "El país es requerido")]
        [Display(Name = "País")]
        public int CountryId { get; set; }

        // Navigation properties
        public virtual User Author { get; set; } = null!;
        public virtual Category Category { get; set; } = null!;
        public virtual Country Country { get; set; } = null!;
    }
}
