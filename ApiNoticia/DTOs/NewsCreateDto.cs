namespace ApiNoticia.DTOs
{
    namespace ApiNoticia.DTOs
    {
        public class NewsCreateDto
        {
            public string Title { get; set; } = null!;
            public string Content { get; set; } = null!;
            public int CategoryId { get; set; }
            public int CountryId { get; set; }
        }
    }


}
