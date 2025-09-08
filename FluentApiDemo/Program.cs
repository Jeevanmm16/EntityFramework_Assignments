using FluentApiDemo.Data;
using FluentApiDemo.Models;
using Microsoft.EntityFrameworkCore;
using System;

class Program
{
    static void Main(string[] args)
    {
        using var context = new AppDbContext();
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        Console.WriteLine("Database created with Fluent API constraints.");

        // Valid product
        var p1 = new Product { Name = "Laptop", Price = 55000.25m };
        context.Products.Add(p1);
        context.SaveChanges();
        Console.WriteLine("Inserted Product: " + p1.Name);

        // Invalid product (null Name → will throw exception)
        try
        {
            var p2 = new Product { Price = 2000m };
            context.Products.Add(p2);
            context.SaveChanges();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Insert failed as expected: " + ex.Message);
        }
    }
}
