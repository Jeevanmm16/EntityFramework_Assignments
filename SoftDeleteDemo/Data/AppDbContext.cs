using Microsoft.EntityFrameworkCore;
using SoftDeleteDemo.Models;

namespace SoftDeleteDemo.Data;

public class AppDbContext : DbContext
{
    public DbSet<Customer> Customers { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // 👇 Add this for design-time usage (EF CLI)
    public AppDbContext() { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // fallback for design-time migrations
            optionsBuilder.UseSqlite("Data Source=softdelete.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>()
            .HasQueryFilter(c => !c.IsDeleted);

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Alice", IsDeleted = false },
            new Customer { Id = 2, Name = "Bob", IsDeleted = false },
            new Customer { Id = 3, Name = "Charlie", IsDeleted = false }
        );
    }
}
