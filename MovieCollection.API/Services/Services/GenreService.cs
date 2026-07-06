using MovieCollection.API.Models;
using MovieCollection.API.Repository.Interfaces;
using MovieCollection.API.Services.Interfaces;

namespace MovieCollection.API.Services.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;

        public GenreService(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        public async Task<IEnumerable<Genre>> GetAllAsync()
        {
            return await _genreRepository.GetAllAsync();
        }

        public async Task<Genre?> GetByIdAsync(int id)
        {
            return await _genreRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(Genre genre)
        {
            await _genreRepository.AddAsync(genre);
        }

        public async Task UpdateAsync(Genre genre)
        {
            await _genreRepository.UpdateAsync(genre);
        }

        public async Task DeleteAsync(int id)
        {
            await _genreRepository.DeleteAsync(id);
        }
    }
}