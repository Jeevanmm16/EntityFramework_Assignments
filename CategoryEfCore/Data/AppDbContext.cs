using Microsoft.EntityFrameworkCore;
using CategoryEfCore.Models;
using Microsoft.Extensions.Configuration;

namespace CategoryEfCore.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; } = null!;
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
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Books" },
                new Category { Id = 2, Name = "Electronics" }
            );
        }
    }
}
