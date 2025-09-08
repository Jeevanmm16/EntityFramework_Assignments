using Microsoft.EntityFrameworkCore;
using ProductEfcore.Data;
using ProductEfcore.Models;

namespace ProductEfcore.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        // Add product
        public void AddProduct(string name, decimal price, string category)
        {
            try
            {
                var product = new Product { Name = name, Price = price, Category = category };
                _context.Products.Add(product);
                _context.SaveChanges();
                Console.WriteLine($"Added: {product.Name} ({product.Price})");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Error adding product: {ex.Message}");
            }
        }

        // Get all products
        public void GetAll()
        {
            var products = _context.Products.AsNoTracking().ToList();
            if (!products.Any())
            {
                Console.WriteLine("No products available.");
                return;
            }

            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id}: {p.Name} - {p.Price} - {p.Category}");
            }
        }

        // Update product price by name
        public bool UpdatePrice(string name, decimal newPrice)
        {
            var product = _context.Products.FirstOrDefault(p => p.Name == name);
            if (product == null) return false;

            product.Price = newPrice;
            _context.SaveChanges();
            Console.WriteLine($"Updated: {product.Name} -> {newPrice}");
            return true;
        }

        public bool Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            _context.SaveChanges();
            Console.WriteLine($"Deleted: {product.Name}");
            return true;
        }


        // Delete product by Id
       
    }
}
