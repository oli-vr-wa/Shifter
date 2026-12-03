using Shifter.Application.DTOs.Identity;

namespace Shifter.Application.Interfaces.Auth;

public interface IAuthService
{        
    /// <summary>
    /// Attempts to log in a user with the provided email and password, returning a LoginResult indicating the outcome of the login attempt. 
    /// </summary>
    /// <param name="email">The email of the user attempting to log in.</param>
    /// <param name="password">The password of the user attempting to log in.</param>
    /// <returns>A LoginResult indicating the outcome of the login attempt.</returns>
    Task<LoginResult> LoginAsync(string email, string password);

    /// <summary>
    /// Retrieves the user response DTO (Data Transfer Object) containing user information such as ID, first name, last name, and email.
    /// </summary>
    /// <param name="userId">The ID of the user for whom to retrieve the information.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The user response DTO.</returns>
    Task<UserResponse?> GetCurrentUserAsync(CancellationToken ct = default);
}
