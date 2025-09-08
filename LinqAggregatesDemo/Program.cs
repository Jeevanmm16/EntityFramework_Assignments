using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LinqAggregatesDemo.Data;

namespace LinqAggregatesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            // ensure DB schema is created via migrations (preferred)
            context.Database.Migrate();

            // ===== Aggregates & Grouping =====
            var totalOrders = context.Orders.Count();
            var avgAmount = context.Orders.Average(o => o.TotalAmount);

            var byCustomer = context.Orders
      .GroupBy(o => o.CustomerName)
      .Select(g => new
      {
          Customer = g.Key,
          Total = g.Sum(x => x.TotalAmount)
      })
      .OrderByDescending(x => (double)x.Total) // cast to double
      .ToList();


            Console.WriteLine($"Total Orders: {totalOrders}");
            Console.WriteLine($"Average Order Amount: {avgAmount:F2}");
            Console.WriteLine("By Customer:");
            foreach (var item in byCustomer)
            {
                Console.WriteLine($"- {item.Customer}: {item.Total}");
            }
        }
    }
}
