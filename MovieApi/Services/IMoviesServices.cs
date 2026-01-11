using MovieApi.Models;

namespace MovieApi.Services
{
    public interface IMoviesServices
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task<Movie> CreateMovieAsync(Movie movie);
        Task<Movie?> UpdateMovieAsync(Movie movie);
        Task<Movie?> DeleteMovieAsync(Movie movie);

    }
}
