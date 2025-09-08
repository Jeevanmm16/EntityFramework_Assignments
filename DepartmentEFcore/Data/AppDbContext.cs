using Microsoft.EntityFrameworkCore;
using DepartmentEfCore.Models;
using Microsoft.Extensions.Configuration;

namespace DepartmentEfCore.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Employee> Employees { get; set; } = null!;
        private readonly IConfiguration _configuration;

        public AppDbContext()
        {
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
            // Department → Employees (1-to-many)
            modelBuilder.Entity<Department>()
                        .HasMany(d => d.Employees)
                        .WithOne(e => e.Department)
                        .HasForeignKey(e => e.DepartmentId);

            // Seed data
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "IT" }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, Name = "John", DepartmentId = 1 },
                new Employee { Id = 2, Name = "Mary", DepartmentId = 1 }
            );
        }
    }
}
