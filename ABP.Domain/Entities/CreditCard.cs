using ABP.Domain.Enums;

namespace ABP.Domain.Entities;

public class CreditCard : BaseEntity
{
    public string CardNumber { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public decimal CurrentDebt { get; set; }
    public int ExpirationMonth { get; set; }
    public int ExpirationYear { get; set; }
    public string CvcHash { get; set; } = string.Empty;

    public ProductStatus Status { get; set; }
        = ProductStatus.Active;

    public decimal AvailableCredit => CreditLimit - CurrentDebt;

    public ICollection<CreditCardConsumption> Consumptions { get; set; }
        = new List<CreditCardConsumption>();
}
