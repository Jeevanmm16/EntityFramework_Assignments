using ChangeTrackingEfCore.Data;
using ChangeTrackingEfCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChangeTrackingEfCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            // 1. Added
            var book = new Book { Title = "EF Core In Action" };
            Console.WriteLine("Before Save: " + context.Entry(book).State);

            context.Books.Add(book);
            Console.WriteLine("After Add(): " + context.Entry(book).State);

            context.SaveChanges();
            Console.WriteLine("After SaveChanges(): " + context.Entry(book).State);

            // 2. Modified
            book.Title = "EF Core Updated";
            Console.WriteLine("After Update: " + context.Entry(book).State);

            context.SaveChanges();
            Console.WriteLine("After SaveChanges() for update: " + context.Entry(book).State);

            // 3. Deleted
            context.Books.Remove(book);
            Console.WriteLine("After Remove: " + context.Entry(book).State);

            context.SaveChanges();
            Console.WriteLine("After SaveChanges() for delete: " + context.Entry(book).State);
        }
    }
}
