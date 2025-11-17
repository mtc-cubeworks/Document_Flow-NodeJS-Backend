using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Configurations;

public class AdjustmentRequestConfiguration : IEntityTypeConfiguration<AdjustmentRequest>
{
    public void Configure(EntityTypeBuilder<AdjustmentRequest> builder)
    {
        builder.ToTable("adjustment_requests");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(a => a.RfaNumber)
            .HasColumnName("rfa_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(a => a.RfaNumber)
            .IsUnique()
            .HasDatabaseName("idx_adjustment_request_rfa_number");

        builder.Property(a => a.RequestedById)
            .HasColumnName("requested_by_id")
            .IsRequired();

        builder.Property(a => a.DateRequested)
            .HasColumnName("date_requested")
            .IsRequired();

        builder.Property(a => a.PurposeOfAdjustment)
            .HasColumnName("purpose_of_adjustment")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(a => a.DetailsOfAdjustment)
            .HasColumnName("details_of_adjustment")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(a => a.AmountAdjusted)
            .HasColumnName("amount_adjusted")
            .HasColumnType("decimal(15,2)")
            .IsRequired();

        builder.Property(a => a.BusinessManagerId)
            .HasColumnName("business_manager_id")
            .IsRequired();

        builder.Property(a => a.ApprovedById)
            .HasColumnName("approved_by_id");

        builder.Property(a => a.ApprovedDate)
            .HasColumnName("approved_date");

        builder.Property(a => a.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.RejectionReason)
            .HasColumnName("rejection_reason")
            .HasColumnType("text");

        builder.Property(a => a.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Relationships
        builder.HasOne(a => a.RequestedBy)
            .WithMany()
            .HasForeignKey(a => a.RequestedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.BusinessManager)
            .WithMany()
            .HasForeignKey(a => a.BusinessManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.ApprovedBy)
            .WithMany()
            .HasForeignKey(a => a.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(a => a.Status)
            .HasDatabaseName("idx_adjustment_request_status");

        builder.HasIndex(a => a.DateRequested)
            .HasDatabaseName("idx_adjustment_request_date");
    }
}
