
using System.Collections.Generic;

namespace DepartmentEfCore.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        // Navigation property
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
