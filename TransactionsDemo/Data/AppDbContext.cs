using Microsoft.EntityFrameworkCore;
using TransactionsDemo.Models;

namespace TransactionsDemo.Data;

public class AppDbContext : DbContext
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed demo data
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Alice", IsDeleted = false }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Stock = 1, Price = 50000 },
            new Product { Id = 2, Name = "Mouse", Stock = 10, Price = 500 }
        );
    }
}
