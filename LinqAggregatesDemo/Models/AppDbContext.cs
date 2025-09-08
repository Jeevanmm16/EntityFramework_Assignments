using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using LinqAggregatesDemo.Models;
using System;

namespace LinqAggregatesDemo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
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
            // seed 12 orders (values chosen so outputs match example)
            modelBuilder.Entity<Order>().HasData(
                // John (sum 4000)
                new Order { Id = 1, CustomerName = "John", TotalAmount = 1000m, CreatedOn = new DateTime(2025, 1, 1) },
                new Order { Id = 2, CustomerName = "John", TotalAmount = 1500m, CreatedOn = new DateTime(2025, 1, 2) },
                new Order { Id = 3, CustomerName = "John", TotalAmount = 1500m, CreatedOn = new DateTime(2025, 1, 3) },

                // Mary (sum 3500)
                new Order { Id = 4, CustomerName = "Mary", TotalAmount = 1500m, CreatedOn = new DateTime(2025, 1, 4) },
                new Order { Id = 5, CustomerName = "Mary", TotalAmount = 2000m, CreatedOn = new DateTime(2025, 1, 5) },

                // Others (7 orders sum 9906)
                new Order { Id = 6, CustomerName = "Alex", TotalAmount = 700m, CreatedOn = new DateTime(2025, 1, 6) },
                new Order { Id = 7, CustomerName = "Bob", TotalAmount = 800m, CreatedOn = new DateTime(2025, 1, 7) },
                new Order { Id = 8, CustomerName = "Carol", TotalAmount = 1200m, CreatedOn = new DateTime(2025, 1, 8) },
                new Order { Id = 9, CustomerName = "Dave", TotalAmount = 1800m, CreatedOn = new DateTime(2025, 1, 9) },
                new Order { Id = 10, CustomerName = "Eve", TotalAmount = 2000m, CreatedOn = new DateTime(2025, 1, 10) },
                new Order { Id = 11, CustomerName = "Frank", TotalAmount = 1400m, CreatedOn = new DateTime(2025, 1, 11) },
                new Order { Id = 12, CustomerName = "Gina", TotalAmount = 2006m, CreatedOn = new DateTime(2025, 1, 12) }
            );
        }
    }
}
