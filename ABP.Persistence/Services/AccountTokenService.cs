using System.Security.Cryptography;
using System.Text;
using ABP.Application.Interfaces.Services;
using ABP.Domain.Entities;
using ABP.Domain.Enums;
using ABP.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ABP.Persistence.Services;

public class AccountTokenService : IAccountTokenService
{
    private readonly ApplicationDbContext _context;

    public AccountTokenService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateAsync(
        string userId, TokenType type)
    {
        if (!Enum.IsDefined(type))
            throw new ArgumentException("Invalid token type.");

        var previousTokens = await _context.AccountTokens
            .Where(x => x.UserId == userId &&
                        x.Type == type &&
                        !x.IsUsed)
            .ToListAsync();

        foreach (var previous in previousTokens)
        {
            MarkAsUsed(previous);
        }

        var rawToken = Convert.ToHexString(
            RandomNumberGenerator.GetBytes(32));

        var now = DateTime.UtcNow;

        var token = new AccountToken
        {
            UserId = userId,
            TokenHash = HashToken(rawToken),
            Type = type,
            CreatedAt = now,

            ExpiresAt = type == TokenType.PasswordReset
                ? now.AddMinutes(30)
                : null,

            IsUsed = false
        };

        _context.AccountTokens.Add(token);

        return rawToken;
    }

    public async Task<AccountToken?> FindAsync(
        string token, TokenType type)
    {
        if (string.IsNullOrWhiteSpace(token) ||
            token.Length != 64 ||
            !token.All(Uri.IsHexDigit))
        {
            return null;
        }

        var hash = HashToken(token);

        return await _context.AccountTokens
            .SingleOrDefaultAsync(x =>
                x.TokenHash == hash &&
                x.Type == type);
    }

    public bool IsValid(AccountToken token)
    {
        if (token.IsUsed)
            return false;

        if (token.Type == TokenType.PasswordReset &&
            token.ExpiresAt == null)
            return false;

        return token.ExpiresAt == null ||
               token.ExpiresAt > DateTime.UtcNow;
    }

    public void MarkAsUsed(AccountToken token)
    {
        token.IsUsed = true;
        token.UsedAt = DateTime.UtcNow;
        token.UpdatedAt = DateTime.UtcNow;
    }

    private static string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);

        return Convert.ToHexString(
            SHA256.HashData(bytes));
    }
}
