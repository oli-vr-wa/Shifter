using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shifter.Application.Interfaces.Auth;
using Shifter.Application.Services.Auth;

namespace Shifter.Infrastructure.Auth;

public static class JwtServiceCollectionExtensions
{
    public static IServiceCollection AddShifterJwt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection("Jwt"))
            .Validate(o => o.Secret.Length >= 32, "Jwt:Secret must be at least 32 characters")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer) && !string.IsNullOrWhiteSpace(o.Audience),
                      "Jwt:Issuer and Jwt:Audience are required")
            .ValidateOnStart();

        services.AddSingleton<IJwtTokenIssuer, JwtTokenIssuer>();
        return services;
    }
}
