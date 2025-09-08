using Microsoft.EntityFrameworkCore;
using ProductTrackingEfCore.Models;
using Microsoft.Extensions.Configuration;

namespace ProductTrackingEfCore.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; } = null!;
        private readonly IConfiguration _configuration;

        public AppDbContext()
        {
            _configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(_configuration.GetConnectionString("DefaultConnection"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed ~1000 products
            var products = new List<Product>();
            for (int i = 1; i <= 1000; i++)
            {
                products.Add(new Product { Id = i, Name = $"Product {i}", Price = i * 10 });
            }
            modelBuilder.Entity<Product>().HasData(products);
        }
    }
}
