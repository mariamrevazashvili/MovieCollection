using Microsoft.AspNetCore.Mvc;
using MovieCollection.MVC.Models;
using MovieCollection.MVC.Services.Interfaces;

namespace MovieCollection.MVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IApiService _apiService;

        public AuthController(IApiService apiService)
        {
            _apiService = apiService;
        }

        // Login გვერდი
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Login
        [HttpPost]
        public async Task<IActionResult> Login(User user)
        {
            var token = await _apiService.LoginAsync(user);

            if (token == null)
            {
                ViewBag.Error = "არასწორი მომხმარებელი ან პაროლი!";
                return View();
            }

            HttpContext.Session.SetString("JWToken", token);

            return RedirectToAction("Index", "Movies");
        }

        // Register გვერდი
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Register
        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            var success = await _apiService.RegisterAsync(user);

            if (!success)
            {
                ViewBag.Error = "რეგისტრაცია ვერ შესრულდა!";
                return View();
            }

            return RedirectToAction(nameof(Login));
        }

        // Logout
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("JWToken");

            return RedirectToAction("Login", "Auth");
        }
    }
}