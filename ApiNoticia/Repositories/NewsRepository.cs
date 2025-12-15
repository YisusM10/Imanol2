using ApiNoticia.Data;
using ApiNoticia.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiNoticia.Repositories
{
    public class NewsRepository : INewsRepository
    {
        private readonly AppDbContext _context;

        public NewsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<News>> GetAllAsync()
        {
            return await _context.News
                .Include(n => n.Category)
                .Include(n => n.Country)
                .ToListAsync();
        }

        public async Task<News?> GetByIdAsync(int id)
        {
            return await _context.News
                .Include(n => n.Category)
                .Include(n => n.Country)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<IEnumerable<News>> GetByCategoryAsync(int categoryId)
        {
            return await _context.News
                .Where(n => n.CategoryId == categoryId)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .ToListAsync();
        }

        public async Task<IEnumerable<News>> GetByCountryAsync(int countryId)
        {
            return await _context.News
                .Where(n => n.CountryId == countryId)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .ToListAsync();
        }

        public async Task<IEnumerable<News>> SearchAsync(string term)
        {
            return await _context.News
                .Where(n => n.Title.Contains(term) || n.Content.Contains(term))
                .Include(n => n.Category)
                .Include(n => n.Country)
                .ToListAsync();
        }

        // Nuevo: Obtener noticias de un usuario específico
        public async Task<IEnumerable<News>> GetByUserAsync(string userId)
        {
            return await _context.News
                .Where(n => n.UserId == userId)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .ToListAsync();
        }

        public async Task AddAsync(News news)
        {
            await _context.News.AddAsync(news);
        }

        public async Task UpdateAsync(News news)
        {
            _context.News.Update(news);
        }

        public async Task DeleteAsync(News news)
        {
            _context.News.Remove(news);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
