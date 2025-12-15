namespace AdminNoticias.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalNoticias { get; set; }
        public int NoticiasPublicadas { get; set; }
        public int NoticiasBorradores { get; set; }
        public int TotalCategorias { get; set; }
        public int TotalPaises { get; set; }
        public int TotalUsuarios { get; set; }
        public List<Models.News> UltimasNoticias { get; set; } = new();
    }
}
