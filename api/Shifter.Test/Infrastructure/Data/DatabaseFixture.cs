using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shifter.Application.Interfaces.Tenant;
using Shifter.Infrastructure.Data;
using Shifter.Infrastructure.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Shifter.Test.Infrastructure.Data;

public class DatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18").Build();

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        AuditLogging.ConfigureAuditLogging();
        await using var context = CreateContext(Guid.NewGuid());
        await context.Database.MigrateAsync();
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    public ShifterDbContext CreateContext(Guid tenantId)
    {
        var tenant = Substitute.For<ITenantService>();
        tenant.GetCompanyId().Returns(tenantId);

        var options = new DbContextOptionsBuilder<ShifterDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .Options;

        return new ShifterDbContext(options, tenant);
    }
}

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>;
