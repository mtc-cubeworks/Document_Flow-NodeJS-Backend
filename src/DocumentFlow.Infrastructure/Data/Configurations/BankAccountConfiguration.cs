using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
{
    public void Configure(EntityTypeBuilder<BankAccount> builder)
    {
        builder.ToTable("bank_accounts");

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).HasColumnName("id");

        builder.Property(b => b.AccountNumber)
            .HasColumnName("account_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.AccountName)
            .HasColumnName("account_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(b => b.BankName)
            .HasColumnName("bank_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.Branch)
            .HasColumnName("branch")
            .HasMaxLength(100);

        builder.Property(b => b.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true);

        builder.Property(b => b.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(b => b.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");
    }
}
