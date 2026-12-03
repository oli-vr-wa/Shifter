using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shifter.Application.Interfaces.Services.Emails;
using Shifter.Core.Entities.Identity;
using Shifter.Infrastructure.Data;
using Shifter.Infrastructure.DependencyInjection;
using Shifter.Test.Infrastructure.Data;
using System.Security.Claims;

namespace Shifter.Test.Fixtures;

public class TestHttpContextAccessor : IHttpContextAccessor
{
    public HttpContext? HttpContext { get; set; } = new DefaultHttpContext();
}

public abstract class IntegrationTestBase(DatabaseFixture db) : IDisposable
{
    private ServiceProvider? _provider;

    protected TestHttpContextAccessor Http { get; } = new();

    private ServiceProvider Provider => _provider ??= Build();

    /// <summary>
    /// Override to replace services, e.g. services.AddSingleton(myEmailFake)
    /// </summary>
    /// <param name="services">Service collection to configure</param>
    protected virtual void ConfigureTestServices(IServiceCollection services) { }

    protected virtual Guid DefaultTenant => throw new InvalidOperationException("Override DefaultTenant or pass a tenantId.");

    private ServiceProvider Build()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Secret"] = "test-secret-test-secret-test-secret-1234",
            ["Jwt:Issuer"] = "test",
            ["Jwt:Audience"] = "test"
        }).Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(config);
        services.AddDbContext<ShifterDbContext>(options => options.UseNpgsql(db.ConnectionString));

        services.AddIdentity<User, IdentityRole<Guid>>(o =>
        {
            o.Password.RequireDigit = true;
            o.Password.RequireLowercase = true;
            o.Password.RequireUppercase = true;
            o.Password.RequireNonAlphanumeric = true;
            o.Password.RequiredLength = 10;
            o.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ShifterDbContext>()
        .AddDefaultTokenProviders();

        services.AddShifterServices();
        services.AddSingleton<IHttpContextAccessor>(Http);
        services.AddSingleton(Substitute.For<IEmailService>());

        ConfigureTestServices(services);
        return services.BuildServiceProvider();
    }

    protected void AsAnonymous() => Http.HttpContext = new DefaultHttpContext();

    protected void AsTenant(Guid companyId, Guid? userId = null)
    {
        var claims = new List<Claim> { new("CompanyId", companyId.ToString()) };
        if (userId is { } id) claims.Add(new Claim(ClaimTypes.NameIdentifier, id.ToString()));

        Http.HttpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"))
        };
    }

    /// <summary>
    /// Creates a new service scope for resolving services. 
    /// This is useful for testing scenarios where you need to resolve scoped services or perform operations that require a fresh scope.
    /// </summary>
    /// <returns></returns>
    protected IServiceScope Scope() => Provider.CreateScope();

    /// <summary>
    /// Executes the provided action within the context of a specific tenant (companyId).
    /// Then restores the previous HttpContext after the action is completed.
    /// </summary>
    /// <typeparam name="T">The type of the result returned by the action.</typeparam>
    /// <param name="companyId">The ID of the company (tenant) to run the action as.</param>
    /// <param name="action">The action to execute within the context of the specified tenant.</param>
    /// <returns>The result of the action.</returns>
    protected async Task<T> RunAs<T>(Guid companyId, Func<IServiceProvider, Task<T>> action)
    {
        var previousContext = Http.HttpContext;
        AsTenant(companyId);
        try
        {
            using var scope = Scope();
            return await action(scope.ServiceProvider);
        }
        finally
        {
            Http.HttpContext = previousContext;
        }
    }

    /// <summary>
    /// Runs an action within the specified tenant and user context.
    /// </summary>
    /// <remarks>Restores the previous HTTP context after the action completes or throws.</remarks>
    /// <typeparam name="T">The type of result returned by the action.</typeparam>
    /// <param name="companyId">The identifier of the company whose tenant context to use.</param>
    /// <param name="userId">The identifier of the user whose context to use.</param>
    /// <param name="action">The action to execute with the created service-provider scope.</param>
    /// <returns>A task that represents the asynchronous operation and contains the action result.</returns>
    protected async Task<T> RunAs<T>(Guid companyId, Guid userId, Func<IServiceProvider, Task<T>> action)
    {
        var previousContext = Http.HttpContext;
        AsTenant(companyId, userId);
        try
        {
            using var scope = Scope();
            return await action(scope.ServiceProvider);
        }
        finally
        {
            Http.HttpContext = previousContext;
        }
    }

    /// <summary>
    /// Executes the provided action within the context of a specific tenant (companyId) without returning a result.
    /// </summary>
    /// <param name="companyId">The ID of the company (tenant) to run the action as.</param>
    /// <param name="action">The action to execute within the context of the specified tenant.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    protected Task RunAs(Guid companyId, Func<IServiceProvider, Task> action) =>
        RunAs<bool>(companyId, async sp => { await action(sp); return true; });

    /// <summary>
    ///Runs an action anonymously within a new service scope.
    /// </summary>
    /// <remarks>Restores the previous HTTP context after the action completes.</remarks>
    /// <typeparam name="T">The type of the value returned by the action.</typeparam>
    /// <param name="action">The action to execute with the service provider from the current scope.</param>
    /// <returns>A task whose result is the value returned by the action.</returns>
    protected async Task<T> RunAnonymously<T>(Func<IServiceProvider, Task<T>> action)
    {
        var previous = Http.HttpContext;
        AsAnonymous();
        try
        {
            using var scope = Scope();
            return await action(scope.ServiceProvider);
        }
        finally { Http.HttpContext = previous; }
    }

    /// <summary>
    /// Executes an asynchronous operation with a required service and an optional tenant context.
    /// </summary>
    /// <typeparam name="TService">The service type used to execute the operation.</typeparam>
    /// <typeparam name="T">The return type of the asynchronous operation.</typeparam>
    /// <param name="action">The asynchronous operation to execute with the resolved service.</param>
    /// <param name="tenantId">The tenant identifier to use. The default tenant is used when this value is null.</param>
    /// <returns>A task that represents the asynchronous operation and contains the operation result.</returns>
    protected Task<T> Call<TService, T>(Func<TService, Task<T>> action, Guid? tenantId = null) where TService : notnull =>
        RunAs(tenantId ?? DefaultTenant, sp => action(sp.GetRequiredService<TService>()));

    public void Dispose() => _provider?.Dispose();
}
