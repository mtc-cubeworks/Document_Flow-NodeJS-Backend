using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id");

        builder.Property(d => d.DepartmentCode)
            .HasColumnName("department_code")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(d => d.DepartmentCode).IsUnique();

        builder.Property(d => d.DepartmentName)
            .HasColumnName("department_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(d => d.DepartmentType)
            .HasColumnName("department_type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.HeadOfDepartmentId)
            .HasColumnName("head_of_department_id");

        builder.Property(d => d.CostCenter)
            .HasColumnName("cost_center")
            .HasMaxLength(50);

        builder.Property(d => d.BudgetLimit)
            .HasColumnName("budget_limit")
            .HasColumnType("decimal(15,2)");

        builder.Property(d => d.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(d => d.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");

        builder.HasOne(d => d.HeadOfDepartment)
            .WithMany()
            .HasForeignKey(d => d.HeadOfDepartmentId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
