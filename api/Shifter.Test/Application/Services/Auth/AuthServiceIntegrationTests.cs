using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shifter.Application.DTOs.Identity;
using Shifter.Application.Interfaces.Auth;
using Shifter.Application.Interfaces.Services.Emails;
using Shifter.Core.Entities.Identity;
using Shifter.Infrastructure.Data;
using Shifter.Test.Fixtures;
using Shifter.Test.Infrastructure.Data;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace Shifter.Test.Application.Services.Auth;

/// <summary>
/// Provides shared infrastructure and helpers for authentication service integration tests.    
/// This abstract base class is implemented by RegisterTests, ConfirmEmailTests, LoginTests, and CurrentUserTests to facilitate testing of the authentication service.
/// </summary>
/// <remarks>Uses the database collection fixture and captures confirmation emails for user registration and email
/// confirmation test scenarios.</remarks>
[Collection("Database")]
public abstract class AuthServiceIntegrationTests : IntegrationTestBase
{
    protected const string Password = "Str0ngPassw0rd!";
    
    protected readonly IEmailService _email = Substitute.For<IEmailService>();
    protected readonly ConcurrentDictionary<string, string> _emailBodies = new();

    public AuthServiceIntegrationTests(DatabaseFixture db) : base(db)
    {
        // Capture email bodies sent during tests so we can have access to the confirm email link for validation.
        _email.When(e => e.SendAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>()))
            .Do(ci => _emailBodies[ci.ArgAt<string>(0)] = ci.ArgAt<string>(2));
    }

    protected override void ConfigureTestServices(IServiceCollection services) => services.AddSingleton(_email);

    // --- Helpers ---    
    // Anonumous requests (register. comfirm email, login) are made in a scope with no user or tenant set.
    protected Task<T> Auth<T>(Func<IAuthService, Task<T>> call) => RunAnonymously(sp => call(sp.GetRequiredService<IAuthService>()));
    protected Task<T> AuthAs<T>(Guid companyId, Guid userId, Func<IAuthService, Task<T>> call) => RunAs(companyId, userId, sp => call(sp.GetRequiredService<IAuthService>()));
    protected Task<T> Register<T>(Func<IRegistrationService, Task<T>> call) => RunAnonymously(sp => call(sp.GetRequiredService<IRegistrationService>()));
    protected Task<T> Jwt<T>(Guid companyId, Guid userId, Func<IJwtTokenIssuer, Task<T>> call) => RunAs(companyId, userId, sp => call(sp.GetRequiredService<IJwtTokenIssuer>()));
    protected Task<T> Db<T>(Func<ShifterDbContext, Task<T>> query) => RunAnonymously(sp => query(sp.GetRequiredService<ShifterDbContext>()));
    protected Task<T> Users<T>(Func<UserManager<User>, Task<T>> query) => RunAnonymously(sp => query(sp.GetRequiredService<UserManager<User>>()));
    protected static string Describe(IdentityResult r) => string.Join(", ", r.Errors.Select(e => e.Description));

    protected static RegisterRequest MakeRequest(string email, string companyName, string abn, string password = Password) => new(    
        FirstName: "Test",
        LastName: "User",
        Email: email,
        Password: password,
        ConfirmPassword: password,
        CompanyName: companyName,
        CompanyAbn: abn
    );

    /// <summary>
    /// Extracts the user ID and confirmation token from the confirmation email body for a given email address.
    /// </summary>
    /// <param name="email">The email address of the user.</param>
    /// <returns>A tuple containing the user ID and confirmation token.</returns>
    protected (Guid UserId, string Token) ConfirmationLinkFor(string email)
    {
        _emailBodies.TryGetValue(email, out var body).Should().BeTrue("a confirmation email should have been sent to the user");
        
        var match = Regex.Match(body!, @"userId=(?<id>[0-9a-fA-F-]+)&token=(?<token>[^'""]+)");
        match.Success.Should().BeTrue("the confirmation email should contain the confirmation link");

        return (Guid.Parse(match.Groups["id"].Value), Uri.UnescapeDataString(match.Groups["token"].Value));
    }


    protected async Task<(Guid UserId, Guid CompanyId, string Email, string Token)> RegisterAsync(string email, string abn)
    {

        var result = await Register(a => a.RegisterAsync(MakeRequest(email, $"Co-{Guid.NewGuid():N}", abn)));
        result.Succeeded.Should().BeTrue(Describe(result));

        // Extract the user ID and confirmation token from the confirmation email
        var (linkUserId, token) = ConfirmationLinkFor(email);

        using var read = Scope();
        var user = await Db(ctx => ctx.Users.IgnoreQueryFilters().AsNoTracking().SingleAsync(u => u.Email == email));
        linkUserId.Should().Be(user.Id, "the link must point at the user just created");                   

        return (user.Id, user.CompanyId, email, token);
    }

    /// <summary>
    /// Confirms the email for a given user ID and token. This method is used to simulate the email confirmation process in tests.
    /// </summary>
    /// <param name="userId">The ID of the user whose email is to be confirmed.</param>
    /// <param name="token">The confirmation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    protected async Task<IdentityResult> ConfirmEmailAsync(Guid userId, string token)
    {
        var result = await Register(a => a.ConfirmEmailAsync(userId, token));
        return result;
    }    
}
