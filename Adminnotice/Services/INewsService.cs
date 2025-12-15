using AdminNoticias.Models;

namespace AdminNoticias.Services
{
    public interface INewsService
    {
        Task<IEnumerable<News>> GetAllAsync();
        Task<IEnumerable<News>> GetByAuthorAsync(int authorId);
        Task<IEnumerable<News>> GetPublishedAsync();
        Task<News?> GetByIdAsync(int id);
        Task<News> CreateAsync(News news);
        Task<News?> UpdateAsync(News news);
        Task<bool> DeleteAsync(int id);
        Task<bool> TogglePublishAsync(int id);
        Task<IEnumerable<News>> SearchAsync(string searchTerm);
        Task<bool> CanUserEditNewsAsync(int newsId, int userId, string userRole);
    }
}
