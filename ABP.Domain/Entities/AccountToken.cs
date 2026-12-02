using ABP.Domain.Enums;

namespace ABP.Domain.Entities;

public class AccountToken : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string TokenHash { get; set; } = string.Empty;
    public TokenType Type { get; set; }

    public DateTime? ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime? UsedAt { get; set; }

    public bool IsValid =>
        !IsUsed &&
        (ExpiresAt == null || ExpiresAt > DateTime.UtcNow);
}
