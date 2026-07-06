using MovieCollection.API.Models;
using MovieCollection.API.Repository.Interfaces;
using MovieCollection.API.Services.Interfaces;

namespace MovieCollection.API.Services.Services
{
    public class DirectorService : IDirectorService
    {
        private readonly IDirectorRepository _directorRepository;

        public DirectorService(IDirectorRepository directorRepository)
        {
            _directorRepository = directorRepository;
        }

        public async Task<IEnumerable<Director>> GetAllAsync()
        {
            return await _directorRepository.GetAllAsync();
        }

        public async Task<Director?> GetByIdAsync(int id)
        {
            return await _directorRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(Director director)
        {
            await _directorRepository.AddAsync(director);
        }

        public async Task UpdateAsync(Director director)
        {
            await _directorRepository.UpdateAsync(director);
        }

        public async Task DeleteAsync(int id)
        {
            await _directorRepository.DeleteAsync(id);
        }
    }
}