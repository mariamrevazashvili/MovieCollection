using MovieCollection.API.Models;

namespace MovieCollection.API.Services.Interfaces
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);

        Task AddAsync(Movie movie);
        Task UpdateAsync(Movie movie);
        Task DeleteAsync(int id);

        Task<IEnumerable<Movie>> GetByGenreAsync(int genreId);
        Task<IEnumerable<Movie>> GetByDirectorAsync(int directorId);
        Task<IEnumerable<Movie>> GetByYearAsync(int year);
        Task<IEnumerable<Movie>> GetByRatingAsync(double rating);
    }
}