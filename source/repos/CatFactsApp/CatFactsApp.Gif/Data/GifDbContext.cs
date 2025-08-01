using CatFactsApp.Gif.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatFactsApp.Gif.Data
{
    public class GifDbContext : DbContext
    {
        public DbSet<History> History { get; set; }

        public GifDbContext(DbContextOptions<GifDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<History>().HasKey(h => h.Id);
        }

    }
}
