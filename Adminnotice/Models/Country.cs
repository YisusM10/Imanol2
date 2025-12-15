using System.ComponentModel.DataAnnotations;

namespace AdminNoticias.Models
{
    public class Country
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Display(Name = "Nombre")]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "El código es requerido")]
        [StringLength(3, MinimumLength = 2, ErrorMessage = "El código debe tener entre 2 y 3 caracteres")]
        [Display(Name = "Código")]
        public string Code { get; set; } = string.Empty;
        
        [Display(Name = "Activo")]
        public bool IsActive { get; set; } = true;
        
        [Display(Name = "Fecha de Creación")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Display(Name = "Fecha de Actualización")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<News> News { get; set; } = new List<News>();
    }
}
