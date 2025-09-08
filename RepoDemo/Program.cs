using Microsoft.EntityFrameworkCore;
using RepoDemo.Data;
using RepoDemo.Models;
using RepoDemo.Repositories;

namespace RepoDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            context.Database.Migrate(); // create/update schema via migrations

            var repo = new ProductRepository(context);

            // Seed once (idempotent)
            if (!context.Products.Any())
            {
                repo.Add(new Product { Name = "Book", Price = 150m });
                repo.Add(new Product { Name = "Laptop", Price = 550m });
                repo.Add(new Product { Name = "Tablet", Price = 800m });
                repo.Add(new Product { Name = "Cable", Price = 50m });
                repo.Add(new Product { Name = "Monitor", Price = 300m }); // boundary value
            }

            Console.WriteLine("Products > 300:");
            foreach (var p in repo.GetAbovePrice(300m))
                Console.WriteLine($"{p.Name} - {p.Price}");

            // Example delete usage (delete the cheap Cable if present)
            var cableId = context.Products.Where(p => p.Name == "Cable")
                                          .Select(p => p.Id).FirstOrDefault();
            if (cableId != 0)
            {
                repo.Delete(cableId);
                Console.WriteLine($"Deleted product with Id={cableId}");
            }
        }
    }
}
