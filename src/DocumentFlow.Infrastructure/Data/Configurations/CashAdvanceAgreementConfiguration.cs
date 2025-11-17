using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class CashAdvanceAgreementConfiguration : IEntityTypeConfiguration<CashAdvanceAgreement>
{
    public void Configure(EntityTypeBuilder<CashAdvanceAgreement> builder)
    {
        builder.ToTable("cash_advance_agreements");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.EmployeeId)
            .HasColumnName("employee_id")
            .IsRequired();

        builder.Property(c => c.EmployeeName)
            .HasColumnName("employee_name")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.AgreementNumber)
            .HasColumnName("agreement_number")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.CashAdvanceAmount)
            .HasColumnName("cash_advance_amount")
            .IsRequired()
            .HasColumnType("decimal(15,2)");

        builder.Property(c => c.RepaymentAmount)
            .HasColumnName("repayment_amount")
            .IsRequired()
            .HasColumnType("decimal(15,2)");

        builder.Property(c => c.RepaymentTerms)
            .HasColumnName("repayment_terms");

        builder.Property(c => c.SignedDate)
            .HasColumnName("signed_date")
            .IsRequired();

        builder.Property(c => c.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasConversion<string>();

        builder.Property(c => c.ApprovedById)
            .HasColumnName("approved_by_id");

        builder.Property(c => c.ApprovedDate)
            .HasColumnName("approved_date");

        builder.Property(c => c.RejectionReason)
            .HasColumnName("rejection_reason");

        builder.Property(c => c.DisbursementDate)
            .HasColumnName("disbursement_date");

        builder.Property(c => c.DisbursementMethod)
            .HasColumnName("disbursement_method")
            .HasMaxLength(100);

        builder.Property(c => c.DisbursementReference)
            .HasColumnName("disbursement_reference")
            .HasMaxLength(100);

        builder.Property(c => c.AmountRepaid)
            .HasColumnName("amount_repaid")
            .HasColumnType("decimal(15,2)");

        builder.Property(c => c.RemainingBalance)
            .HasColumnName("remaining_balance")
            .HasColumnType("decimal(15,2)");

        builder.Property(c => c.CompletionDate)
            .HasColumnName("completion_date");

        builder.Property(c => c.Purpose)
            .HasColumnName("purpose");

        builder.Property(c => c.Notes)
            .HasColumnName("notes");

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at");

        // Relationships
        builder.HasOne(c => c.Employee)
            .WithMany(u => u.CashAdvanceAgreements)
            .HasForeignKey(c => c.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.ApprovedBy)
            .WithMany()
            .HasForeignKey(c => c.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(c => c.AgreementNumber)
            .IsUnique()
            .HasDatabaseName("idx_cash_advance_agreement_number");

        builder.HasIndex(c => c.Status)
            .HasDatabaseName("idx_cash_advance_status");

        builder.HasIndex(c => c.EmployeeId)
            .HasDatabaseName("idx_cash_advance_employee");

        builder.HasIndex(c => c.SignedDate)
            .HasDatabaseName("idx_cash_advance_signed_date");
    }
}
