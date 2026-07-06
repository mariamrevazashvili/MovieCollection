using MovieCollection.API.Models;
using MovieCollection.API.Repository.Interfaces;
using MovieCollection.API.Services.Interfaces;

namespace MovieCollection.API.Services.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _movieRepository.GetAllAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _movieRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(Movie movie)
        {
            await _movieRepository.AddAsync(movie);
        }

        public async Task UpdateAsync(Movie movie)
        {
            await _movieRepository.UpdateAsync(movie);
        }

        public async Task DeleteAsync(int id)
        {
            await _movieRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Movie>> GetByGenreAsync(int genreId)
        {
            return await _movieRepository.GetByGenreAsync(genreId);
        }

        public async Task<IEnumerable<Movie>> GetByDirectorAsync(int directorId)
        {
            return await _movieRepository.GetByDirectorAsync(directorId);
        }

        public async Task<IEnumerable<Movie>> GetByYearAsync(int year)
        {
            return await _movieRepository.GetByYearAsync(year);
        }

        public async Task<IEnumerable<Movie>> GetByRatingAsync(double rating)
        {
            return await _movieRepository.GetByRatingAsync(rating);
        }
    }
}