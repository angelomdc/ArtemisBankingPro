using ABP.Domain.Entities;
using ABP.Domain.Enums;
using Xunit;

namespace ABP.UnitTests.Domain;

public class AccountTokenTests
{
    [Fact]
    public void NewActivationToken_ShouldBeValid()
    {
        var token = new AccountToken
        {
            Type = TokenType.AccountActivation,
            IsUsed = false,
            ExpiresAt = null
        };

        Assert.True(token.IsValid);
    }

    [Fact]
    public void UsedToken_ShouldBeInvalid()
    {
        var token = new AccountToken
        {
            IsUsed = true,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30)
        };

        Assert.False(token.IsValid);
    }

    [Fact]
    public void ExpiredToken_ShouldBeInvalid()
    {
        var token = new AccountToken
        {
            Type = TokenType.PasswordReset,
            IsUsed = false,
            ExpiresAt = DateTime.UtcNow.AddMinutes(-1)
        };

        Assert.False(token.IsValid);
    }

    [Fact]
    public void ValidPasswordResetToken_ShouldBeValid()
    {
        var token = new AccountToken
        {
            Type = TokenType.PasswordReset,
            IsUsed = false,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30)
        };

        Assert.True(token.IsValid);
    }
}
