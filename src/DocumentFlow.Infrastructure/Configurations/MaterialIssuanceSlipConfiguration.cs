using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Configurations;

public class MaterialIssuanceSlipConfiguration : IEntityTypeConfiguration<MaterialIssuanceSlip>
{
    public void Configure(EntityTypeBuilder<MaterialIssuanceSlip> builder)
    {
        builder.ToTable("material_issuance_slips");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .HasColumnName("id");

        builder.Property(m => m.MisNumber)
            .HasColumnName("mis_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.ChargedTo)
            .HasColumnName("charged_to")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.ProjectNumber)
            .HasColumnName("project_number")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(m => m.Date)
            .HasColumnName("date")
            .IsRequired();

        builder.Property(m => m.IssuedById)
            .HasColumnName("issued_by_id")
            .IsRequired();

        builder.Property(m => m.ApprovedById)
            .HasColumnName("approved_by_id");

        builder.Property(m => m.ReceivedById)
            .HasColumnName("received_by_id");

        builder.Property(m => m.DepartmentId)
            .HasColumnName("department_id")
            .IsRequired();

        builder.Property(m => m.Status)
            .HasColumnName("status")
            .IsRequired();

        builder.Property(m => m.ApprovedDate)
            .HasColumnName("approved_date");

        builder.Property(m => m.IssuedDate)
            .HasColumnName("issued_date");

        builder.Property(m => m.Remarks)
            .HasColumnName("remarks")
            .HasMaxLength(1000);

        builder.Property(m => m.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(m => m.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Relationships
        builder.HasOne(m => m.IssuedBy)
            .WithMany()
            .HasForeignKey(m => m.IssuedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.ApprovedBy)
            .WithMany()
            .HasForeignKey(m => m.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.ReceivedBy)
            .WithMany()
            .HasForeignKey(m => m.ReceivedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Department)
            .WithMany()
            .HasForeignKey(m => m.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(m => m.Items)
            .WithOne(i => i.MaterialIssuanceSlip)
            .HasForeignKey(i => i.MaterialIssuanceSlipId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(m => m.MisNumber)
            .IsUnique()
            .HasDatabaseName("ix_material_issuance_slips_mis_number");

        builder.HasIndex(m => m.Status)
            .HasDatabaseName("ix_material_issuance_slips_status");

        builder.HasIndex(m => m.IssuedById)
            .HasDatabaseName("ix_material_issuance_slips_issued_by_id");

        builder.HasIndex(m => m.ApprovedById)
            .HasDatabaseName("ix_material_issuance_slips_approved_by_id");

        builder.HasIndex(m => m.DepartmentId)
            .HasDatabaseName("ix_material_issuance_slips_department_id");

        builder.HasIndex(m => m.ProjectNumber)
            .HasDatabaseName("ix_material_issuance_slips_project_number");
    }
}
