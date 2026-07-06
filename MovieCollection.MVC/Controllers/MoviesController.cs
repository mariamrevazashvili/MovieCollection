using Microsoft.AspNetCore.Mvc;
using MovieCollection.MVC.Models;
using MovieCollection.MVC.Services.Interfaces;

namespace MovieCollection.MVC.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IApiService _apiService;
        private readonly IHttpContextAccessor _accessor;

        public MoviesController(IApiService apiService, IHttpContextAccessor accessor)
        {
            _apiService = apiService;
            _accessor = accessor;
        }

        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("JWToken");

            // თუ ტოკენი არსებობს  ვაწვდით API-ს. 
            // თუ არ არსებობს, API მაინც მოგვცემს სიას, რადგან [AllowAnonymous] ადევს
            if (!string.IsNullOrEmpty(token))
            {
                _apiService.SetToken(token);
            }

            var movies = await _apiService.GetMoviesAsync();
            return View(movies);
        }

        // CREATE - GET
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Auth");

            _apiService.SetToken(token);
            ViewBag.Directors = await _apiService.GetDirectorsAsync();
            ViewBag.Genres = await _apiService.GetGenresAsync();

            return View();
        }

        // CREATE - POST
        [HttpPost]
        public async Task<IActionResult> Create(Movie movie)
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Auth");

            _apiService.SetToken(token);
            await _apiService.CreateMovieAsync(movie);

            return RedirectToAction("Index");
        }

        // EDIT - GEt
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Auth");

            _apiService.SetToken(token);
            var movie = await _apiService.GetMovieByIdAsync(id);

            if (movie == null)
                return NotFound();

            ViewBag.Directors = await _apiService.GetDirectorsAsync();
            ViewBag.Genres = await _apiService.GetGenresAsync();

            return View(movie);
        }

        // EDIT -POST
        [HttpPost]
        public async Task<IActionResult> Edit(Movie movie)
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Auth");

            _apiService.SetToken(token);
            await _apiService.UpdateMovieAsync(movie);

            return RedirectToAction("Index");
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Auth");

            _apiService.SetToken(token);
            await _apiService.DeleteMovieAsync(id);

            return RedirectToAction("Index");
        }
    }
}