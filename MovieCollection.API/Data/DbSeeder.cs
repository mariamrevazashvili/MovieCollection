using Microsoft.EntityFrameworkCore;
using MovieCollection.API.Models;

namespace MovieCollection.API.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(MovieDbContext context)
        {
            await context.Database.MigrateAsync();

            await SeedGenresAsync(context);
            await SeedDirectorsAsync(context);
            await SeedUsersAsync(context);
            await SeedMoviesAsync(context);
        }

        private static async Task SeedGenresAsync(MovieDbContext context)
        {
            if (await context.Genres.AnyAsync())
                return;

            var genres = new[]
            {
                new Genre { Name = "Drama" },
                new Genre { Name = "Crime" },
                new Genre { Name = "Action" },
                new Genre { Name = "Fantasy" },
                new Genre { Name = "Sci-Fi" },
                new Genre { Name = "Western" },
                new Genre { Name = "Adventure" }
            };

            await context.Genres.AddRangeAsync(genres);
            await context.SaveChangesAsync();
        }

        private static async Task SeedDirectorsAsync(MovieDbContext context)
        {
            if (await context.Directors.AnyAsync())
                return;

            var directors = new[]
            {
                new Director { Name = "Frank" , Surname = "Darabont" },
                new Director { Name = "Francis" , Surname = "Ford Coppola" },
                new Director { Name = "Christopher" , Surname = "Nolan" },
                new Director { Name = "Sidney" , Surname = "Lumet" },
                new Director { Name = "Peter" , Surname = "Jackson" },
                new Director { Name = "Steven" , Surname = "Spielberg" },
                new Director { Name = "Quentin" , Surname = "Tarantino" },
                new Director { Name = "Sergio" , Surname = "Leone" },
                new Director { Name = "Robert" , Surname = "Zemeckis" },
                new Director { Name = "David" , Surname = "Fincher" },
                new Director { Name = "Irvin" , Surname = "Kershner" },
                new Director { Name = "Lana" , Surname = "Wachowski" },
                new Director { Name = "Martin" , Surname = "Scorsese" },
                new Director { Name = "Milos" , Surname = "Forman" }
            };

            await context.Directors.AddRangeAsync(directors);
            await context.SaveChangesAsync();
        }

        private static async Task SeedUsersAsync(MovieDbContext context)
        {
            if (await context.Users.AnyAsync())
                return;

            var users = new[]
            {
                new User { Id= 1 , Username = "admin", Password = HashPassword("1234")  },
                new User { Id = 2, Username = "test1", Password = HashPassword("12345") }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }

        private static string HashPassword(string password) => password;

        private static async Task SeedMoviesAsync(MovieDbContext context)
        {
            if (await context.Movies.AnyAsync())
                return;

            var directorIds = await context.Directors.ToDictionaryAsync(d => d.Name + " " + d.Surname, d => d.Id);
            var genreIds = await context.Genres.ToDictionaryAsync(g => g.Name, g => g.Id);

            var data = new (string Title, int Year, double Rating, int Duration, string Director, string Genre)[]
            {
                ("The Shawshank Redemption",                        1994, 9.3, 142, "Frank Darabont",       "Drama"),
                ("The Godfather",                                   1972, 9.2, 175, "Francis Ford Coppola", "Crime"),
                ("The Dark Knight",                                 2008, 9.1, 152, "Christopher Nolan",    "Action"),
                ("The Godfather Part II",                           1974, 9.0, 202, "Francis Ford Coppola", "Crime"),
                ("12 Angry Men",                                    1957, 9.0,  96, "Sidney Lumet",         "Drama"),
                ("The Lord of the Rings: The Return of the King",   2003, 9.0, 201, "Peter Jackson",        "Adventure"),
                ("Schindler's List",                                1993, 9.0, 195, "Steven Spielberg",     "Drama"),
                ("The Lord of the Rings: The Fellowship of the Ring",2001, 8.9, 178, "Peter Jackson",       "Adventure"),
                ("Pulp Fiction",                                    1994, 8.8, 154, "Quentin Tarantino",    "Crime"),
                ("The Good, the Bad and the Ugly",                  1966, 8.8, 178, "Sergio Leone",         "Western"),
                ("The Lord of the Rings: The Two Towers",           2002, 8.8, 179, "Peter Jackson",        "Adventure"),
                ("Forrest Gump",                                    1994, 8.8, 142, "Robert Zemeckis",      "Drama"),
                ("Fight Club",                                      1999, 8.8, 139, "David Fincher",        "Drama"),
                ("Inception",                                       2010, 8.8, 148, "Christopher Nolan",    "Sci-Fi"),
                ("Star Wars: Episode V - The Empire Strikes Back",  1980, 8.7, 124, "Irvin Kershner",       "Fantasy"),
                ("The Matrix",                                      1999, 8.7, 136, "Lana Wachowski",       "Sci-Fi"),
                ("Interstellar",                                    2014, 8.7, 169, "Christopher Nolan",    "Sci-Fi"),
                ("GoodFellas",                                      1990, 8.7, 145, "Martin Scorsese",      "Crime"),
                ("One Flew Over the Cuckoo's Nest",                 1975, 8.6, 133, "Milos Forman",         "Drama"),
                ("Seven",                                           1995, 8.6, 127, "David Fincher",        "Crime")
            };

            var movies = data.Select(m => new Movie
            {
                Title = m.Title,
                Year = m.Year,
                Rating = m.Rating,
                DurationMinutes = m.Duration,
                DirectorId = directorIds[m.Director],
                GenreId = genreIds[m.Genre]
            });

            await context.Movies.AddRangeAsync(movies);
            await context.SaveChangesAsync();
        }
    }
}