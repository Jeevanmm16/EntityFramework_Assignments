using Microsoft.EntityFrameworkCore;
using TransactionsDemo.Data;
using TransactionsDemo.Models;

namespace TransactionsDemo.Services;

public class OrderService
{
    private readonly AppDbContext context;

    public OrderService(AppDbContext context)
    {
        this.context = context;
    }

    public async Task PlaceOrderAsync(int customerId, int productId, int qty)
    {
        using var tx = await context.Database.BeginTransactionAsync();

        try
        {
            var product = await context.Products.FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            if (product.Stock < qty)
            {
                Console.WriteLine("Insufficient stock. Transaction rolled back.");
                await tx.RollbackAsync();
                return;
            }

            // Create Order
            var order = new Order
            {
                CustomerId = customerId,
                Total = product.Price * qty
            };
            context.Orders.Add(order);
            await context.SaveChangesAsync();

            // Create OrderItem
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = productId,
                Qty = qty,
                Price = product.Price
            };
            context.OrderItems.Add(orderItem);

            // Update stock
            product.Stock -= qty;

            await context.SaveChangesAsync();
            await tx.CommitAsync();

            Console.WriteLine($"Order {order.Id} placed successfully.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            Console.WriteLine($"Error: {ex.Message}. Transaction rolled back.");
        }
    }
}
