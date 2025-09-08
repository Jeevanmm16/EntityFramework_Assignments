using BookEfCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace BookEfCore.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; } = null!;
        private readonly IConfiguration _configuration;

        public AppDbContext()
        {
            // Build configuration for reading appsettings.json
            _configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlite(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed data
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "C# Basics", Author = "John", Price = 250 },
                new Book { Id = 2, Title = "Advanced C#", Author = "Jane", Price = 400 },
                new Book { Id = 3, Title = "EF Core Guide", Author = "Bob", Price = 350 }
            );
        }
    }
}
