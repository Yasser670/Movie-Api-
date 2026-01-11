using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTO
{
    public class CreateGenreDTO
    {
        [MaxLength(100)]
        public string Name { get; set; }
    }
}
