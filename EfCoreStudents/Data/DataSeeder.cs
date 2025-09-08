using EfCoreStudents.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCoreStudents.Data;

public static class DataSeeder
{
    public static async Task<List<string>> SeedStudentsAsync(AppDbContext context)
    {
        if (await context.Students.AnyAsync())
            return new List<string>();

        var students = new List<Student>
        {
            new() { Name = "John",  Age = 20 },
            new() {Name = "Alice", Age = 22 },
            new() { Name = "Bob",   Age = 19 }
        };

        await context.Students.AddRangeAsync(students);
        await context.SaveChangesAsync();

        return students.Select(s => s.Name).ToList();
    }
}
