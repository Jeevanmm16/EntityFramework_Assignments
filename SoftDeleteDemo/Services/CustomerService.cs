using Microsoft.EntityFrameworkCore;
using SoftDeleteDemo.Data;
using SoftDeleteDemo.Models;

namespace SoftDeleteDemo.Services;

public class CustomerService
{
    private readonly AppDbContext context;

    public CustomerService(AppDbContext context)
    {
        this.context = context;
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        return await context.Customers.AsNoTracking().ToListAsync();
    }

    public async Task<List<Customer>> GetAllWithDeletedAsync()
    {
        return await context.Customers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task SoftDeleteAsync(int id)
    {
        var customer = await context.Customers
            .IgnoreQueryFilters() // Needed to fetch deleted too
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer != null)
        {
            customer.IsDeleted = true;
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"DB Update Error: {ex.Message}");
            }
        }
    }
}
