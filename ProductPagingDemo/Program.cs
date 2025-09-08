using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductPagingDemo.Data;
using ProductPagingDemo.Services;

class Program
{
    static async Task Main(string[] args)
    {
        // Load config
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        // Setup DI
        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(config.GetConnectionString("DefaultConnection")));
        services.AddScoped<ProductService>();

        var provider = services.BuildServiceProvider();

        // Ensure DB created and migrated
        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
             db.Database.Migrate();
        }

        var service = provider.GetRequiredService<ProductService>();

        int pageSize = 3;
        int totalPages = 4; // since 10 products, 4 pages of 3 each

        for (int page = 1; page <= totalPages; page++)
        {
            var products = await service.GetPagedProductsAsync(page, pageSize);

            Console.WriteLine($"Page {page}:");
            foreach (var p in products)
            {
                Console.WriteLine($"- {p.Name} ({p.Price})");
            }
            Console.WriteLine();
        }
    }
}
