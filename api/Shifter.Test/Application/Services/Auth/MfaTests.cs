using FluentAssertions;
using Shifter.Test.Helpers;
using Shifter.Test.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;

namespace Shifter.Test.Application.Services.Auth;

public class MfaTests(DatabaseFixture db) : AuthServiceIntegrationTests(db)
{
    [Fact]
    public async Task VerifyMfa_WithValidCode_ReturnsFullyAuthenticatedToken_WithCompanyClaim()
    {
        var (UserId, CompanyId, Email, Token) = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());
        var confirmEmailResult = await ConfirmEmailAsync(UserId, Token);
        var loginResult = await Auth(a => a.LoginAsync(Email, Password));
        loginResult.ManualEntryKey.Should().NotBeNullOrEmpty();

        var jwt = await AuthAs(CompanyId, UserId, a => a.VerifyMfaAndGenerateTokenAsync(UserId.ToString(), TotpGenerator.Totp(loginResult.ManualEntryKey!)));

        jwt.Should().NotBeNull();
        var claims = new JwtSecurityTokenHandler().ReadJwtToken(jwt).Claims.ToList();
        claims.Should().Contain(c => c.Type == "CompanyId" && c.Value == CompanyId.ToString());
        claims.Should().Contain(c => c.Type == "stage" && c.Value == "fully_authenticated");
    }

    [Fact]
    public async Task VerifyMfa_WithWrongCode_ReturnsNull()
    {
        var (UserId, CompanyId, Email, Token) = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());
        var confirmEmailResult = await ConfirmEmailAsync(UserId, Token);
        var loginResult = await Auth(a => a.LoginAsync(Email, Password));
        loginResult.ManualEntryKey.Should().NotBeNullOrEmpty();

        (await AuthAs(CompanyId, UserId, a => a.VerifyMfaAndGenerateTokenAsync(UserId.ToString(), "000000"))).Should().BeNull();
    }

    [Fact]
    public async Task VerifyMfa_WithInvalidUserId_ReturnsNull()
    {
        var (UserId, CompanyId, Email, Token) = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());
        var confirmEmailResult = await ConfirmEmailAsync(UserId, Token);
        var loginResult = await Auth(a => a.LoginAsync(Email, Password));
        loginResult.ManualEntryKey.Should().NotBeNullOrEmpty();
        (await AuthAs(CompanyId, UserId, a => 
            a.VerifyMfaAndGenerateTokenAsync(Guid.NewGuid().ToString(), TotpGenerator.Totp(loginResult.ManualEntryKey!)))).Should().BeNull();
    }

    [Fact]
    public async Task VerifyMfa_WithValidDifferentUserId_ReturnsNull()
    {
        var (UserId, CompanyId, Email, Token) = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());
        var confirmEmailResult = await ConfirmEmailAsync(UserId, Token);

        var (UserId2, CompanyId2, Email2, Token2) = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());
        var confirmEmailResult2 = await ConfirmEmailAsync(UserId2, Token2);
        var loginResult2 = await Auth(a => a.LoginAsync(Email2, Password));
        loginResult2.ManualEntryKey.Should().NotBeNullOrEmpty();

        (await AuthAs(CompanyId, UserId, a =>
            a.VerifyMfaAndGenerateTokenAsync(UserId2.ToString(), TotpGenerator.Totp(loginResult2.ManualEntryKey!)))).Should().BeNull();
    }
}
