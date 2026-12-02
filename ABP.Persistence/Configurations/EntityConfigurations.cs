using ABP.Domain.Entities;
using ABP.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ABP.Persistence.Configurations;

public class ApplicationUserConfiguration
    : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Identification).HasMaxLength(20);

        builder.HasIndex(x => x.Identification).IsUnique()
            .HasFilter("[Identification] IS NOT NULL");

        builder.HasIndex(x => x.NormalizedEmail).IsUnique()
            .HasFilter("[NormalizedEmail] IS NOT NULL");

        builder.HasIndex(x => x.CommerceId).IsUnique()
            .HasFilter("[CommerceId] IS NOT NULL");

        builder.HasOne<Commerce>()
            .WithOne()
            .HasForeignKey<ApplicationUser>(x => x.CommerceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(x => x.FullName);
    }
}

public class SavingsAccountConfiguration
    : IEntityTypeConfiguration<SavingsAccount>
{
    public void Configure(EntityTypeBuilder<SavingsAccount> builder)
    {
        builder.Property(x => x.AccountNumber)
            .HasMaxLength(9).IsRequired();

        builder.HasIndex(x => x.AccountNumber).IsUnique();

        builder.HasIndex(x => x.UserId).IsUnique()
            .HasFilter("[Type] = 1");

        builder.Property(x => x.Balance).HasPrecision(18, 2);

        builder.Property(x => x.Balance).IsConcurrencyToken();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class LoanConfiguration
    : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.Property(x => x.LoanNumber)
            .HasMaxLength(9).IsRequired();

        builder.HasIndex(x => x.LoanNumber).IsUnique();

        builder.HasIndex(x => x.UserId).IsUnique()
            .HasFilter("[Status] = 1");

        builder.Property(x => x.PrincipalAmount).HasPrecision(18, 2);
        builder.Property(x => x.AnnualInterestRate).HasPrecision(9, 4);
        builder.Property(x => x.MonthlyPayment).HasPrecision(18, 2);
        builder.Property(x => x.OutstandingBalance).HasPrecision(18, 2)
            .IsConcurrencyToken();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class LoanInstallmentConfiguration
    : IEntityTypeConfiguration<LoanInstallment>
{
    public void Configure(EntityTypeBuilder<LoanInstallment> builder)
    {
        builder.HasIndex(x => new
        {
            x.LoanId,
            x.InstallmentNumber
        }).IsUnique();

        builder.Property(x => x.PaymentAmount).HasPrecision(18, 2);
        builder.Property(x => x.PrincipalAmount).HasPrecision(18, 2);
        builder.Property(x => x.InterestAmount).HasPrecision(18, 2);
        builder.Property(x => x.PaidAmount).HasPrecision(18, 2)
            .IsConcurrencyToken();
        builder.Property(x => x.RemainingBalance).HasPrecision(18, 2);

        builder.HasOne(x => x.Loan)
            .WithMany(x => x.Installments)
            .HasForeignKey(x => x.LoanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class CreditCardConfiguration
    : IEntityTypeConfiguration<CreditCard>
{
    public void Configure(EntityTypeBuilder<CreditCard> builder)
    {
        builder.Property(x => x.CardNumber)
            .HasMaxLength(16).IsRequired();

        builder.HasIndex(x => x.CardNumber).IsUnique();

        builder.Property(x => x.CreditLimit).HasPrecision(18, 2)
            .IsConcurrencyToken();
        builder.Property(x => x.CurrentDebt).HasPrecision(18, 2)
            .IsConcurrencyToken();

        builder.Property(x => x.CvcHash)
            .HasMaxLength(500).IsRequired();

        builder.Ignore(x => x.AvailableCredit);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class CreditCardConsumptionConfiguration
    : IEntityTypeConfiguration<CreditCardConsumption>
{
    public void Configure(
        EntityTypeBuilder<CreditCardConsumption> builder)
    {
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.CommerceName).HasMaxLength(200);

        builder.HasOne(x => x.CreditCard)
            .WithMany(x => x.Consumptions)
            .HasForeignKey(x => x.CreditCardId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Commerce)
            .WithMany(x => x.Consumptions)
            .HasForeignKey(x => x.CommerceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class CommerceConfiguration
    : IEntityTypeConfiguration<Commerce>
{
    public void Configure(EntityTypeBuilder<Commerce> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Rnc).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256).IsRequired();

        builder.HasIndex(x => x.Rnc).IsUnique();
        builder.HasIndex(x => x.Email).IsUnique();
    }
}

public class TransactionConfiguration
    : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.PreviousBalance).HasPrecision(18, 2);
        builder.Property(x => x.NewBalance).HasPrecision(18, 2);

        builder.Property(x => x.Origin).HasMaxLength(100);
        builder.Property(x => x.Beneficiary).HasMaxLength(100);

        builder.HasIndex(x => x.OperationId);

        builder.HasOne(x => x.SavingsAccount)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.SavingsAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.PerformedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class BeneficiaryConfiguration
    : IEntityTypeConfiguration<Beneficiary>
{
    public void Configure(EntityTypeBuilder<Beneficiary> builder)
    {
        builder.HasIndex(x => new
        {
            x.UserId,
            x.SavingsAccountId
        }).IsUnique();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SavingsAccount)
            .WithMany()
            .HasForeignKey(x => x.SavingsAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AccountTokenConfiguration
    : IEntityTypeConfiguration<AccountToken>
{
    public void Configure(EntityTypeBuilder<AccountToken> builder)
    {
        builder.Property(x => x.TokenHash)
            .HasMaxLength(256).IsRequired();

        builder.HasIndex(x => x.TokenHash).IsUnique();

        builder.Property(x => x.IsUsed).IsConcurrencyToken();

        builder.Ignore(x => x.IsValid);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
