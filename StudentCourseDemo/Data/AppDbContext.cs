using Microsoft.EntityFrameworkCore;
using StudentCourseDemo.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace StudentCourseDemo.Data;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Enrollment>()
            .HasKey(e => new { e.StudentId, e.CourseId });

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId);

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, Name = "Alice" }
        );

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "Math" },
            new Course { Id = 2, Title = "Science" }
        );

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { StudentId = 1, CourseId = 1, Grade = "A" },
            new Enrollment { StudentId = 1, CourseId = 2, Grade = "B+" }
        );
    }
}
