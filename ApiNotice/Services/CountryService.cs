using Microsoft.EntityFrameworkCore;
using ApiNotice.Data;
using ApiNotice.DTOs;
using ApiNotice.Models;

namespace ApiNotice.Services
{
    public class CountryService : ICountryService
    {
        private readonly NewsDbContext _context;

        public CountryService(NewsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CountryDto>> GetAllAsync()
        {
            return await _context.Countries
                .OrderBy(c => c.Name)
                .Select(c => MapToDto(c))
                .ToListAsync();
        }

        public async Task<IEnumerable<CountryDto>> GetActiveAsync()
        {
            return await _context.Countries
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .Select(c => MapToDto(c))
                .ToListAsync();
        }

        public async Task<CountryDto?> GetByIdAsync(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            return country != null ? MapToDto(country) : null;
        }

        public async Task<CountryDto> CreateAsync(CreateCountryDto createCountryDto)
        {
            var country = new Country
            {
                Name = createCountryDto.Name,
                Code = createCountryDto.Code,
                IsActive = createCountryDto.IsActive
            };

            _context.Countries.Add(country);
            await _context.SaveChangesAsync();

            return MapToDto(country);
        }

        public async Task<CountryDto?> UpdateAsync(int id, UpdateCountryDto updateCountryDto)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null) return null;

            country.Name = updateCountryDto.Name;
            country.Code = updateCountryDto.Code;
            country.IsActive = updateCountryDto.IsActive;
            country.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return MapToDto(country);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null) return false;

            // Check if country has news
            var hasNews = await _context.News.AnyAsync(n => n.CountryId == id);
            if (hasNews) return false;

            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();
            return true;
        }

        private static CountryDto MapToDto(Country country)
        {
            return new CountryDto
            {
                Id = country.Id,
                Name = country.Name,
                Code = country.Code,
                IsActive = country.IsActive,
                CreatedAt = country.CreatedAt,
                UpdatedAt = country.UpdatedAt
            };
        }
    }
}
