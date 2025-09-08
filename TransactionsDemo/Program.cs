using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TransactionsDemo.Data;
using TransactionsDemo.Services;

// Build configuration
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var services = new ServiceCollection();
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(config.GetConnectionString("DefaultConnection")));
services.AddScoped<OrderService>();

var provider = services.BuildServiceProvider();

// Apply migrations
using (var scope = provider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Run test scenario
using (var scope = provider.CreateScope())
{
    var orderService = scope.ServiceProvider.GetRequiredService<OrderService>();

    Console.WriteLine("Attempting to buy 2 Laptops (stock = 1)...");
    await orderService.PlaceOrderAsync(customerId: 1, productId: 1, qty: 2);
}
