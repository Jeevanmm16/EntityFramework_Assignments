using Microsoft.EntityFrameworkCore;
using ProductPagingDemo.Data;
using ProductPagingDemo.DTOs;

namespace ProductPagingDemo.Services;

public class ProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductDto>> GetPagedProductsAsync(int pageNumber, int pageSize)
    {
        return await _context.Products
     .OrderByDescending(p => (double)p.Price)       // Cast to double
     .Skip((pageNumber - 1) * pageSize)
     .Take(pageSize)
     .Select(p => new ProductDto
     {
         Name = p.Name,
         Price = p.Price
     })
     .ToListAsync();

    }
}
