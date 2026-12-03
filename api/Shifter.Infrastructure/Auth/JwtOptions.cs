using System;
using System.Collections.Generic;
using System.Text;

namespace Shifter.Infrastructure.Auth;

public sealed class JwtOptions
{
    public required string Secret { get; init; }
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public TimeSpan AccessTokenLifetime { get; init; } = TimeSpan.FromDays(1);
}
