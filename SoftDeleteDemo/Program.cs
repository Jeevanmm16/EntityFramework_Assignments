using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SoftDeleteDemo.Data;
using SoftDeleteDemo.Services;

// Build configuration
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

// Setup DI
var services = new ServiceCollection();
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(config.GetConnectionString("DefaultConnection")));
services.AddScoped<CustomerService>();

var provider = services.BuildServiceProvider();

// Apply migrations
using (var scope = provider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Run demo
using (var scope = provider.CreateScope())
{
    var service = scope.ServiceProvider.GetRequiredService<CustomerService>();

    Console.WriteLine("=== Default Query (Before Soft Delete) ===");
    var customers = await service.GetAllAsync();
    foreach (var c in customers)
        Console.WriteLine($"{c.Id}: {c.Name} (IsDeleted={c.IsDeleted})");

    Console.WriteLine("\nSoft-deleting Customer Id=2...");
    await service.SoftDeleteAsync(2);

    Console.WriteLine("\n=== Default Query (After Soft Delete) ===");
    customers = await service.GetAllAsync();
    foreach (var c in customers)
        Console.WriteLine($"{c.Id}: {c.Name} (IsDeleted={c.IsDeleted})");

    Console.WriteLine("\n=== With IgnoreQueryFilters ===");
    customers = await service.GetAllWithDeletedAsync();
    foreach (var c in customers)
        Console.WriteLine($"{c.Id}: {c.Name} (IsDeleted={c.IsDeleted})");
}
