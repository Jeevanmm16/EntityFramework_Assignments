using CategoryEfCore.Data;
using Microsoft.EntityFrameworkCore;

namespace CategoryEfCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            context.Database.Migrate();

            var categories = context.Categories.AsNoTracking().ToList();

            Console.WriteLine("Categories after migration:\n");
            foreach (var cat in categories)
            {
                //Console.WriteLine($"Id: {cat.Id}, Name: {cat.Name}, Description: {cat.Description}");
            }
        }
    }
}
