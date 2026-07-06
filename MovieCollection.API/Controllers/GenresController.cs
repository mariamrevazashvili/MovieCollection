using Microsoft.AspNetCore.Mvc;
using MovieCollection.API.Models;
using MovieCollection.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace MovieCollection.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GenresController : ControllerBase
    {
        private readonly IGenreService _genreService;

        public GenresController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Genre>>> GetAll()
        {
            return Ok(await _genreService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Genre>> GetById(int id)
        {
            var genre = await _genreService.GetByIdAsync(id);

            if (genre == null)
                return NotFound();

            return Ok(genre);
        }

        [HttpPost]
        public async Task<ActionResult> Create(Genre genre)
        {
            await _genreService.AddAsync(genre);
            return Ok(genre);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Genre genre)
        {
            if (id != genre.Id)
                return BadRequest();

            await _genreService.UpdateAsync(genre);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _genreService.DeleteAsync(id);
            return NoContent();
        }
    }
}