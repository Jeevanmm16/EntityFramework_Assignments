using Efloading.Data;
using Microsoft.EntityFrameworkCore;
using Efloading.Models;

namespace Efloading.Services;

public class AuthorService
{
    private readonly AppDbContext _context;

    public AuthorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task EagerLoading()
    {
        var authors = await _context.Authors
            .Include(a => a.Books)
            .ToListAsync();

        foreach (var author in authors)
        {
            Console.WriteLine($"Eager: Author '{author.Name}' -> {author.Books.Count} books");
        }
    }

    public async Task ExplicitLoading()
    {
        var author = await _context.Authors
            .FirstAsync(a => a.Name == "Jane");

        await _context.Entry(author)
            .Collection(a => a.Books)
            .LoadAsync();

        Console.WriteLine($"Explicit: Loaded books for '{author.Name}' on demand");
    }

    public async Task LazyLoading()
    {
        var author = await _context.Authors
            .FirstAsync(a => a.Name == "Martin");

        Console.WriteLine($"Lazy: {author.Name} has {author.Books.Count} books");
    }
}
