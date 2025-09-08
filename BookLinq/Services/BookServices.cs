using BookEfCore.Data;
using BookEfCore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookEfCore.Services
{
    public class BookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        // List books with Price >= 300, ordered descending
        public void ListExpensiveBooks()
        {
            var books = _context.Books
              .AsNoTracking()
              .Where(b => b.Price >= 300)
              .OrderByDescending(b => (double)b.Price)
              .Select(b => new { b.Title, b.Price })
              .ToList();


            Console.WriteLine("Books with Price >= 300:\n");
            foreach (var book in books)
            {
                Console.WriteLine($"{book.Title} - {book.Price}");
            }
        }

        // Optional: Add more methods like AddBook, UpdateBookPrice, DeleteBook, etc.
    }
}
