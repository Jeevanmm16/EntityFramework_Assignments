using System.Collections.Generic;

namespace StudentCourseEfCore.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;

        // Navigation
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
