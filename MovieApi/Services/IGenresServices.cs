using MovieApi.Models;

namespace MovieApi.Services
{
    public interface IGenresServices
    {
        Task<IEnumerable<Genre>> GetAllGenresAsync();
        Task<Genre?> GetGenreByIdAsync(int id);
        Task<Genre> CreateGenreAsync(Genre genre);
        Task<Genre?> UpdateGenreAsync(Genre genre);
        Task<Genre?> DeleteGenreAsync(Genre genre);
    }
}
