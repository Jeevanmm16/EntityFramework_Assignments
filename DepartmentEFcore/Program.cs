using DepartmentEfCore.Data;
using Microsoft.EntityFrameworkCore;

namespace DepartmentEfCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            context.Database.Migrate(); // Apply migrations

            var departments = context.Departments
                                     .Include(d => d.Employees) // eager-load employees
                                     .AsNoTracking()
                                     .ToList();

            foreach (var dept in departments)
            {
                Console.WriteLine($"Department: {dept.Name}");
                Console.WriteLine("Employees:");
                foreach (var emp in dept.Employees)
                {
                    Console.WriteLine($"- {emp.Name}");
                }
            }
        }
    }
}
