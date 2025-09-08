using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PerformanceDemo.Models;

namespace PerformanceDemo.Data;

public class AppDbContext : DbContext
{
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Product> Products { get; set; }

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
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.CreatedDate).IsRequired();
            entity.HasMany(o => o.Items).WithOne(i => i.Order).HasForeignKey(i => i.OrderId);
        });
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(oi => oi.Id);
            entity.Property(oi => oi.Quantity).IsRequired();
            entity.HasOne(oi => oi.Product).WithMany().HasForeignKey(oi => oi.ProductId);
        });
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
        });
        modelBuilder.Entity<Product>().HasData(
      new Product { Id = 1, Name = "Laptop", Price = 1200 },
      new Product { Id = 2, Name = "Mouse", Price = 25 },
      new Product { Id = 3, Name = "Keyboard", Price = 50 }
      );


        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, CreatedDate = new DateTime(2025, 1, 1) }
        );


        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1 },
            new OrderItem { Id = 2, OrderId = 1, ProductId = 2, Quantity = 2 },
            new OrderItem { Id = 3, OrderId = 1, ProductId = 3, Quantity = 1 }
        );

    }
}

