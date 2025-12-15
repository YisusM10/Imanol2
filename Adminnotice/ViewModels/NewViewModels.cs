using System.ComponentModel.DataAnnotations;

namespace AdminNoticias.ViewModels
{
    public class NewsCreateViewModel
    {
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

        [Display(Name = "Publicar inmediatamente")]
        public bool IsPublished { get; set; } = false;

        [Required(ErrorMessage = "La categoría es requerida")]
        [Display(Name = "Categoría")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "El país es requerido")]
        [Display(Name = "País")]
        public int CountryId { get; set; }
    }

    public class NewsEditViewModel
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

        [Display(Name = "Publicar noticia")]
        public bool IsPublished { get; set; } = false;

        [Required(ErrorMessage = "La categoría es requerida")]
        [Display(Name = "Categoría")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "El país es requerido")]
        [Display(Name = "País")]
        public int CountryId { get; set; }
    }

    public class NewsDeleteViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
    }

    public class NewsListItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
    }

    public class NewsIndexViewModel
    {
        public List<NewsListItemViewModel> News { get; set; } = new();
        public string? SearchTerm { get; set; }
    }
}