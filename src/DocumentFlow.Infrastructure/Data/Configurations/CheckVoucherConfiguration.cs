using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class CheckVoucherConfiguration : IEntityTypeConfiguration<CheckVoucher>
{
    public void Configure(EntityTypeBuilder<CheckVoucher> builder)
    {
        builder.ToTable("check_vouchers");

        builder.HasKey(cv => cv.Id);
        builder.Property(cv => cv.Id).HasColumnName("id");

        builder.Property(cv => cv.CvNumber)
            .HasColumnName("cv_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(cv => cv.CvNumber).IsUnique();

        builder.Property(cv => cv.RfpId)
            .HasColumnName("rfp_id")
            .IsRequired();

        builder.Property(cv => cv.Amount)
            .HasColumnName("amount")
            .HasColumnType("decimal(15,2)")
            .IsRequired();

        builder.Property(cv => cv.PreparedById)
            .HasColumnName("prepared_by_id")
            .IsRequired();

        builder.Property(cv => cv.CheckedById)
            .HasColumnName("checked_by_id");

        builder.Property(cv => cv.ApprovedById)
            .HasColumnName("approved_by_id");

        builder.Property(cv => cv.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(Domain.Enums.CVStatus.GENERATED);

        builder.Property(cv => cv.IssueDate)
            .HasColumnName("issue_date");

        builder.Property(cv => cv.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(cv => cv.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");

        builder.HasOne(cv => cv.PreparedBy)
            .WithMany()
            .HasForeignKey(cv => cv.PreparedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cv => cv.CheckedBy)
            .WithMany()
            .HasForeignKey(cv => cv.CheckedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cv => cv.ApprovedBy)
            .WithMany()
            .HasForeignKey(cv => cv.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cv => cv.Check)
            .WithOne(c => c.CheckVoucher)
            .HasForeignKey<Check>(c => c.CheckVoucherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
