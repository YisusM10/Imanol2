using Microsoft.EntityFrameworkCore;
using ApiNotice.Data;
using ApiNotice.DTOs;
using ApiNotice.Models;

namespace ApiNotice.Services
{
    public class NewsService : INewsService
    {
        private readonly NewsDbContext _context;

        public NewsService(NewsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NewsDto>> GetAllAsync()
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => MapToDto(n))
                .ToListAsync();
        }

        public async Task<IEnumerable<NewsDto>> GetPublishedAsync()
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Where(n => n.IsPublished)
                .OrderByDescending(n => n.PublishedAt)
                .Select(n => MapToDto(n))
                .ToListAsync();
        }

        public async Task<IEnumerable<NewsDto>> GetByCountryAsync(int countryId)
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Where(n => n.CountryId == countryId && n.IsPublished)
                .OrderByDescending(n => n.PublishedAt)
                .Select(n => MapToDto(n))
                .ToListAsync();
        }

        public async Task<IEnumerable<NewsDto>> GetByCategoryAsync(int categoryId)
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Where(n => n.CategoryId == categoryId && n.IsPublished)
                .OrderByDescending(n => n.PublishedAt)
                .Select(n => MapToDto(n))
                .ToListAsync();
        }

        public async Task<IEnumerable<NewsDto>> GetByAuthorAsync(int authorId)
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Where(n => n.AuthorId == authorId)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => MapToDto(n))
                .ToListAsync();
        }

        public async Task<IEnumerable<NewsDto>> SearchAsync(string searchTerm)
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .Where(n => n.IsPublished && 
                           (n.Title.Contains(searchTerm) || 
                            n.Summary.Contains(searchTerm) || 
                            n.Content.Contains(searchTerm)))
                .OrderByDescending(n => n.PublishedAt)
                .Select(n => MapToDto(n))
                .ToListAsync();
        }

        public async Task<NewsDto?> GetByIdAsync(int id)
        {
            var news = await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .FirstOrDefaultAsync(n => n.Id == id);

            return news != null ? MapToDto(news) : null;
        }

        public async Task<NewsDto> CreateAsync(CreateNewsDto createNewsDto)
        {
            var news = new News
            {
                Title = createNewsDto.Title,
                Summary = createNewsDto.Summary,
                Content = createNewsDto.Content,
                ImageUrl = createNewsDto.ImageUrl,
                IsPublished = createNewsDto.IsPublished,
                AuthorId = createNewsDto.AuthorId,
                CategoryId = createNewsDto.CategoryId,
                CountryId = createNewsDto.CountryId,
                PublishedAt = createNewsDto.IsPublished ? DateTime.Now : null
            };

            _context.News.Add(news);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(news.Id) ?? throw new InvalidOperationException("Failed to create news");
        }

        public async Task<NewsDto?> UpdateAsync(int id, UpdateNewsDto updateNewsDto)
        {
            var news = await _context.News.FindAsync(id);
            if (news == null) return null;

            news.Title = updateNewsDto.Title;
            news.Summary = updateNewsDto.Summary;
            news.Content = updateNewsDto.Content;
            news.ImageUrl = updateNewsDto.ImageUrl;
            news.CategoryId = updateNewsDto.CategoryId;
            news.CountryId = updateNewsDto.CountryId;
            news.UpdatedAt = DateTime.Now;

            if (updateNewsDto.IsPublished && !news.IsPublished)
            {
                news.IsPublished = true;
                news.PublishedAt = DateTime.Now;
            }
            else if (!updateNewsDto.IsPublished && news.IsPublished)
            {
                news.IsPublished = false;
                news.PublishedAt = null;
            }

            await _context.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var news = await _context.News.FindAsync(id);
            if (news == null) return false;

            _context.News.Remove(news);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PublishAsync(int id)
        {
            var news = await _context.News.FindAsync(id);
            if (news == null) return false;

            news.IsPublished = true;
            news.PublishedAt = DateTime.Now;
            news.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UnpublishAsync(int id)
        {
            var news = await _context.News.FindAsync(id);
            if (news == null) return false;

            news.IsPublished = false;
            news.PublishedAt = null;
            news.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        private static NewsDto MapToDto(News news)
        {
            return new NewsDto
            {
                Id = news.Id,
                Title = news.Title,
                Summary = news.Summary,
                Content = news.Content,
                ImageUrl = news.ImageUrl,
                IsPublished = news.IsPublished,
                PublishedAt = news.PublishedAt,
                CreatedAt = news.CreatedAt,
                UpdatedAt = news.UpdatedAt,
                AuthorId = news.AuthorId,
                AuthorName = $"{news.Author.FirstName} {news.Author.LastName}",
                CategoryId = news.CategoryId,
                CategoryName = news.Category.Name,
                CountryId = news.CountryId,
                CountryName = news.Country.Name
            };
        }
    }
}
