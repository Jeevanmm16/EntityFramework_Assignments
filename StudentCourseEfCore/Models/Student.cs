using System.Collections.Generic;

namespace StudentCourseEfCore.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        // Navigation
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
