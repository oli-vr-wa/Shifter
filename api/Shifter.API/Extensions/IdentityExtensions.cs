using Microsoft.AspNetCore.Identity;
using Shifter.Core.Entities.Identity;
using Shifter.Infrastructure.Data;

namespace Shifter.API.Extensions;

public static class IdentityExtensions
{
    public static IServiceCollection AddShifterIdentity(this IServiceCollection services)
    {
        services.AddIdentity<User, IdentityRole<Guid>>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 10;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ShifterDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }
}
