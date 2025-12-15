using ApiNoticia.Models;

namespace ApiNoticia.Repositories
{
    public interface INewsRepository
    {
        Task<IEnumerable<News>> GetAllAsync();
        Task<News?> GetByIdAsync(int id);
        Task<IEnumerable<News>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<News>> GetByCountryAsync(int countryId);
        Task<IEnumerable<News>> SearchAsync(string term);
        Task<IEnumerable<News>> GetByUserAsync(string userId); // Nuevo método

        Task AddAsync(News news);
        Task UpdateAsync(News news);
        Task DeleteAsync(News news);
        Task SaveAsync();
    }
}

