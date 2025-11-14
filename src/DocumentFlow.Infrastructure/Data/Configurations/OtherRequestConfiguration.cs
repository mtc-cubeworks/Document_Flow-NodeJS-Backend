using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class OtherRequestConfiguration : IEntityTypeConfiguration<OtherRequest>
{
    public void Configure(EntityTypeBuilder<OtherRequest> builder)
    {
        builder.ToTable("other_requests");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id");

        builder.Property(o => o.RequestNumber)
            .HasColumnName("request_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(o => o.RequestNumber).IsUnique();

        builder.Property(o => o.RequestType)
            .HasColumnName("request_type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(o => o.RequestDate)
            .HasColumnName("request_date")
            .HasDefaultValueSql("CURRENT_DATE");

        builder.Property(o => o.RequesterId)
            .HasColumnName("requester_id")
            .IsRequired();

        builder.Property(o => o.DepartmentId)
            .HasColumnName("department_id")
            .IsRequired();

        builder.Property(o => o.Description)
            .HasColumnName("description")
            .IsRequired();

        builder.Property(o => o.Details)
            .HasColumnName("details");

        builder.Property(o => o.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(Domain.Enums.RequestStatus.DRAFT);

        builder.Property(o => o.CurrentApprovalLevel)
            .HasColumnName("current_approval_level")
            .HasDefaultValue(0);

        builder.Property(o => o.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(o => o.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");

        builder.HasOne(o => o.Requester)
            .WithMany(u => u.OtherRequests)
            .HasForeignKey(o => o.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Department)
            .WithMany(d => d.OtherRequests)
            .HasForeignKey(o => o.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
