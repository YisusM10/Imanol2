using AdminNoticias.Models;

namespace AdminNoticias.Services
{
    public interface ICountryService
    {
        Task<IEnumerable<Country>> GetAllAsync();
        Task<IEnumerable<Country>> GetActiveAsync();
        Task<Country?> GetByIdAsync(int id);
        Task<Country> CreateAsync(Country country);
        Task<Country?> UpdateAsync(Country country);
        Task<bool> DeleteAsync(int id);
        Task<bool> HasNewsAsync(int countryId);
    }
}
