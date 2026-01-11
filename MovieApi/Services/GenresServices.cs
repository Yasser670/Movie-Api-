using Microsoft.EntityFrameworkCore;
using MovieApi.Models;

namespace MovieApi.Services
{
    public class GenresServices : IGenresServices
    {
        private readonly ApplocationDbContext _db;

        public GenresServices(ApplocationDbContext db)
        {
            _db = db;
        }

        public Task<Genre?> GetGenreByIdAsync(int id)
        {
            return _db.Genres.FirstOrDefaultAsync(g => g.Id == id);
        }

        async Task<Genre> IGenresServices.CreateGenreAsync(Genre genre)
        {
            await _db.Genres.AddAsync(genre);
            await _db.SaveChangesAsync();
            return genre;
        }

        async Task<Genre?> IGenresServices.DeleteGenreAsync(Genre genre)
        {
            _db.Genres.Remove(genre);
            await _db.SaveChangesAsync();
            return genre;
        }

        async Task<IEnumerable<Genre>> IGenresServices.GetAllGenresAsync()
        {
            return await _db.Genres.OrderBy(g => g.Name).ToListAsync();
        }

        async Task<Genre?> IGenresServices.UpdateGenreAsync(Genre genre)
        {
            _db.Genres.Update(genre);
            await _db.SaveChangesAsync();
            return genre;
        }
    }
}
