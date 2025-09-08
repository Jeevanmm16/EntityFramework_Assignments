namespace StudentCourseDemo.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Enrollment> Enrollments { get; set; } = new();
}
