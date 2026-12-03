using FluentAssertions;
using Shifter.Test.Helpers;
using Shifter.Test.Infrastructure.Data;

namespace Shifter.Test.Application.Services.Auth;

[Collection("Database")]
public class EmailConfirmationTests(DatabaseFixture db) : AuthServiceIntegrationTests(db)
{
    [Fact]
    public async Task ConfirmEmail_WithWrongToken_Fails()
    {
        var reg = await RegisterAsync(TestData.NewEmail(), TestData.NewAbn());

        (await ConfirmEmailAsync(reg.UserId, "not-a-real-token")).Succeeded.Should().BeFalse();
    }

    [Fact]
    public async Task ConfirmEmail_ForUnknownUser_Fails()
    {
        (await Register(a => a.ConfirmEmailAsync(Guid.NewGuid(), "x"))).Succeeded.Should().BeFalse();
    }
}
