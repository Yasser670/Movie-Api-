using MovieApi.Models;
using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTO
{
    public class MovieDTO
    {
        [MaxLength(250)]
        public string Title { get; set; }
        public int Year { get; set; }
        public int Rate { get; set; }

        public string Storyline { get; set; }
        public IFormFile? Poster { get; set; }
        public int GenreId { get; set; }
    }
}
