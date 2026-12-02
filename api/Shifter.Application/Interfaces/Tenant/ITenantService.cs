
namespace Shifter.Application.Interfaces.Tenant;

public interface ITenantService
{
    /// <summary>
    /// Gets the company ID of the currently authenticated user.
    /// </summary>
    /// <returns>GUID representing the company ID</returns>
    Guid GetCompanyId();

    /// <summary>
    /// Gets the user ID of the currently authenticated user.
    /// </summary>
    /// <returns>GUID representing the user ID</returns>
    Guid GetCurrentUserId();

    /// <summary>
    /// Sets the company ID to be used for the current context. 
    /// This is useful for scenarios where you want to override the default company ID resolution, 
    /// such as during new users registration, testing or when impersonating another user.
    /// </summary>
    /// <param name="companyId">The company ID to set for the current context.</param>
    void UseCompanyId(Guid companyId);
}

