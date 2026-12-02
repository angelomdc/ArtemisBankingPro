using ABP.Application.DTOs.Users;
using ABP.Application.Features.Users.Commands;
using Xunit;

namespace ABP.UnitTests.Validators;

public class CreateUserValidatorTests
{
    private readonly CreateUserCommandValidator
        _validator = new();

    private static CreateUserDto CreateValidUser()
    {
        return new CreateUserDto
        {
            FirstName = "Test",
            LastName = "User",
            Identification = "00100000999",
            Email = "test@abp.test",
            UserName = "testuser",
            Password = "Example@2026!",
            ConfirmPassword = "Example@2026!",
            Role = "Cliente",
            InitialBalance = 5000
        };
    }

    [Fact]
    public void ValidUser_ShouldPass()
    {
        var command = new CreateUserCommand(
            CreateValidUser(), "admin-id");

        Assert.True(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void NegativeBalance_ShouldFail()
    {
        var user = CreateValidUser();
        user.InitialBalance = -100;

        var command = new CreateUserCommand(
            user, "admin-id");

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void InvalidEmail_ShouldFail()
    {
        var user = CreateValidUser();
        user.Email = "invalid-email";

        var command = new CreateUserCommand(
            user, "admin-id");

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void DifferentPasswords_ShouldFail()
    {
        var user = CreateValidUser();
        user.ConfirmPassword = "Different@2026!";

        var command = new CreateUserCommand(
            user, "admin-id");

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void CommerceWithoutCommerceId_ShouldFail()
    {
        var user = CreateValidUser();
        user.Role = "Comercio";
        user.CommerceId = null;

        var command = new CreateUserCommand(
            user, "admin-id");

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void InvalidRole_ShouldFail()
    {
        var user = CreateValidUser();
        user.Role = "InvalidRole";

        var command = new CreateUserCommand(
            user, "admin-id");

        Assert.False(_validator.Validate(command).IsValid);
    }
}
