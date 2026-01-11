using Microsoft.EntityFrameworkCore;

namespace MovieApi.Models
{
    public class ApplocationDbContext: DbContext
    {
        public ApplocationDbContext(DbContextOptions<ApplocationDbContext> options) : base(options)
        {
        }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Movie> Movies { get; set; }

    }
}
