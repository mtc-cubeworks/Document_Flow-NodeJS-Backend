using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class PersonnelRequest : BaseEntity
{
    public string RequestNumber { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public Guid RequestedById { get; set; }
    public Guid DepartmentId { get; set; }
    
    // Position Details
    public string PositionTitle { get; set; } = string.Empty;
    public int NumberOfPositions { get; set; } = 1;
    public EmploymentType EmploymentType { get; set; }
    public SalaryRange? SalaryRange { get; set; }
    
    // Job Requirements
    public string EducationalRequirement { get; set; } = string.Empty;
    public string ExperienceRequired { get; set; } = string.Empty;
    public string SkillsRequired { get; set; } = string.Empty; // JSON array
    
    // Job Description
    public string JobPurpose { get; set; } = string.Empty;
    public string KeyResponsibilities { get; set; } = string.Empty; // JSON array
    public string? ReportingTo { get; set; }
    
    // Justification
    public string ReasonForRequest { get; set; } = string.Empty;
    public UrgencyLevel Urgency { get; set; }
    public DateTime? ExpectedStartDate { get; set; }
    
    // Budget
    public bool BudgetApproved { get; set; }
    public string? BudgetCode { get; set; }
    public decimal? AnnualCost { get; set; }
    
    // Approvals
    public Guid? ReviewedById { get; set; }
    public DateTime? ReviewedDate { get; set; }
    public Guid? ApprovedById { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? RejectionReason { get; set; }
    
    public PersonnelRequestStatus Status { get; set; }
    public int CurrentApprovalLevel { get; set; }
    
    // Navigation properties
    public User RequestedBy { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public User? ReviewedBy { get; set; }
    public User? ApprovedBy { get; set; }
    public ICollection<ApprovalRecord> ApprovalHistory { get; set; } = new List<ApprovalRecord>();
}
