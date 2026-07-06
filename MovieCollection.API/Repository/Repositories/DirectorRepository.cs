using Microsoft.EntityFrameworkCore;
using MovieCollection.API.Data;
using MovieCollection.API.Models;
using MovieCollection.API.Repository.Interfaces;

namespace MovieCollection.API.Repository.Repositories
{
    public class DirectorRepository : IDirectorRepository
    {
        private readonly MovieDbContext _context;

        public DirectorRepository(MovieDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Director>> GetAllAsync()
        {
            return await _context.Directors
                .Include(d => d.Movies)
                .ToListAsync();
        }

        public async Task<Director?> GetByIdAsync(int id)
        {
            return await _context.Directors
                .Include(d => d.Movies)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task AddAsync(Director director)
        {
            await _context.Directors.AddAsync(director);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Director director)
        {
            _context.Directors.Update(director);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var director = await _context.Directors.FindAsync(id);
            if (director != null)
            {
                _context.Directors.Remove(director);
                await _context.SaveChangesAsync();
            }
        }
    }
}