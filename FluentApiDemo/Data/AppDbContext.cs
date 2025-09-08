using FluentApiDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FluentApiDemo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory) // safer than Directory.GetCurrentDirectory()
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                var connectionString = config.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlite(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                // Name Required
                entity.Property(p => p.Name)
                      .IsRequired();

                // Price with Precision (18,2)
                entity.Property(p => p.Price)
                      .HasPrecision(18, 2);

                // Index on Name
                entity.HasIndex(p => p.Name)
                      .IsUnique(false); // allow duplicates
            });
        }
    }
}
