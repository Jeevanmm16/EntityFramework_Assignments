using Microsoft.EntityFrameworkCore;
using RepoDemo.Data;
using RepoDemo.Models;

namespace RepoDemo.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) => _context = context;

        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public IEnumerable<Product> GetAbovePrice(decimal price)
        {
            return _context.Products
                           .AsNoTracking()
                           .Where(p => p.Price > price)
                           .OrderBy(p => p.Name)
                           .ToList();
        }

        public void Delete(int id)
        {
            var entity = _context.Products.Find(id);
            if (entity is null) return;
            _context.Products.Remove(entity);
            _context.SaveChanges();
        }
    }
}
