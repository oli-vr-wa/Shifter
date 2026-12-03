using Microsoft.AspNetCore.Identity;
using Shifter.Application.DTOs.Identity;

namespace Shifter.Application.Interfaces.Auth;

public interface IRegistrationService
{
    /// <summary>
    /// Registers a new user with the provided registration request and returns the result of the registration process.
    /// </summary>
    /// <param name="request">The registration request containing user details.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The result of the registration process.</returns>
    Task<IdentityResult> RegisterAsync(RegisterRequest request, CancellationToken ct = default);

    /// <summary>
    /// Confirms the email of a user with the specified user ID and token, returning the result of the confirmation process.
    /// </summary>
    /// <param name="userId">The ID of the user whose email is to be confirmed.</param>
    /// <param name="token">The email confirmation token.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The result of the email confirmation process.</returns>
    Task<IdentityResult> ConfirmEmailAsync(Guid userId, string token, CancellationToken ct = default);
}
