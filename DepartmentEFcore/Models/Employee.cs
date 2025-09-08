namespace DepartmentEfCore.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        // Foreign Key
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
    }
}
