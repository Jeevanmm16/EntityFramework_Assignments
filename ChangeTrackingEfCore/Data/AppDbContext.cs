using Microsoft.EntityFrameworkCore;
using ChangeTrackingEfCore.Models;
using Microsoft.Extensions.Configuration;

namespace ChangeTrackingEfCore.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; } = null!;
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
    }
}
