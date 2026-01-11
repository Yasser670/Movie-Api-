using System.ComponentModel.DataAnnotations;

namespace MovieApi.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [MaxLength(250)]
        public string Title { get; set; }
        public int Year { get; set; }
        public int Rate { get; set; }
        
        public string Storyline { get; set; }
        public byte[] Poster { get; set; }
        public Genre Genre { get; set; }
        public int GenreId { get; set; }
    }
}
