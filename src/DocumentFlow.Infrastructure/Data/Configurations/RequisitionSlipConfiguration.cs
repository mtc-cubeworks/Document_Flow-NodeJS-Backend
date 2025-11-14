using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class RequisitionSlipConfiguration : IEntityTypeConfiguration<RequisitionSlip>
{
    public void Configure(EntityTypeBuilder<RequisitionSlip> builder)
    {
        builder.ToTable("requisition_slips");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id");

        builder.Property(r => r.RequisitionNumber)
            .HasColumnName("requisition_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(r => r.RequisitionNumber).IsUnique();

        builder.Property(r => r.RequestDate)
            .HasColumnName("request_date")
            .HasDefaultValueSql("CURRENT_DATE");

        builder.Property(r => r.RequesterId)
            .HasColumnName("requester_id")
            .IsRequired();

        builder.Property(r => r.DepartmentId)
            .HasColumnName("department_id")
            .IsRequired();

        builder.Property(r => r.Purpose)
            .HasColumnName("purpose")
            .IsRequired();

        builder.Property(r => r.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(Domain.Enums.RequisitionStatus.DRAFT);

        builder.Property(r => r.CurrentApprovalLevel)
            .HasColumnName("current_approval_level")
            .HasDefaultValue(0);

        builder.Property(r => r.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(r => r.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");

        builder.HasOne(r => r.Requester)
            .WithMany(u => u.RequisitionSlips)
            .HasForeignKey(r => r.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Department)
            .WithMany(d => d.RequisitionSlips)
            .HasForeignKey(r => r.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Items)
            .WithOne(i => i.RequisitionSlip)
            .HasForeignKey(i => i.RequisitionSlipId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
