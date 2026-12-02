using ABP.Application.Features.Account.Commands;
using Xunit;

namespace ABP.UnitTests.Validators;

public class LoginValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    [Fact]
    public void ValidCredentials_ShouldPassValidation()
    {
        var command = new LoginCommand(
            "testuser", "Example@2026!");

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("", "Example@2026!")]
    [InlineData("testuser", "")]
    [InlineData("", "")]
    [InlineData(" ", "Example@2026!")]
    public void InvalidCredentials_ShouldFailValidation(
        string username, string password)
    {
        var command = new LoginCommand(
            username, password);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
    }
}
