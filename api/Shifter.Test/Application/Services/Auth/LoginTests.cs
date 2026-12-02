using FluentAssertions;
using Shifter.Application.DTOs.Identity;
using Shifter.Test.Helpers;
using Shifter.Test.Infrastructure.Data;

namespace Shifter.Test.Application.Services.Auth;

[Collection("Database")]
public class LoginTests(DatabaseFixture db) : AuthServiceIntegrationTests(db)
{
    [Fact]
    public async Task Login_WithCorrectPassword_ConfirmedEmail_RequiresMfaSetup()
    {
        var reg = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());
        var confirmResult = await ConfirmEmailAsync(reg.UserId, reg.Token);

        var result = await Auth(a => a.LoginAsync(reg.Email, Password));

        result.Outcome.Should().Be(LoginOutcome.MfaRequired);
        result.SetupRequired.Should().BeTrue();
        result.MfaToken.Should().NotBeNullOrEmpty();
        result.ManualEntryKey.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_WithUnconfirmedEmail_IssuesNoTokenOrKey()
    {
        var reg = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());

        var result = await Auth(a => a.LoginAsync(reg.Email, Password));

        result.Outcome.Should().Be(LoginOutcome.EmailNotConfirmed);
        result.MfaToken.Should().BeNull();
        result.ManualEntryKey.Should().BeNull();
        result.QrCodeUri.Should().BeNull();
    }

    [Fact]
    public async Task Login_WithWrongPasswordOrUnknownEmail_IsInvalidCredentials()
    {
        var reg = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());
        await ConfirmEmailAsync(reg.UserId, reg.Token);

        (await Auth(a => a.LoginAsync(reg.Email, "Wrong!Passw0rd"))).Outcome.Should().Be(LoginOutcome.InvalidCredentials);
        (await Auth(a => a.LoginAsync("nobody@test.local", Password))).Outcome.Should().Be(LoginOutcome.InvalidCredentials);
    }

    [Fact]
    public async Task Login_AfterRepeatedFailures_LocksOut_EvenWithCorrectPassword()
    {
        var reg = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());
        await ConfirmEmailAsync(reg.UserId, reg.Token);

        for (var i = 0; i < 5; i++)
        {
            (await Auth(a => a.LoginAsync(reg.Email, "Wrong!Passw0rd"))).Outcome.Should().Be(LoginOutcome.InvalidCredentials);
        }

        (await Auth(a => a.LoginAsync(reg.Email, Password))).Outcome.Should().Be(LoginOutcome.LockedOut);
    }

    [Fact]
    public async Task Login_WithMfaAlreadyEnabled_DoesNotExposeTheKey()
    {
        var reg = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());
        await ConfirmEmailAsync(reg.UserId, reg.Token);

        var firstLoginResult = await Auth(a => a.LoginAsync(reg.Email, Password));
        (await AuthAs(reg.CompanyId, reg.UserId, a => 
            a.VerifyMfaAndGenerateTokenAsync(reg.UserId.ToString(), TotpGenerator.Totp(firstLoginResult.ManualEntryKey!)))).Should().NotBeNull();

        var result = await Auth(a => a.LoginAsync(reg.Email, Password));

        result.SetupRequired.Should().BeFalse();
        result.ManualEntryKey.Should().BeNull();
        result.QrCodeUri.Should().BeNull();
    }
}
