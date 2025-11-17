using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentFlow.Infrastructure.Data.Configurations;

public class PersonnelRequestConfiguration : IEntityTypeConfiguration<PersonnelRequest>
{
    public void Configure(EntityTypeBuilder<PersonnelRequest> builder)
    {
        builder.ToTable("personnel_requests");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");

        builder.Property(p => p.RequestNumber)
            .HasColumnName("request_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(p => p.RequestNumber).IsUnique();

        builder.Property(p => p.RequestDate)
            .HasColumnName("request_date")
            .HasDefaultValueSql("CURRENT_DATE");

        builder.Property(p => p.RequestedById)
            .HasColumnName("requested_by_id")
            .IsRequired();

        builder.Property(p => p.DepartmentId)
            .HasColumnName("department_id")
            .IsRequired();

        // Position Details
        builder.Property(p => p.PositionTitle)
            .HasColumnName("position_title")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.NumberOfPositions)
            .HasColumnName("number_of_positions")
            .HasDefaultValue(1);

        builder.Property(p => p.EmploymentType)
            .HasColumnName("employment_type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.SalaryRange)
            .HasColumnName("salary_range")
            .HasConversion<string>()
            .HasMaxLength(50);

        // Job Requirements
        builder.Property(p => p.EducationalRequirement)
            .HasColumnName("educational_requirement")
            .IsRequired();

        builder.Property(p => p.ExperienceRequired)
            .HasColumnName("experience_required")
            .IsRequired();

        builder.Property(p => p.SkillsRequired)
            .HasColumnName("skills_required")
            .IsRequired();

        // Job Description
        builder.Property(p => p.JobPurpose)
            .HasColumnName("job_purpose")
            .IsRequired();

        builder.Property(p => p.KeyResponsibilities)
            .HasColumnName("key_responsibilities")
            .IsRequired();

        builder.Property(p => p.ReportingTo)
            .HasColumnName("reporting_to")
            .HasMaxLength(200);

        // Justification
        builder.Property(p => p.ReasonForRequest)
            .HasColumnName("reason_for_request")
            .IsRequired();

        builder.Property(p => p.Urgency)
            .HasColumnName("urgency")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.ExpectedStartDate)
            .HasColumnName("expected_start_date");

        // Budget
        builder.Property(p => p.BudgetApproved)
            .HasColumnName("budget_approved")
            .HasDefaultValue(false);

        builder.Property(p => p.BudgetCode)
            .HasColumnName("budget_code")
            .HasMaxLength(50);

        builder.Property(p => p.AnnualCost)
            .HasColumnName("annual_cost")
            .HasColumnType("decimal(15,2)");

        // Approvals
        builder.Property(p => p.ReviewedById)
            .HasColumnName("reviewed_by_id");

        builder.Property(p => p.ReviewedDate)
            .HasColumnName("reviewed_date");

        builder.Property(p => p.ApprovedById)
            .HasColumnName("approved_by_id");

        builder.Property(p => p.ApprovedDate)
            .HasColumnName("approved_date");

        builder.Property(p => p.RejectionReason)
            .HasColumnName("rejection_reason");

        builder.Property(p => p.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(PersonnelRequestStatus.DRAFT);

        builder.Property(p => p.CurrentApprovalLevel)
            .HasColumnName("current_approval_level")
            .HasDefaultValue(0);

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(p => p.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");

        // Relationships
        builder.HasOne(p => p.RequestedBy)
            .WithMany(u => u.PersonnelRequests)
            .HasForeignKey(p => p.RequestedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Department)
            .WithMany(d => d.PersonnelRequests)
            .HasForeignKey(p => p.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.ReviewedBy)
            .WithMany()
            .HasForeignKey(p => p.ReviewedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.ApprovedBy)
            .WithMany()
            .HasForeignKey(p => p.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(p => p.Status);
        builder.HasIndex(p => p.DepartmentId);
        builder.HasIndex(p => p.RequestedById);
        builder.HasIndex(p => p.RequestDate);
        builder.HasIndex(p => p.PositionTitle);
    }
}
