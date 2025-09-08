using Efloading.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Efloading.Data;
using Efloading.Services;
using Microsoft.EntityFrameworkCore;
class Program
{
    static async Task Main(string[] args)
    {
        // Load configuration
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection"))
                   .UseLazyLoadingProxies()); // Enables Lazy Loading

        services.AddScoped<AuthorService>();

        var provider = services.BuildServiceProvider();

        // Ensure DB & migrations
        using (var scope = provider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await context.Database.MigrateAsync();
        }

        // Run services
        var authorService = provider.GetRequiredService<AuthorService>();

        await authorService.EagerLoading();
        await authorService.ExplicitLoading();
        await authorService.LazyLoading();
    }
}
