namespace ABP.Domain.Entities;

public class Beneficiary : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int SavingsAccountId { get; set; }

    public SavingsAccount SavingsAccount { get; set; } = null!;
}
