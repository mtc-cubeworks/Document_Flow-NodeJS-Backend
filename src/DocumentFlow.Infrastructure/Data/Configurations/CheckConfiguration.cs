using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class CheckConfiguration : IEntityTypeConfiguration<Check>
{
    public void Configure(EntityTypeBuilder<Check> builder)
    {
        builder.ToTable("checks");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");

        builder.Property(c => c.CheckNumber)
            .HasColumnName("check_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(c => c.CheckNumber).IsUnique();

        builder.Property(c => c.CheckVoucherId)
            .HasColumnName("check_voucher_id")
            .IsRequired();

        builder.Property(c => c.Payee)
            .HasColumnName("payee")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.Amount)
            .HasColumnName("amount")
            .HasColumnType("decimal(15,2)")
            .IsRequired();

        builder.Property(c => c.IssueDate)
            .HasColumnName("issue_date");

        builder.Property(c => c.BankAccountId)
            .HasColumnName("bank_account_id")
            .IsRequired();

        builder.Property(c => c.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(Domain.Enums.CheckStatus.ISSUED);

        builder.Property(c => c.ClearedDate)
            .HasColumnName("cleared_date");

        builder.Property(c => c.DisbursedById)
            .HasColumnName("disbursed_by_id");

        builder.Property(c => c.ReceivedBy)
            .HasColumnName("received_by")
            .HasMaxLength(200);

        builder.Property(c => c.ReceivedDate)
            .HasColumnName("received_date");

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");

        builder.HasOne(c => c.BankAccount)
            .WithMany(b => b.Checks)
            .HasForeignKey(c => c.BankAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.DisbursedBy)
            .WithMany()
            .HasForeignKey(c => c.DisbursedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
