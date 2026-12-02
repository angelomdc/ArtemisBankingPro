using ABP.Application.Features.Account.Commands;
using Xunit;

namespace ABP.UnitTests.Validators;

public class ResetPasswordValidatorTests
{
    private readonly ResetPasswordCommandValidator
        _validator = new();

    [Fact]
    public void ValidRequest_ShouldPass()
    {
        var command = new ResetPasswordCommand(
            "user-123",
            new string('A', 64),
            "Example@2026!",
            "Example@2026!");

        Assert.True(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void DifferentPasswords_ShouldFail()
    {
        var command = new ResetPasswordCommand(
            "user-123",
            new string('A', 64),
            "Example@2026!",
            "Different@2026!");

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void InvalidToken_ShouldFail()
    {
        var command = new ResetPasswordCommand(
            "user-123",
            "invalid-token",
            "Example@2026!",
            "Example@2026!");

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void MissingUserId_ShouldFail()
    {
        var command = new ResetPasswordCommand(
            "",
            new string('A', 64),
            "Example@2026!",
            "Example@2026!");

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void ShortPassword_ShouldFail()
    {
        var command = new ResetPasswordCommand(
            "user-123",
            new string('A', 64),
            "123",
            "123");

        Assert.False(_validator.Validate(command).IsValid);
    }
}
