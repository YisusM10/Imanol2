namespace ApiNoticia.Models
{
    public class News
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        // Relaciones
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int CountryId { get; set; }
        public Country Country { get; set; } = null!;

        // Usuario creador
        public string UserId { get; set; } = null!;
    }

}
