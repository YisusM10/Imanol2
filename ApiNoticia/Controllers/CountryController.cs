using ApiNoticia.Data;
using ApiNoticia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiNoticia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CountryController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/country
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Country>>> GetAll()
        {
            return await _context.Countries.ToListAsync();
        }

        // GET: api/country/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Country>> GetById(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null) return NotFound();
            return country;
        }

        // POST: api/country
        [HttpPost]
        public async Task<ActionResult<Country>> Create(Country country)
        {
            _context.Countries.Add(country);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = country.Id }, country);
        }

        // PUT: api/country/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Country updatedCountry)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null) return NotFound();

            country.Name = updatedCountry.Name;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/country/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null) return NotFound();

            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
