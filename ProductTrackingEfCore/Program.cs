using System.Diagnostics;
using ProductTrackingEfCore.Data;
using Microsoft.EntityFrameworkCore;

namespace ProductTrackingEfCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            context.Database.Migrate(); // Ensure DB + seed

            var sw = new Stopwatch();

            // Tracked query (default)
            sw.Start();
            var trackedProducts = context.Products.ToList();
            sw.Stop();
            Console.WriteLine($"Tracked read: {sw.ElapsedMilliseconds} ms");

            // Untracked query
            sw.Restart();
            var untrackedProducts = context.Products.AsNoTracking().ToList();
            sw.Stop();
            Console.WriteLine($"AsNoTracking read: {sw.ElapsedMilliseconds} ms");

            // Try modifying untracked entity
            var product = context.Products.AsNoTracking().First();
            product.Price += 100; // Won't be saved
            context.SaveChanges();

            Console.WriteLine("Untracked change not saved (as expected)");

            // Verify
            var verify = context.Products.Find(product.Id);
            Console.WriteLine($"Price in DB is still {verify!.Price}");
        }
    }
}
