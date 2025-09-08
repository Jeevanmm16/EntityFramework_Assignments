using Microsoft.EntityFrameworkCore;
using Efloading.Models;

namespace Efloading.Data;

public class AppDbContext : DbContext
{
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed data
        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "Martin" },
            new Author { Id = 2, Name = "Jane" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Clean Code", AuthorId = 1 },
            new Book { Id = 2, Title = "Clean Architecture", AuthorId = 1 },
            new Book { Id = 3, Title = "Jane’s Journey", AuthorId = 2 }
        );
    }
}
