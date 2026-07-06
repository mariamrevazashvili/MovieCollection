using Microsoft.AspNetCore.Mvc;
using MovieCollection.API.Models;
using MovieCollection.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace MovieCollection.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DirectorsController : ControllerBase
    {
        private readonly IDirectorService _directorService;

        public DirectorsController(IDirectorService directorService)
        {
            _directorService = directorService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Director>>> GetAll()
        {
            return Ok(await _directorService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Director>> GetById(int id)
        {
            var director = await _directorService.GetByIdAsync(id);

            if (director == null)
                return NotFound();

            return Ok(director);
        }

        [HttpPost]
        public async Task<ActionResult> Create(Director director)
        {
            await _directorService.AddAsync(director);
            return Ok(director);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Director director)
        {
            if (id != director.Id)
                return BadRequest();

            await _directorService.UpdateAsync(director);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _directorService.DeleteAsync(id);
            return NoContent();
        }
    }
}