using Microsoft.AspNetCore.Identity;
using Shifter.Application.DTOs.Identity;
using Shifter.Application.Interfaces.Auth;
using Shifter.Application.Interfaces.Repositories.CompanyRepos;
using Shifter.Application.Interfaces.Repositories.Core;
using Shifter.Application.Interfaces.Repositories.HumanResources;
using Shifter.Application.Interfaces.Repositories.Identity;
using Shifter.Application.Interfaces.Services.Emails;
using Shifter.Application.Interfaces.Tenant;
using Shifter.Application.Interfaces.Tenant.Handlers;
using Shifter.Application.Services.Tenant.Handlers;
using Shifter.Core.Entities.HumanResources;
using Shifter.Core.Entities.Identity;
using Shifter.Core.Entities.Tenant;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shifter.Application.Services.Auth;

public class RegistrationService(
    UserManager<User> userManager,
    ICompanyHandler companyHandler,
    ITenantService tenantService,
    ICompanyRepository companyRepository,
    IEmployeeRepository employeeRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork) : IRegistrationService
{
    private readonly UserManager<User> _userManager = userManager;
    private readonly ICompanyHandler _companyHandler = companyHandler;
    private readonly ITenantService _tenantService = tenantService;
    private readonly ICompanyRepository _companyRepository = companyRepository;
    private readonly IEmployeeRepository _employeeRepository = employeeRepository;
    private readonly IEmailService _emailService = emailService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    /// <inheritdoc />
    public async Task<IdentityResult> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (request.Password != request.ConfirmPassword)
            return IdentityResult.Failed(new IdentityError { Description = "Passwords do not match." });

        var abn = _companyHandler.FormatAbn(request.CompanyAbn);
        if (await _companyRepository.ExistsByAbnAsync(abn))
            return IdentityResult.Failed(new IdentityError { Description = "A company with these details already exists." });

        using var transaction = await _unitOfWork.BeginTransactionAsync(ct);
        User user;
        try
        {
            var company = await CreateCompanyAsync(request, abn, ct);
            _tenantService.UseCompanyId(company.Id); // Set the company ID for the current context

            var (result, createdUser) = await CreateOwnerAsync(request, company.Id, ct);
            if (!result.Succeeded)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return result;
            }
            user = createdUser!;
            await transaction.CommitAsync(ct);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw new InvalidOperationException("An error occurred during registration.", ex);
        }

        await SendConfirmationEmailAsync(user, ct);
        return IdentityResult.Success;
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

    /// <summary>
    /// Creates a company and commits it to persistent storage.
    /// </summary>
    /// <param name="request">The registration request containing the company details.</param>
    /// <param name="abn">The Australian Business Number for the company.</param>
    /// <param name="ct">A cancellation token that can cancel the commit operation.</param>
    /// <returns>The created company.</returns>
    private async Task<Company> CreateCompanyAsync(RegisterRequest request, string abn, CancellationToken ct)
    {
        var company = new Company
        {
            Name = request.CompanyName,
            Abn = abn
        };
        _companyRepository.Add(company);
        await _unitOfWork.CommitAsync(ct);
        return company;
    }

    /// <summary>
    /// Creates the company owner user, employee record, and associated profile.
    /// </summary>
    /// <remarks>Creates the employee record and commits the operation only when user creation
    /// succeeds.</remarks>
    /// <param name="request">Registration details for the company owner.</param>
    /// <param name="companyId">Identifier of the company to associate with the owner.</param>
    /// <param name="ct">Cancellation token for the unit-of-work operation.</param>
    /// <returns>The identity operation result and the created owner user, or <see langword="null" /> when creation fails.</returns>
    private async Task<(IdentityResult, User?)> CreateOwnerAsync(RegisterRequest request, Guid companyId, CancellationToken ct)
    {
        // Create the UserProfile for the user
        var userProfile = new UserProfile
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            CompanyId = companyId
        };

        // Create User
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            Email = request.Email,
            UserName = request.Email,
            Role = Role.CompanyOwner,
            CompanyId = companyId,
            EmployeeProfile = userProfile
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded) return (result, null);

        // Create Employee record for the user
        var employee = new Employee
        {
            UserId = user.Id,
            CompanyId = companyId,
            EmploymentStartDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
        };
        _employeeRepository.Add(employee);
        await _unitOfWork.CommitAsync(ct);

        return (result, user);
    }

    /// <summary>
    /// Generates and sends an account email confirmation link.
    /// </summary>
    /// <param name="user">The user account that requires email confirmation.</param>
    /// <param name="ct">A token used to observe cancellation requests.</param>
    /// <returns>A task that represents the asynchronous email operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="user"/> is <see langword="null"/>.</exception>
    private async Task SendConfirmationEmailAsync(User user, CancellationToken ct)
    {
        if (user == null) throw new ArgumentNullException(nameof(user), "User cannot be null.");

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = Uri.EscapeDataString(token); // Encode the token to make it URL-safe
        var confirmationLink = $"https://localhost:5173/confirm-email?userId={user.Id}&token={encodedToken}";

        Console.WriteLine($"User Id: {user.Id}");
        Console.WriteLine($"Email confirmation token for {user.Email}: {token}");

        string subject = "Confirm your Shifter Account";
        string body = $"Welcome to Shifter! Please confirm your account by clicking the following link: <a href='{confirmationLink}'>Confirm Account</a>";

        await _emailService.SendAsync(user.Email!, subject, body);
    }
}
