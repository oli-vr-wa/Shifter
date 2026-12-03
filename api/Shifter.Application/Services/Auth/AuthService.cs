using Microsoft.AspNetCore.Identity;
using Shifter.Application.DTOs.Identity;
using Shifter.Application.Interfaces.Auth;
using Shifter.Application.Interfaces.Repositories.Identity;
using Shifter.Application.Interfaces.Tenant;
using Shifter.Core.Entities.Identity;

namespace Shifter.Application.Services.Auth;

public class AuthService(
    UserManager<User> userManager, 
    ITenantService tenantService,
    IUserRepository userRepository,
    IJwtTokenIssuer jwtTokenIssuer) : IAuthService
{
    private readonly UserManager<User> _userManager = userManager;
    private readonly ITenantService _tenantService = tenantService;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IJwtTokenIssuer _jwtTokenIssuer = jwtTokenIssuer;
      

    /// <inheritdoc />
    public async Task<LoginResult> LoginAsync(string email, string password)
    {
        var user = await _userRepository.GetUserByEmailForAuthAsync(email);
        if (user is null) return new LoginResult(LoginOutcome.InvalidCredentials);

        if (await _userManager.IsLockedOutAsync(user)) 
            return new LoginResult(LoginOutcome.LockedOut);

        if (!await _userManager.CheckPasswordAsync(user, password))
        {
            await _userManager.AccessFailedAsync(user);  // Increment access failed count
            return new LoginResult(LoginOutcome.InvalidCredentials);
        }
        await _userManager.ResetAccessFailedCountAsync(user); // Reset access failed count on successful login

        if (!user.EmailConfirmed)
            return new LoginResult(LoginOutcome.EmailNotConfirmed);

        var twoFactorEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
        string? key = null, qr = null;
        if (!twoFactorEnabled)
        {
            await _userManager.ResetAuthenticatorKeyAsync(user);
            key = await _userManager.GetAuthenticatorKeyAsync(user);
            qr = GenerateQrCodeUri(user, key);
        }

        return new(LoginOutcome.MfaRequired, _jwtTokenIssuer.GenerateMfaToken(user), !twoFactorEnabled, key, qr);
    }
    
    /// <inheritdoc />
    public async Task<UserResponse?> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var userId = _tenantService.GetCurrentUserId();
        var companyId = _tenantService.GetCompanyId();
        if (userId == Guid.Empty || companyId == Guid.Empty) return null;

        var user = await _userRepository.GetUserByIdAndCompanyIdAsync(userId, companyId, ct);
        if (user?.EmployeeProfile is not { } profile) return null;

        return new UserResponse(
            user.Id,
            profile.FirstName,
            profile.LastName,
            user.Email!
        );
    }


    /// <summary>
    /// Generates a QR code URI for the specified user and unformatted key, which can be used for setting up multi-factor authentication (MFA) in an authenticator app.
    /// </summary>
    /// <param name="user">The user for whom to generate the QR code URI.</param>
    /// <param name="unformattedKey">The unformatted key to use for generating the QR code URI.</param>
    /// <returns>The generated QR code URI if successful, otherwise null.</returns>
    private string? GenerateQrCodeUri(User user, string? unformattedKey)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));

        var encodedEmail = Uri.EscapeDataString(user.Email!);
        return $"otpauth://totp/Shifter:{encodedEmail}?secret={unformattedKey}&issuer=Shifter";
    }    
}
