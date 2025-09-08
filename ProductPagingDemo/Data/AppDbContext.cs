using Microsoft.EntityFrameworkCore;
using ProductPagingDemo.Models;

namespace ProductPagingDemo.Data;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed sample products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "X", Price = 999 },
            new Product { Id = 2, Name = "Y", Price = 850 },
            new Product { Id = 3, Name = "Z", Price = 700 },
            new Product { Id = 4, Name = "P", Price = 600 },
            new Product { Id = 5, Name = "Q", Price = 550 },
            new Product { Id = 6, Name = "R", Price = 500 },
            new Product { Id = 7, Name = "S", Price = 450 },
            new Product { Id = 8, Name = "T", Price = 400 },
            new Product { Id = 9, Name = "U", Price = 350 },
            new Product { Id = 10, Name = "V", Price = 300 }
        );
    }
}
