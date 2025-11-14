using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class ApproverConfiguration : IEntityTypeConfiguration<Approver>
{
    public void Configure(EntityTypeBuilder<Approver> builder)
    {
        builder.ToTable("approvers");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");

        builder.Property(a => a.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(a => a.Level)
            .HasColumnName("level")
            .IsRequired();

        builder.Property(a => a.ApprovalLimit)
            .HasColumnName("approval_limit")
            .HasColumnType("decimal(15,2)");

        builder.Property(a => a.CanApproveRequisitions)
            .HasColumnName("can_approve_requisitions")
            .HasDefaultValue(true);

        builder.Property(a => a.CanApprovePayments)
            .HasColumnName("can_approve_payments")
            .HasDefaultValue(true);

        builder.Property(a => a.DelegateToId)
            .HasColumnName("delegate_to_id");

        builder.Property(a => a.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(a => a.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");

        builder.HasOne(a => a.User)
            .WithMany(u => u.Approvers)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.DelegateTo)
            .WithMany()
            .HasForeignKey(a => a.DelegateToId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
