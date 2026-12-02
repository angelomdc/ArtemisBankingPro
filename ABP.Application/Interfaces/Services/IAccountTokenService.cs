using ABP.Domain.Entities;
using ABP.Domain.Enums;

namespace ABP.Application.Interfaces.Services;

public interface IAccountTokenService
{
    Task<string> GenerateAsync(
        string userId, TokenType type);

    Task<AccountToken?> FindAsync(
        string token, TokenType type);

    bool IsValid(AccountToken token);

    void MarkAsUsed(AccountToken token);
}
