using MovieCollection.MVC.Models;

namespace MovieCollection.MVC.Services.Interfaces
{
    public interface IApiService
    {
        // Movies
        Task<List<Movie>> GetMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task CreateMovieAsync(Movie movie);
        Task UpdateMovieAsync(Movie movie);
        Task DeleteMovieAsync(int id);

        // Directors
        Task<List<Director>> GetDirectorsAsync();
        Task<Director?> GetDirectorByIdAsync(int id);

        // Genres
        Task<List<Genre>> GetGenresAsync();
        Task<Genre?> GetGenreByIdAsync(int id);

        // Authentication
        Task<bool> RegisterAsync(User user);
        Task<string?> LoginAsync(User user);
        void SetToken(string token);
    }
}