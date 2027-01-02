using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Shifter.Infrastructure.Data;

/// <summary>
/// Factory class for creating instances of ShifterDbContext at design time used by EF Core tools (Migrations).
/// </summary>
public class ShifterDbContextFactory : IDesignTimeDbContextFactory<ShifterDbContext>
{
    public ShifterDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = config.GetConnectionString("DefaultConnection");

        var options = new DbContextOptionsBuilder<ShifterDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        // Since we don't have access to ITenantService at design time, we can pass null or a mock implementation.
        return new ShifterDbContext(options, null!);
    }
}
