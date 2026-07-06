using System.Net.Http.Json;
using System.Net.Http.Headers;
using MovieCollection.MVC.Models;
using MovieCollection.MVC.Services.Interfaces;

namespace MovieCollection.MVC.Services.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ApiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;

            _httpClient.BaseAddress = new Uri(_configuration["ApiSettings:BaseUrl"]);
        }

        // Movies

        public async Task<List<Movie>> GetMoviesAsync()
        {
            var movies = await _httpClient.GetFromJsonAsync<List<Movie>>("api/Movies");
            return movies ?? new List<Movie>();
        }

        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Movie>($"api/Movies/{id}");
        }

        public async Task CreateMovieAsync(Movie movie)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Movies", movie);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Movies/{movie.Id}", movie);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteMovieAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Movies/{id}");
            response.EnsureSuccessStatusCode();
        }

        // Directors

        public async Task<List<Director>> GetDirectorsAsync()
        {
            var directors = await _httpClient.GetFromJsonAsync<List<Director>>("api/Directors");
            return directors ?? new List<Director>();
        }

        public async Task<Director?> GetDirectorByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Director>($"api/Directors/{id}");
        }

        // Genres

        public async Task<List<Genre>> GetGenresAsync()
        {
            var genres = await _httpClient.GetFromJsonAsync<List<Genre>>("api/Genres");
            return genres ?? new List<Genre>();
        }

        public async Task<Genre?> GetGenreByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Genre>($"api/Genres/{id}");
        }

        // Auth

        public async Task<bool> RegisterAsync(User user)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/register", user);

            return response.IsSuccessStatusCode;
        }

        public async Task<string?> LoginAsync(User user)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", user);

            if (!response.IsSuccessStatusCode)
                return null;

            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();

            return loginResponse?.Token;
        }

        public void SetToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }
}