using ABP.Domain.Enums;

namespace ABP.Domain.Entities;

public class Loan : BaseEntity
{
    public string LoanNumber { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public decimal PrincipalAmount { get; set; }
    public decimal AnnualInterestRate { get; set; }
    public int TermMonths { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal OutstandingBalance { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Active;

    public ICollection<LoanInstallment> Installments { get; set; }
        = new List<LoanInstallment>();
}
