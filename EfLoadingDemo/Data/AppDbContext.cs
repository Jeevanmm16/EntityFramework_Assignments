using EfLoadingDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace EfLoadingDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "Martin" },
                new Author { Id = 2, Name = "Jane" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Clean Code", AuthorId = 1 },
                new Book { Id = 2, Title = "Clean Architecture", AuthorId = 1 },
                new Book { Id = 3, Title = "Jane’s Novel 1", AuthorId = 2 },
                new Book { Id = 4, Title = "Jane’s Novel 2", AuthorId = 2 }
            );
        }
    }
}
