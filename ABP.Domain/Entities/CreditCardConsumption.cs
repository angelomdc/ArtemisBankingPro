using ABP.Domain.Enums;

namespace ABP.Domain.Entities;

public class CreditCardConsumption : BaseEntity
{
    public int CreditCardId { get; set; }
    public int? CommerceId { get; set; }
    public string CommerceName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool IsCashAdvance { get; set; }
    public TransactionStatus Status { get; set; }
    public string? RejectionReason { get; set; }

    public CreditCard CreditCard { get; set; } = null!;
    public Commerce? Commerce { get; set; }
}
