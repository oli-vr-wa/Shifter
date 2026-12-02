using FluentAssertions;
using Shifter.Test.Helpers;
using Shifter.Test.Infrastructure.Data;

namespace Shifter.Test.Application.Services.Auth;

public class CurrentUserTests(DatabaseFixture db) : AuthServiceIntegrationTests(db)
{
    [Fact]
    public async Task GetCurrentUser_AsOwnTenant_ReturnsProfile()
    {
        var reg = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());

        var me = await AuthAs(reg.CompanyId, reg.UserId, a => a.GetCurrentUserAsync());

        me.Should().NotBeNull();
        me!.Email.Should().Be(reg.Email);   // adjust to UserResponse's property names
    }

    [Fact]
    public async Task GetCurrentUser_ForAnotherTenantsUser_ReturnsNull()
    {
        // Likely red today: User isn't tenant-filtered, and EmployeeProfile! will NRE once its row is filtered out.
        var reg = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());
        AsTenant(Guid.NewGuid(), reg.UserId);

        (await Auth(a => a.GetCurrentUserAsync())).Should().BeNull();
    }

    [Fact]
    public async Task GetCurrentUser_WhenAnonymous_ReturnsNull()
    {
        var reg = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());

        AsTenant(reg.CompanyId, Guid.NewGuid()); // Valid company, unknown user
        (await Auth(a => a.GetCurrentUserAsync())).Should().BeNull();
    }
}
