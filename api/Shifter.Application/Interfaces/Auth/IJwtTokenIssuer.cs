using Shifter.Core.Entities.Identity;

namespace Shifter.Application.Interfaces.Auth;

public interface IJwtTokenIssuer
{
    /// <summary>
    /// Generates a multi-factor authentication (MFA) token for the specified user.
    /// </summary>
    /// <param name="user">The user for whom to generate the MFA token.</param>
    /// <returns>The generated MFA token.</returns>
    string GenerateMfaToken(User user);

    /// <summary>
    /// Verifies the multi-factor authentication (MFA) code for the specified user and generates a JWT token if the verification is successful.
    /// </summary>
    /// <param name="userIdStr">The ID of the user as a string.</param>
    /// <param name="code">The MFA code to verify.</param>
    /// <returns>The generated JWT token if the verification is successful, otherwise null.</returns>
    Task<string?> VerifyMfaAndGenerateTokenAsync(string userIdStr, string code);
}
