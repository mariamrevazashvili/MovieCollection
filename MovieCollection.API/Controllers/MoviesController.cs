using Microsoft.AspNetCore.Mvc;
using MovieCollection.API.Models;
using MovieCollection.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace MovieCollection.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet]
        [AllowAnonymous] // Login-ის გარეშეც შეუძლია მომხმარებელს ნახოს ფილმები
        public async Task<ActionResult<IEnumerable<Movie>>> GetAll()
        {
            return Ok(await _movieService.GetAllAsync());
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Movie>> GetById(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);

            if (movie == null)
                return NotFound();

            return Ok(movie);
        }

        [HttpPost]
        public async Task<ActionResult<Movie>> Create(Movie movie)
        {
            await _movieService.AddAsync(movie);
            return Ok(movie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Movie movie)
        {
            if (id != movie.Id)
                return BadRequest();

            await _movieService.UpdateAsync(movie);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _movieService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("by-genre/{genreId}")]
        public async Task<ActionResult> GetByGenre(int genreId)
        {
            return Ok(await _movieService.GetByGenreAsync(genreId));
        }

        [HttpGet("by-director/{directorId}")]
        public async Task<ActionResult> GetByDirector(int directorId)
        {
            return Ok(await _movieService.GetByDirectorAsync(directorId));
        }

        [HttpGet("by-year/{year}")]
        public async Task<ActionResult> GetByYear(int year)
        {
            return Ok(await _movieService.GetByYearAsync(year));
        }

        [HttpGet("by-rating/{rating}")]
        public async Task<ActionResult> GetByRating(double rating)
        {
            return Ok(await _movieService.GetByRatingAsync(rating));
        }
    }
}