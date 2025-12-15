using ApiNotice.DTOs;

namespace ApiNotice.Services
{
    public interface INewsService
    {
        Task<IEnumerable<NewsDto>> GetAllAsync();
        Task<IEnumerable<NewsDto>> GetPublishedAsync();
        Task<IEnumerable<NewsDto>> GetByCountryAsync(int countryId);
        Task<IEnumerable<NewsDto>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<NewsDto>> GetByAuthorAsync(int authorId);
        Task<IEnumerable<NewsDto>> SearchAsync(string searchTerm);
        Task<NewsDto?> GetByIdAsync(int id);
        Task<NewsDto> CreateAsync(CreateNewsDto createNewsDto);
        Task<NewsDto?> UpdateAsync(int id, UpdateNewsDto updateNewsDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> PublishAsync(int id);
        Task<bool> UnpublishAsync(int id);
    }
}
