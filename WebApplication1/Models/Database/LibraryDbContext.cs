using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Models.Database
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<Book> books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().Property(b => b.BookId).ValueGeneratedNever();
        }
    }
}
