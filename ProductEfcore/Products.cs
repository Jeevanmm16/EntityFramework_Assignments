using Microsoft.EntityFrameworkCore;
using ProductEfcore.Data;
using ProductEfcore.Services;

namespace ProductEfcore
{
    internal class Products
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            context.Database.Migrate(); // Apply migrations automatically
            var productService = new ProductService(context);

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- Product Management ---");
                Console.WriteLine("1. Show All Products");
                Console.WriteLine("2. Add Product");
                Console.WriteLine("3. Update Product Price");
                Console.WriteLine("4. Delete Product");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        productService.GetAll();
                        break;

                    case "2":
                        Console.Write("Enter Product Name: ");
                        string? name = Console.ReadLine()?.Trim();
                        Console.Write("Enter Price: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                        {
                            Console.WriteLine("Invalid price!");
                            break;
                        }
                        Console.Write("Enter Category: ");
                        string? category = Console.ReadLine()?.Trim();

                        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category))
                        {
                            Console.WriteLine("Name and Category cannot be empty!");
                            break;
                        }

                        productService.AddProduct(name, price, category);
                        break;

                    case "3":
                        Console.Write("Enter Product Name to Update: ");
                        string? updateName = Console.ReadLine()?.Trim();
                        if (string.IsNullOrWhiteSpace(updateName))
                        {
                            Console.WriteLine("Name cannot be empty!");
                            break;
                        }

                        Console.Write("Enter New Price: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal newPrice))
                        {
                            Console.WriteLine("Invalid price!");
                            break;
                        }

                        if (!productService.UpdatePrice(updateName, newPrice))
                        {
                            Console.WriteLine($"Product '{updateName}' not found!");
                        }
                        break;

                    case "4":
                        Console.Write("Enter Product Id to Delete: ");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine("Invalid Id!");
                            break;
                        }

                        if (!productService.Delete(id))
                        {
                            Console.WriteLine($"Product with Id {id} not found!");
                        }
                        break;

                    case "5":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Try again!");
                        break;
                }
            }
        }
    }
}
