using MovieCollection.API.Models;

namespace MovieCollection.API.Repository.Interfaces
{
    public interface IDirectorRepository
    {
        Task<IEnumerable<Director>> GetAllAsync();
        Task<Director?> GetByIdAsync(int id);
        Task AddAsync(Director director);
        Task UpdateAsync(Director director);
        Task DeleteAsync(int id);
    }
}