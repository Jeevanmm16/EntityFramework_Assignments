using Microsoft.EntityFrameworkCore;
using StudentCourseDemo.Data;

namespace StudentCourseDemo.Services;

public class StudentService
{
    private readonly AppDbContext _context;

    public StudentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task PrintStudentsWithCoursesAsync()
    {
        var students = await _context.Students
            .Select(s => new
            {
                s.Name,
                Courses = s.Enrollments
                           .Select(e => new { Title = e.Course!.Title, Grade = e.Grade })
            })
            .ToListAsync();

        foreach (var s in students)
        {
            Console.WriteLine($"{s.Name}:");
            foreach (var c in s.Courses)
            {
                Console.WriteLine($"- {c.Title} ({c.Grade})");
            }
        }
    }
}
