using ABP.Domain.Enums;

namespace ABP.Domain.Entities;

public class LoanInstallment : BaseEntity
{
    public int LoanId { get; set; }
    public int InstallmentNumber { get; set; }
    public DateTime DueDate { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingBalance { get; set; }
    public DateTime? PaidAt { get; set; }

    public InstallmentStatus Status { get; set; }
        = InstallmentStatus.Pending;

    public Loan Loan { get; set; } = null!;
}
