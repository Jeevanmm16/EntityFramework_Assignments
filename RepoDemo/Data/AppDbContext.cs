using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RepoDemo.Models;

namespace RepoDemo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products => Set<Product>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Look for appsettings.json in the output folder
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                var cs = config.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlite(cs);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(e =>
            {
                e.Property(p => p.Name).IsRequired();
                e.Property(p => p.Price).HasPrecision(18, 2);
                e.HasIndex(p => p.Name).IsUnique(false);
            });
        }
    }
}
