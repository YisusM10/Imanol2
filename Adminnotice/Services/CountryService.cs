using Microsoft.EntityFrameworkCore;
using AdminNoticias.Data;
using AdminNoticias.Models;

namespace AdminNoticias.Services
{
    public class CountryService : ICountryService
    {
        private readonly NewsDbContext _context;

        public CountryService(NewsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Country>> GetAllAsync()
        {
            return await _context.Countries
                .Include(c => c.News)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Country>> GetActiveAsync()
        {
            return await _context.Countries
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Country?> GetByIdAsync(int id)
        {
            return await _context.Countries
                .Include(c => c.News)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Country> CreateAsync(Country country)
        {
            country.CreatedAt = DateTime.Now;
            country.UpdatedAt = DateTime.Now;

            _context.Countries.Add(country);
            await _context.SaveChangesAsync();
            return country;
        }

        public async Task<Country?> UpdateAsync(Country country)
        {
            var existingCountry = await _context.Countries.FindAsync(country.Id);
            if (existingCountry == null) return null;

            existingCountry.Name = country.Name;
            existingCountry.Code = country.Code;
            existingCountry.IsActive = country.IsActive;
            existingCountry.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return existingCountry;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null) return false;

            // Verificar si tiene noticias asociadas
            if (await HasNewsAsync(id)) return false;

            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> HasNewsAsync(int countryId)
        {
            return await _context.News.AnyAsync(n => n.CountryId == countryId);
        }
    }
}
