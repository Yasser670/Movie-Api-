using Microsoft.EntityFrameworkCore;
using MovieApi.Models;

namespace MovieApi.Services
{
    public class MoviesServices : IMoviesServices
    {
        private readonly ApplocationDbContext _db;
        public MoviesServices(ApplocationDbContext db)
        {
            _db = db;
        }
        async Task<Movie> IMoviesServices.CreateMovieAsync(Movie movie)
        {
            await _db.Movies.AddAsync(movie);
            await _db.SaveChangesAsync();
            return movie;
        }

        async Task<Movie?> IMoviesServices.DeleteMovieAsync(Movie movie)
        {
            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
            return movie;
        }

        async Task<IEnumerable<Movie>> IMoviesServices.GetAllMoviesAsync()
        {
            return await _db.Movies.Include(m => m.Genre).ToListAsync();
        }

        async Task<Movie?> IMoviesServices.GetMovieByIdAsync(int id)
        {
            return await _db.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);

        }

        async Task<Movie?> IMoviesServices.UpdateMovieAsync(Movie movie)
        {
             _db.Movies.Update(movie);
            await _db.SaveChangesAsync();
            return movie;
        }
    }
}
