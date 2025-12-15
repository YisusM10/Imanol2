using ApiNoticia.Data;
using ApiNoticia.DTOs;
using ApiNoticia.Models;
using ApiNoticia.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiNoticia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NewsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/news
        [HttpGet]
        public async Task<ActionResult<IEnumerable<News>>> GetAll()
        {
            return await _context.News
                .Include(n => n.Category)
                .Include(n => n.Country)
                .ToListAsync();
        }

        // GET: api/news/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<News>> GetById(int id)
        {
            var news = await _context.News
                .Include(n => n.Category)
                .Include(n => n.Country)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (news == null) return NotFound();
            return news;
        }

        // GET: api/news/category/{id}
        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<News>>> GetByCategory(int categoryId)
        {
            var news = await _context.News
                .Where(n => n.CategoryId == categoryId)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .ToListAsync();

            return news;
        }

        // GET: api/news/country/{id}
        [HttpGet("country/{countryId}")]
        public async Task<ActionResult<IEnumerable<News>>> GetByCountry(int countryId)
        {
            var news = await _context.News
                .Where(n => n.CountryId == countryId)
                .Include(n => n.Category)
                .Include(n => n.Country)
                .ToListAsync();

            return news;
        }

        // GET: api/news/search?term=xxx
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<News>>> Search([FromQuery] string term)
        {
            var news = await _context.News
                .Where(n => n.Title.Contains(term) || n.Content.Contains(term))
                .Include(n => n.Category)
                .Include(n => n.Country)
                .ToListAsync();

            return news;
        }

        // POST: api/news
        [HttpPost]
        public async Task<ActionResult<News>> Create(News news)
        {
            news.CreatedAt = DateTime.UtcNow;
            _context.News.Add(news);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = news.Id }, news);
        }

        // PUT: api/news/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, News updatedNews)
        {
            var news = await _context.News.FindAsync(id);
            if (news == null) return NotFound();

            news.Title = updatedNews.Title;
            news.Content = updatedNews.Content;
            news.CategoryId = updatedNews.CategoryId;
            news.CountryId = updatedNews.CountryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/news/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var news = await _context.News.FindAsync(id);
            if (news == null) return NotFound();

            _context.News.Remove(news);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
