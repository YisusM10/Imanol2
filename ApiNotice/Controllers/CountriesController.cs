using Microsoft.AspNetCore.Mvc;
using ApiNotice.Services;
using ApiNotice.DTOs;

namespace ApiNotice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;

        public CountriesController(ICountryService countryService)
        {
            _countryService = countryService;
        }

    
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryDto>>> GetAll()
        {
            var countries = await _countryService.GetAllAsync();
            return Ok(countries);
        }

     
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<CountryDto>>> GetActive()
        {
            var countries = await _countryService.GetActiveAsync();
            return Ok(countries);
        }

      
        [HttpGet("{id}")]
        public async Task<ActionResult<CountryDto>> GetById(int id)
        {
            var country = await _countryService.GetByIdAsync(id);
            if (country == null)
                return NotFound();

            return Ok(country);
        }

        [HttpPost]
        public async Task<ActionResult<CountryDto>> Create(CreateCountryDto createCountryDto)
        {
            var country = await _countryService.CreateAsync(createCountryDto);
            return CreatedAtAction(nameof(GetById), new { id = country.Id }, country);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CountryDto>> Update(int id, UpdateCountryDto updateCountryDto)
        {
            var country = await _countryService.UpdateAsync(id, updateCountryDto);
            if (country == null)
                return NotFound();

            return Ok(country);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _countryService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
