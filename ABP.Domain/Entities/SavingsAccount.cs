using ABP.Domain.Enums;

namespace ABP.Domain.Entities;

public class SavingsAccount : BaseEntity
{
    public string AccountNumber { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public AccountType Type { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Active;

    public ICollection<Transaction> Transactions { get; set; }
        = new List<Transaction>();
}
