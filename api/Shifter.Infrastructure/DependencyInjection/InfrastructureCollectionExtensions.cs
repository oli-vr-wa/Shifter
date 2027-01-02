using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shifter.Infrastructure.Data;
using Shifter.Infrastructure.Data.Interceptors;

namespace Shifter.Infrastructure.DependencyInjection;

public static class InfrastructureCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<LockedEntityInterceptor>();
        services.AddSingleton<HistoryAppendOnlyInterceptor>();

        services.AddDbContext<ShifterDbContext>((sp, options) =>
            options.UseNpgsql(sp.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection"))
                .AddInterceptors(
                    sp.GetRequiredService<LockedEntityInterceptor>(),
                    sp.GetRequiredService<HistoryAppendOnlyInterceptor>()));

        return services;
    }
}
