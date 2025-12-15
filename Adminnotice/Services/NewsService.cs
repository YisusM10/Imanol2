using Microsoft.EntityFrameworkCore;
using AdminNoticias.Data;
using AdminNoticias.Models;

namespace AdminNoticias.Services
{
    public class NewsService : INewsService
    {
        private readonly NewsDbContext _context;

        public NewsService(NewsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<News>> GetAllAsync()
        {
            return await _context.News

                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<News>> GetByAuthorAsync(int authorId)
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Where(n => n.AuthorId == authorId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<News>> GetPublishedAsync()
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Where(n => n.IsPublished)
                .OrderByDescending(n => n.PublishedAt)
                .ToListAsync();
        }

        public async Task<News?> GetByIdAsync(int id)
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<News> CreateAsync(News news)
        {
            news.CreatedAt = DateTime.Now;
            news.UpdatedAt = DateTime.Now;

            if (news.IsPublished)
            {
                news.PublishedAt = DateTime.Now;
            }

            _context.News.Add(news);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(news.Id) ?? news;
        }

        public async Task<News?> UpdateAsync(News news)
        {
            var existingNews = await _context.News.FindAsync(news.Id);
            if (existingNews == null) return null;

            existingNews.Title = news.Title;
            existingNews.Summary = news.Summary;
            existingNews.Content = news.Content;
            existingNews.ImageUrl = news.ImageUrl;
            existingNews.CategoryId = news.CategoryId;
            existingNews.CountryId = news.CountryId;
            existingNews.UpdatedAt = DateTime.Now;

            // Manejar publicación
            if (news.IsPublished && !existingNews.IsPublished)
            {
                existingNews.IsPublished = true;
                existingNews.PublishedAt = DateTime.Now;
            }
            else if (!news.IsPublished && existingNews.IsPublished)
            {
                existingNews.IsPublished = false;
                existingNews.PublishedAt = null;
            }

            await _context.SaveChangesAsync();
            return await GetByIdAsync(news.Id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var news = await _context.News.FindAsync(id);
            if (news == null) return false;

            _context.News.Remove(news);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TogglePublishAsync(int id)
        {
            var news = await _context.News.FindAsync(id);
            if (news == null) return false;

            news.IsPublished = !news.IsPublished;
            news.PublishedAt = news.IsPublished ? DateTime.Now : null;
            news.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<News>> SearchAsync(string searchTerm)
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Where(n => n.Title.Contains(searchTerm) || 
                           n.Summary.Contains(searchTerm) || 
                           n.Content.Contains(searchTerm))
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> CanUserEditNewsAsync(int newsId, int userId, string userRole)
        {
            if (userRole == "Administrator") return true;

            var news = await _context.News.FindAsync(newsId);
            return news != null && news.AuthorId == userId;
        }
    }
}
