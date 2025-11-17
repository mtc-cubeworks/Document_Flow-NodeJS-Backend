using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Configurations;

public class MaterialItemConfiguration : IEntityTypeConfiguration<MaterialItem>
{
    public void Configure(EntityTypeBuilder<MaterialItem> builder)
    {
        builder.ToTable("material_items");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .HasColumnName("id");

        builder.Property(m => m.MaterialIssuanceSlipId)
            .HasColumnName("material_issuance_slip_id")
            .IsRequired();

        builder.Property(m => m.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(m => m.UOM)
            .HasColumnName("uom")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.RequiredQuantity)
            .HasColumnName("required_quantity")
            .HasPrecision(15, 2)
            .IsRequired();

        builder.Property(m => m.IssuedQuantity)
            .HasColumnName("issued_quantity")
            .HasPrecision(15, 2)
            .IsRequired();

        builder.Property(m => m.Remarks)
            .HasColumnName("remarks")
            .HasMaxLength(500);

        builder.Property(m => m.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(m => m.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Indexes
        builder.HasIndex(m => m.MaterialIssuanceSlipId)
            .HasDatabaseName("ix_material_items_material_issuance_slip_id");
    }
}
