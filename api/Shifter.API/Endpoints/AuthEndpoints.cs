using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Shifter.Application.DTOs.Identity;
using Shifter.Application.Interfaces.Auth;
using System.Security.Claims;

namespace Shifter.API.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/auth");

        group.MapPost("/register", RegisterAsync).AllowAnonymous();
        group.MapGet("/verify-email", ConfirmEmailAsync).AllowAnonymous();
        group.MapPost("/login", LoginAsync).AllowAnonymous();
        group.MapPost("/verify-2fa", VerifyMfaAsync).RequireAuthorization("MfaPendingOnly");
        group.MapGet("/me", GetCurrentUserAsync);
        group.MapPost("/logout", Logout);
    }

    private static async Task<IResult> RegisterAsync([FromBody] Application.DTOs.Identity.RegisterRequest request, IRegistrationService registrationService, CancellationToken ct)
    {
        var result = await registrationService.RegisterAsync(request, ct);
        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }
        return Results.Ok("User registered successfully. Please check your email to confirm your account.");
    }

    private static async Task<IResult> ConfirmEmailAsync([FromQuery] Guid userId, [FromQuery] string token, IRegistrationService registrationService, CancellationToken ct)
    {
        var result = await registrationService.ConfirmEmailAsync(userId, token, ct);
        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }
        return Results.Ok("Email confirmed successfully.");
    }

    private static async Task<IResult> LoginAsync([FromBody] LoginRequest request, IAuthService authService, HttpContext context)
    {
        context.Response.Cookies.Delete("accessToken"); // Clear any existing token

        var result = await authService.LoginAsync(request.Email, request.Password);

        return result.Outcome switch
        {
            LoginOutcome.MfaRequired => Results.Ok(new
            {
                RequiresMfa = true,
                result.MfaToken,
                result.SetupRequired,
                result.ManualEntryKey,
                result.QrCodeUri
            }),
            LoginOutcome.EmailNotConfirmed => Results.Json(new { isEmailConfirmed = false }, statusCode: StatusCodes.Status403Forbidden),
            LoginOutcome.LockedOut => Results.StatusCode(StatusCodes.Status429TooManyRequests),
            _ => Results.Unauthorized()
        };
    }

    private static async Task<IResult> VerifyMfaAsync([FromBody] MfaRequest request, ClaimsPrincipal userPrincipal, IJwtTokenIssuer tokenIssuer, IAuthService authService, HttpContext context)
    {
        // Ensure the token being used is an MFA challenge token and not a final JWT token
        var stage = userPrincipal.FindFirst("stage")?.Value;
        if (stage != "mfa_verification") return Results.BadRequest("Invalid token stage.");

        // Extract the user ID from the claims
        var userIdStr = userPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdStr)) return Results.Unauthorized();

        var finalToken = await tokenIssuer.VerifyMfaAndGenerateTokenAsync(userIdStr, request.Code);
        if (finalToken == null) return Results.BadRequest("Invalid 2FA code.");

        context.Response.Cookies.Append("accessToken", finalToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(1)
        });

        var user = await authService.GetCurrentUserAsync();

        return Results.Ok(user);
    }

    private static async Task<IResult> GetCurrentUserAsync(ClaimsPrincipal userPrincipal, IAuthService authService, CancellationToken ct)
    {
        var user = await authService.GetCurrentUserAsync(ct);
        return user is null ? Results.Unauthorized() : Results.Ok(user);
    }

    private static IResult Logout(HttpContext context)
    {
        // Clear the authentication cookie
        context.Response.Cookies.Delete("accessToken");
        return Results.Ok("Logged out successfully.");
    }
}
