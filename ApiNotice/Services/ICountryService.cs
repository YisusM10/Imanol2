using ApiNotice.DTOs;

namespace ApiNotice.Services
{
    public interface ICountryService
    {
        Task<IEnumerable<CountryDto>> GetAllAsync();
        Task<IEnumerable<CountryDto>> GetActiveAsync();
        Task<CountryDto?> GetByIdAsync(int id);
        Task<CountryDto> CreateAsync(CreateCountryDto createCountryDto);
        Task<CountryDto?> UpdateAsync(int id, UpdateCountryDto updateCountryDto);
        Task<bool> DeleteAsync(int id);
    }
}
