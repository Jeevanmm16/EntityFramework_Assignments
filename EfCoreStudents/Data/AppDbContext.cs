using EfCoreStudents.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace EfCoreStudents.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name)
                  .IsRequired()
                  .HasMaxLength(100);
            entity.Property(x => x.Age)
                  .IsRequired();
        });
        modelBuilder.Entity<Student>().HasData(
          new Student { Id = 1, Name = "Alice", Age = 20 },
          new Student { Id = 2, Name = "Bob", Age = 22 }
      );
    }
}
