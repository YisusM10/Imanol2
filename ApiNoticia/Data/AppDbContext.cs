using ApiNoticia.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiNoticia.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<News> News { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<User> Users { get; set; } 
    }
}
