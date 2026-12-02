using ABP.Domain.Enums;

namespace ABP.Domain.Entities;

public class Transaction : BaseEntity
{
    public int SavingsAccountId { get; set; }
    public string? PerformedByUserId { get; set; }

    public Guid OperationId { get; set; } = Guid.NewGuid();

    public decimal Amount { get; set; }
    public decimal PreviousBalance { get; set; }
    public decimal NewBalance { get; set; }

    public TransactionType Type { get; set; }
    public OperationType Operation { get; set; }
    public TransactionStatus Status { get; set; }

    public string Origin { get; set; } = string.Empty;
    public string Beneficiary { get; set; } = string.Empty;

    public string? Description { get; set; }
    public string? RejectionReason { get; set; }

    public SavingsAccount SavingsAccount { get; set; } = null!;
}
