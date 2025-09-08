using EfCoreStudents.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var connectionString = config.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlite(connectionString)
    .Options;

try
{
    using var context = new AppDbContext(options);

    await context.Database.MigrateAsync();
    Console.WriteLine("DB created.");

    var insertedNames = await DataSeeder.SeedStudentsAsync(context);
    if (insertedNames.Count > 0)
    {
        Console.WriteLine($"Inserted students: {string.Join(", ", insertedNames)}");
    }

    var total = await context.Students.AsNoTracking().CountAsync();
    Console.WriteLine($"Total students: {total}");
}
catch (DbUpdateException dbEx)
{
    Console.Error.WriteLine($"Database update error: {dbEx.Message}");
}
catch (InvalidOperationException invEx)
{
    Console.Error.WriteLine($"Invalid operation: {invEx.Message}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Unexpected error: {ex.Message}");
}
