using System.ComponentModel.DataAnnotations;

namespace MovieCollection.MVC.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public int Year { get; set; }

        [Range(0, 10)]
        public double Rating { get; set; }

        [Range(1, 500)]
        public int DurationMinutes { get; set; }

        public int DirectorId { get; set; }

        public int GenreId { get; set; }

        public Director Director { get; set; }

        public Genre Genre { get; set; }
    }
}