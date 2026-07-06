using Microsoft.EntityFrameworkCore;
using MovieCollection.API.Data;
using MovieCollection.API.Models;
using MovieCollection.API.Repository.Interfaces;

namespace MovieCollection.API.Repository.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MovieDbContext _context;

        public MovieRepository(MovieDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _context.Movies
                .Include(m => m.Director)
                .Include(m => m.Genre)
                .ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _context.Movies
                .Include(m => m.Director)
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AddAsync(Movie movie)
        {
            await _context.Movies.AddAsync(movie);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Movie movie)
        {
            _context.Movies.Update(movie);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Movie>> GetByGenreAsync(int genreId)
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .Where(m => m.GenreId == genreId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetByDirectorAsync(int directorId)
        {
            return await _context.Movies
                .Where(m => m.DirectorId == directorId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetByYearAsync(int year)
        {
            return await _context.Movies
                .Where(m => m.Year == year)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetByRatingAsync(double rating)
        {
            return await _context.Movies
                .Where(m => m.Rating >= rating)
                .ToListAsync();
        }
    }
}