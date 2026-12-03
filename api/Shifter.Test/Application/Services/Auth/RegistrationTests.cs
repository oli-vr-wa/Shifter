using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shifter.Test.Helpers;
using Shifter.Test.Infrastructure.Data;

namespace Shifter.Test.Application.Services.Auth;

[Collection("Database")]
public class RegistrationTests(DatabaseFixture db) : AuthServiceIntegrationTests(db)
{
    [Fact]
    public async Task Register_CreatesCompanyProfileAndEmployee_UnderTheSameCompanyId()
    {
        var (UserId, CompanyId, Email, Token) = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());

        (await Db(ctx => ctx.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyId))).Should().BeTrue();
        (await Db(ctx => ctx.EmployeeProfiles.IgnoreQueryFilters().CountAsync(p => p.CompanyId == CompanyId))).Should().Be(1);
        (await Db(ctx => ctx.Employees.IgnoreQueryFilters().Where(e => e.UserId == UserId)
            .Select(e => e.CompanyId).ToListAsync()))
            .Should().ContainSingle().Which.Should().Be(CompanyId);
    }

    [Fact]
    public async Task Register_SendsConfirmationEmail()
    {
        var reg = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());

        await _email.Received(1).SendAsync(reg.Email, Arg.Any<string>(), Arg.Any<string>());
    }

    [Fact]
    public async Task Register_WhenIdentityRejectsPassword_LeavesNoCompanyBehind()
    {
        var companyName = TestData.NewCompanyName();
        var companyAbn = TestData.NewAbn();

        var result = await Register(a => a.RegisterAsync(
            MakeRequest($"{Guid.NewGuid():N}@test.local", companyName, abn: companyAbn, password: "weak")));

        result.Succeeded.Should().BeFalse();

        (await Db(ctx => ctx.Companies.IgnoreQueryFilters().AnyAsync(c => c.Name == companyName)))
            .Should().BeFalse("the company insert must be rolled back when user creation fails");
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_Fails_AndLeavesNoSecondCompany()
    {
        var email = TestData.NewEmail();
        var first = await RegisterAsync(email, TestData.NewAbn());

        var companyName = TestData.NewCompanyName();
        var abn = TestData.NewAbn();

        var result = await Register(a => a.RegisterAsync(MakeRequest(email, companyName, abn)));

        result.Succeeded.Should().BeFalse();
        (await Db(ctx => ctx.Companies.IgnoreQueryFilters().AnyAsync(c => c.Name == companyName))).Should().BeFalse();
        (await Db(ctx => ctx.Companies.IgnoreQueryFilters().AnyAsync(c => c.Abn == abn))).Should().BeFalse();
    }
}
