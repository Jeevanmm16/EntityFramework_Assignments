using BookEfCore.Data;
using BookEfCore.Services;
using Microsoft.EntityFrameworkCore;

namespace BookEfCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            context.Database.Migrate(); // Apply migrations automatically

            var bookService = new BookService(context);

            // Execute required query
            bookService.ListExpensiveBooks();
        }
    }
}
