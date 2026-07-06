using System.ComponentModel.DataAnnotations;

namespace MovieCollection.API.Models
{
    public class Director
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required]
        [MaxLength(50)]
        public string Surname { get; set; }

        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}