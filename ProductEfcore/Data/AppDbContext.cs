using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ProductEfcore.Models;

namespace ProductEfcore.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products => Set<Product>();

        private readonly string _connectionString;

        public AppDbContext()
        {
            // Read connection string from appsettings.json
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(_connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed sample data (optional)
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 55000, Category = "Electronics" }
            );
        }
    }
}
