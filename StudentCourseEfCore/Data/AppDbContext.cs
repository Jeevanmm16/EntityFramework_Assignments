using Microsoft.EntityFrameworkCore;
using StudentCourseEfCore.Models;
using Microsoft.Extensions.Configuration;

namespace StudentCourseEfCore.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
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
            // Seed Students
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Alice" }
            );

            // Seed Courses
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Math" },
                new Course { Id = 2, Title = "Science" }
            );

            // Seed many-to-many relationship (implicit join table)
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Courses)
                .WithMany(c => c.Students)
                .UsingEntity(j => j.HasData(
                    new { StudentsId = 1, CoursesId = 1 }, // Alice -> Math
                    new { StudentsId = 1, CoursesId = 2 }  // Alice -> Science
                ));
        }
    }
}
