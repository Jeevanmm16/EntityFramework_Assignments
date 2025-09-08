
using Microsoft.EntityFrameworkCore;
using PerformanceDemo.Data;
using PerformanceDemo.Models;
using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated(); // Make sure DB exists

        while (true)
        {
            Console.WriteLine("\n=== EF Core Performance Comparison ===");
            Console.WriteLine("1. Run Single Query with Includes");
            Console.WriteLine("2. Run Split Query (AsSplitQuery)");
            Console.WriteLine("3. Run Projection (DTO + NoTracking)");
            Console.WriteLine("4. Exit");

            int choice = InputHelper.GetValidInt("Enter choice: ", 1, 4);

            switch (choice)
            {
                case 1:
                    Measure("Single Query with Includes", () =>
                        context.Orders
                            .Include(o => o.Items)
                            .ThenInclude(i => i.Product)
                            .ToList());
                    break;

                case 2:
                    Measure("Split Query", () =>
                        context.Orders
                            .Include(o => o.Items)
                            .ThenInclude(i => i.Product)
                            .AsSplitQuery()
                            .ToList());
                    break;

                case 3:
                    Measure("Projection + NoTracking", () =>
                        context.Orders
                            .AsNoTracking()
                            .Select(o => new OrderDto
                            {
                                OrderId = o.Id,
                                CreatedDate = o.CreatedDate,
                                Products = o.Items.Select(i => i.Product.Name).ToList()
                            }).ToList());
                    break;

                case 4:
                    return;
            }
        }
    }
    public static class InputHelper
    {
        public static int GetValidInt(string prompt, int min, int max)
        {
            int value;
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (int.TryParse(input, out value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Invalid input. Enter a number between {min} and {max}.");
            }
        }
    }

    static void Measure(string label, Func<object> action)
    {
        var sw = Stopwatch.StartNew();
        var result = action();
        sw.Stop();
        Console.WriteLine($"{label} time: {sw.ElapsedMilliseconds} ms");
    }
}