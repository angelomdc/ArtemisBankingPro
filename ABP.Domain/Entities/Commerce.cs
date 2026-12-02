namespace ABP.Domain.Entities;

public class Commerce : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Rnc { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<CreditCardConsumption> Consumptions { get; set; }
        = new List<CreditCardConsumption>();
}


