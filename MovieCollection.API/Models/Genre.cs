using System.ComponentModel.DataAnnotations;

namespace MovieCollection.API.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Name { get; set; }

        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}