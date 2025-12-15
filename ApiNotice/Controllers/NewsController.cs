using Microsoft.AspNetCore.Mvc;
using ApiNotice.Services;
using ApiNotice.DTOs;

namespace ApiNotice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsController : ControllerBase
    {
        private readonly INewsService _newsService;

        public NewsController(INewsService newsService)
        {
            _newsService = newsService;
        }

      
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetAll()
        {
            var news = await _newsService.GetAllAsync();
            return Ok(news);
        }

       
        [HttpGet("published")]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetPublished()
        {
            var news = await _newsService.GetPublishedAsync();
            return Ok(news);
        }

       
        [HttpGet("country/{countryId}")]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetByCountry(int countryId)
        {
            var news = await _newsService.GetByCountryAsync(countryId);
            return Ok(news);
        }

        
        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetByCategory(int categoryId)
        {
            var news = await _newsService.GetByCategoryAsync(categoryId);
            return Ok(news);
        }

      
        [HttpGet("author/{authorId}")]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetByAuthor(int authorId)
        {
            var news = await _newsService.GetByAuthorAsync(authorId);
            return Ok(news);
        }

       
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<NewsDto>>> Search([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return BadRequest("Search term is required");

            var news = await _newsService.SearchAsync(term);
            return Ok(news);
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<NewsDto>> GetById(int id)
        {
            var news = await _newsService.GetByIdAsync(id);
            if (news == null)
                return NotFound();

            return Ok(news);
        }

       
        [HttpPost]
        public async Task<ActionResult<NewsDto>> Create(CreateNewsDto createNewsDto)
        {
            var news = await _newsService.CreateAsync(createNewsDto);
            return CreatedAtAction(nameof(GetById), new { id = news.Id }, news);
        }

        
        [HttpPut("{id}")]
        public async Task<ActionResult<NewsDto>> Update(int id, UpdateNewsDto updateNewsDto)
        {
            var news = await _newsService.UpdateAsync(id, updateNewsDto);
            if (news == null)
                return NotFound();

            return Ok(news);
        }

       
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _newsService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{id}/publish")]
        public async Task<ActionResult> Publish(int id)
        {
            var result = await _newsService.PublishAsync(id);
            if (!result)
                return NotFound();

            return Ok();
        }

       
        [HttpPost("{id}/unpublish")]
        public async Task<ActionResult> Unpublish(int id)
        {

            var result = await _newsService.UnpublishAsync(id);
            if (!result)
                return NotFound();

            return Ok();
        }
    }
}
