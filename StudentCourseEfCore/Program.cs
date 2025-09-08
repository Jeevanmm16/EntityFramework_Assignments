using StudentCourseEfCore.Data;
using Microsoft.EntityFrameworkCore;
using StudentCourseEfCore.Models;

namespace StudentCourseEfCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            context.Database.Migrate(); // Apply migrations

            var students = context.Students
                                  .Include(s => s.Courses) // eager-load courses
                                  .AsNoTracking()
                                  .ToList();
            var s1 = new Student();
            s1.Name= "jEEVAN";
            context.Attach(s1);
            context.SaveChanges();

            foreach (var student in students)
            {
                Console.WriteLine($"{student.Name} -> Courses: {string.Join(", ", student.Courses.Select(c => c.Title))}");
            }
        }
    }
}
