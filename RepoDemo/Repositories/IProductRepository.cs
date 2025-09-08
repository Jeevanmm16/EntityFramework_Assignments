using RepoDemo.Models;
using System.Collections.Generic;

namespace RepoDemo.Repositories
{
    public interface IProductRepository
    {
        void Add(Product product);
        IEnumerable<Product> GetAbovePrice(decimal price);
        void Delete(int id);
    }
}
