using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class RequisitionForPaymentConfiguration : IEntityTypeConfiguration<RequisitionForPayment>
{
    public void Configure(EntityTypeBuilder<RequisitionForPayment> builder)
    {
        builder.ToTable("requisitions_for_payment");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id");

        builder.Property(r => r.RfpNumber)
            .HasColumnName("rfp_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(r => r.RfpNumber).IsUnique();

        builder.Property(r => r.RequestDate)
            .HasColumnName("request_date")
            .HasDefaultValueSql("CURRENT_DATE");

        builder.Property(r => r.RequesterId)
            .HasColumnName("requester_id")
            .IsRequired();

        builder.Property(r => r.DepartmentId)
            .HasColumnName("department_id")
            .IsRequired();

        builder.Property(r => r.PayeeName)
            .HasColumnName("payee_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.PayeeDetails)
            .HasColumnName("payee_details");

        builder.Property(r => r.Amount)
            .HasColumnName("amount")
            .HasColumnType("decimal(15,2)")
            .IsRequired();

        builder.Property(r => r.Purpose)
            .HasColumnName("purpose")
            .IsRequired();

        builder.Property(r => r.Category)
            .HasColumnName("category")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(r => r.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(Domain.Enums.PaymentStatus.DRAFT);

        builder.Property(r => r.CheckNumber)
            .HasColumnName("check_number")
            .HasMaxLength(50);

        builder.Property(r => r.CurrentApprovalLevel)
            .HasColumnName("current_approval_level")
            .HasDefaultValue(0);

        // New fields from v2 model
        builder.Property(r => r.SeriesCode)
            .HasColumnName("series_code")
            .HasMaxLength(1)
            .IsRequired();

        builder.Property(r => r.DateNeeded)
            .HasColumnName("date_needed")
            .IsRequired();

        builder.Property(r => r.RequestingDepartment)
            .HasColumnName("requesting_department")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(r => r.Particulars)
            .HasColumnName("particulars")
            .IsRequired();

        builder.Property(r => r.RequisitionedById)
            .HasColumnName("requisitioned_by_id");

        builder.Property(r => r.RequisitionedDate)
            .HasColumnName("requisitioned_date");

        builder.Property(r => r.BusinessManagerApprovedId)
            .HasColumnName("business_manager_approved_id");

        builder.Property(r => r.BusinessManagerApprovedDate)
            .HasColumnName("business_manager_approved_date");

        builder.Property(r => r.AccountingDateClerkIssued)
            .HasColumnName("accounting_date_clerk_issued");

        builder.Property(r => r.TreasuryDateReleased)
            .HasColumnName("treasury_date_released");

        builder.Property(r => r.RevisionNumber)
            .HasColumnName("revision_number")
            .HasDefaultValue(0);

        builder.Property(r => r.RevisionEffectivityDate)
            .HasColumnName("revision_effectivity_date");

        builder.Property(r => r.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(r => r.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");

        // Relationships
        builder.HasOne(r => r.Requester)
            .WithMany(u => u.RequisitionsForPayment)
            .HasForeignKey(r => r.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.RequisitionedBy)
            .WithMany()
            .HasForeignKey(r => r.RequisitionedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.BusinessManagerApproved)
            .WithMany()
            .HasForeignKey(r => r.BusinessManagerApprovedId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Department)
            .WithMany(d => d.RequisitionsForPayment)
            .HasForeignKey(r => r.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.CheckVoucher)
            .WithOne(cv => cv.Rfp)
            .HasForeignKey<CheckVoucher>(cv => cv.RfpId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
