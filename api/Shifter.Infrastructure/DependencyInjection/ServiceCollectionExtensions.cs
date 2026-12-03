using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Shifter.Application.Interfaces.Repositories.Core;
using Shifter.Application.Interfaces.Services.Emails;
using Shifter.Infrastructure.Repositories.Core;
using Shifter.Infrastructure.Services;

namespace Shifter.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Shifter services, repositories, and other dependencies into the provided IServiceCollection.
    /// </summary>
    /// <param name="services">The IServiceCollection to add the services to.</param>
    /// <returns>The updated IServiceCollection.</returns>
    public static IServiceCollection AddShifterServices(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(
                typeof(Application.AssemblyReference).Assembly,
                typeof(Shifter.Infrastructure.AssemblyReference).Assembly)
            .AddClasses(classes => classes.Where(type =>
                (type.Name.EndsWith("Service") && type.Name != "EmailService") ||
                type.Name.EndsWith("Repository") ||
                type.Name.EndsWith("Handler") || type.Name.EndsWith("Issuer")))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    /// <summary>
    /// Registers the email services into the provided IServiceCollection.
    /// </summary>
    /// <param name="services">The IServiceCollection to add the email services to.</param>
    /// <returns>The updated IServiceCollection.</returns>
    public static IServiceCollection AddShifterEmailService(this IServiceCollection services)
    {
        services.AddTransient<IEmailService, EmailService>();
        services.AddTransient<IEmailSender<IdentityUser>, IdentityEmailSender>();
        return services;
    }
}
