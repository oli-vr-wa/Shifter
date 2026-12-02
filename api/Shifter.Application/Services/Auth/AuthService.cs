using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Shifter.Application.DTOs.Identity;
using Shifter.Application.Interfaces.Auth;
using Shifter.Application.Interfaces.Repositories.CompanyRepos;
using Shifter.Application.Interfaces.Repositories.Core;
using Shifter.Application.Interfaces.Repositories.HumanResources;
using Shifter.Application.Interfaces.Repositories.Identity;
using Shifter.Application.Interfaces.Repositories.Tenant;
using Shifter.Application.Interfaces.Services.Emails;
using Shifter.Application.Interfaces.Tenant;
using Shifter.Application.Interfaces.Tenant.Handlers;
using Shifter.Core.Entities.HumanResources;
using Shifter.Core.Entities.Identity;
using Shifter.Core.Entities.Tenant;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Shifter.Application.Services.Auth;

public class AuthService(
    UserManager<User> userManager, 
    IConfiguration configuration,
    ITenantService tenantService,
    IUserRepository userRepository,
    ICompanyRepository companyRepository,
    IEmployeeRepository employeeRepository,
    ICompanyHandler companyHandler,
    IEmailService emailService,
    IUnitOfWork unitOfWork) : IAuthService
{
    private readonly UserManager<User> _userManager = userManager;
    private readonly IConfiguration _configuration = configuration;
    private readonly ITenantService _tenantService = tenantService;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ICompanyRepository _companyRepository = companyRepository;
    private readonly IEmployeeRepository _employeeRepository = employeeRepository;
    private readonly ICompanyHandler _companyHandler = companyHandler;
    private readonly IEmailService _emailService = emailService; 
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    /// <inheritdoc />
    public async Task<IdentityResult> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        using var transaction = await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            if (request.Password != request.ConfirmPassword) throw new ArgumentException("Passwords do not match.");
            
            // Create Company
            var company = new Company
            {
                Name = request.CompanyName,
                Abn = _companyHandler.FormatAbn(request.CompanyAbn)
            };
            _companyRepository.Add(company);
            await _unitOfWork.CommitAsync();
            _tenantService.UseCompanyId(company.Id); // Set the company ID for the current context

            // Create the UserProfile for the user
            var userProfile = new UserProfile
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                CompanyId = company.Id
            };

            // Create User
            var user = new User
            {
                Id = Guid.CreateVersion7(),
                Email = request.Email,
                UserName = request.Email,                
                Role = Role.CompanyOwner,
                CompanyId = company.Id,
                EmployeeProfile = userProfile
            };            

            var result = await _userManager.CreateAsync(user, request.Password);            
            if (!result.Succeeded) return result;

            // Create Employee record for the user
            var employee = new Employee
            {
                UserId = user.Id,
                CompanyId = company.Id,
                EmploymentStartDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
            };
            _employeeRepository.Add(employee);
            await _unitOfWork.CommitAsync(ct);

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token); // Encode the token to make it URL-safe
            var confirmationLink = $"https://localhost:5173/confirm-email?userId={user.Id}&token={encodedToken}";

            Console.WriteLine($"User Id: {user.Id}");
            Console.WriteLine($"Email confirmation token for {user.Email}: {token}");

            string subject = "Confirm your Shifter Account";
            string body = $"Welcome to Shifter! Please confirm your account by clicking the following link: <a href='{confirmationLink}'>Confirm Account</a>";

            await _emailService.SendAsync(user.Email, subject, body);

            await transaction.CommitAsync(ct);
            return IdentityResult.Success;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            throw new InvalidOperationException("An error occurred during registration.", ex);
        }
    }

    /// <inheritdoc />
    public async Task<IdentityResult> ConfirmEmailAsync(Guid userId, string token, CancellationToken ct = default)
    {
        var invalid = IdentityResult.Failed(new IdentityError { Description = "Invalid or expired confirmation link." });

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return invalid;

        var cleanToken = token.Replace(" ", "+");
        var result = await _userManager.ConfirmEmailAsync(user, cleanToken);

        return result.Succeeded ? result : invalid;
    }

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

        return new(LoginOutcome.MfaRequired, GenerateMfaToken(user), !twoFactorEnabled, key, qr);
    }

    /// <inheritdoc />
    public async Task<User?> ValidateUserAsync(string email, string password)
    {
        var user = await _userRepository.GetUserByEmailForAuthAsync(email);
        if (user == null) return null;

        var result = await _userManager.CheckPasswordAsync(user, password);
        return result ? user : null;
    }

    /// <inheritdoc />
    public async Task<string?> VerifyMfaAndGenerateTokenAsync(string userIdStr, string code)
    {
        var currentUserId = _tenantService.GetCurrentUserId();  // Ensure the current user is verified

        var user = await _userManager.FindByIdAsync(userIdStr);
        if (user == null || user.Id != currentUserId) return null;
        
        var isValid = await _userManager.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, code);

        if (!isValid) return null;

        // If the Two factor is not enabled, enable it now
        if (!await _userManager.GetTwoFactorEnabledAsync(user))
        {
            await _userManager.SetTwoFactorEnabledAsync(user, true);
        }

        // Generate and return the final JWT token
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim("CompanyId", user.CompanyId.ToString()),
            new Claim("stage", "fully_authenticated")
        };

        return CreateToken(claims, DateTime.UtcNow.AddDays(1));
    }

    /// <inheritdoc />
    public string GenerateMfaToken(User user)
    {
        var claims = new[]
        {
            new Claim("CompanyId", user.CompanyId.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("stage", "mfa_verification")
        };

        return CreateToken(claims, DateTime.UtcNow.AddMinutes(5));
    }

    /// <inheritdoc />
    public async Task<bool> IsTwoFactorEnabledAsync(User user)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));
        return await _userManager.GetTwoFactorEnabledAsync(user);
    }

    /// <inheritdoc />
    public async Task<string?> GetAuthenticatorKeyAsync(User user, bool isTwoFactorEnabled)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));

        // Only get a new authenticator key if two-factor authentication is not enabled. If it is enabled, return the existing key.
        if (!isTwoFactorEnabled) 
            await _userManager.ResetAuthenticatorKeyAsync(user);
        var unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
        return unformattedKey;
    }

    /// <inheritdoc />
    public string? GenerateQrCodeUri(User user, string? unformattedKey)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));

        var encodedEmail = Uri.EscapeDataString(user.Email!);
        return $"otpauth://totp/Shifter:{encodedEmail}?secret={unformattedKey}&issuer=Shifter";
    }

    /// <inheritdoc />
    public CookieOptions ConfigureCookieOptions()
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(1)
        };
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
    /// Creates a JWT token with the specified claims and expiration time.
    /// </summary>
    /// <param name="claims">The claims to include in the token.</param>
    /// <param name="expires">The expiration time of the token.</param>
    /// <returns>The generated JWT token as a string.</returns>
    private string CreateToken(Claim[] claims, DateTime expires)
    {
        var secretKey = _configuration["Jwt:Secret"];

        if (string.IsNullOrEmpty(secretKey) || secretKey.Length < 32) throw new InvalidOperationException("JWT secret is missing or too short. Check your configuration.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }    
}
