namespace DocumentFlow.Application.DTOs.PersonnelRequests;

public class PersonnelRequestDto
{
    public Guid Id { get; set; }
    public string RequestNumber { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public Guid RequestedById { get; set; }
    public Guid DepartmentId { get; set; }
    
    // Position Details
    public string PositionTitle { get; set; } = string.Empty;
    public int NumberOfPositions { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string? SalaryRange { get; set; }
    
    // Job Requirements
    public string EducationalRequirement { get; set; } = string.Empty;
    public string ExperienceRequired { get; set; } = string.Empty;
    public List<string> SkillsRequired { get; set; } = new();
    
    // Job Description
    public string JobPurpose { get; set; } = string.Empty;
    public List<string> KeyResponsibilities { get; set; } = new();
    public string? ReportingTo { get; set; }
    
    // Justification
    public string ReasonForRequest { get; set; } = string.Empty;
    public string Urgency { get; set; } = string.Empty;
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
    
    public string Status { get; set; } = string.Empty;
    public int CurrentApprovalLevel { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation
    public UserSummaryDto? RequestedBy { get; set; }
    public DepartmentSummaryDto? Department { get; set; }
    public UserSummaryDto? ReviewedBy { get; set; }
    public UserSummaryDto? ApprovedBy { get; set; }
}

public class CreatePersonnelRequestRequest
{
    // Position Details
    public string PositionTitle { get; set; } = string.Empty;
    public int NumberOfPositions { get; set; } = 1;
    public string EmploymentType { get; set; } = string.Empty;
    public string? SalaryRange { get; set; }
    
    // Job Requirements
    public string EducationalRequirement { get; set; } = string.Empty;
    public string ExperienceRequired { get; set; } = string.Empty;
    public List<string> SkillsRequired { get; set; } = new();
    
    // Job Description
    public string JobPurpose { get; set; } = string.Empty;
    public List<string> KeyResponsibilities { get; set; } = new();
    public string? ReportingTo { get; set; }
    
    // Justification
    public string ReasonForRequest { get; set; } = string.Empty;
    public string Urgency { get; set; } = string.Empty;
    public DateTime? ExpectedStartDate { get; set; }
    
    // Budget
    public bool BudgetApproved { get; set; }
    public string? BudgetCode { get; set; }
    public decimal? AnnualCost { get; set; }
    
    public Guid DepartmentId { get; set; }
}

public class UpdatePersonnelRequestRequest
{
    // Position Details
    public string? PositionTitle { get; set; }
    public int? NumberOfPositions { get; set; }
    public string? EmploymentType { get; set; }
    public string? SalaryRange { get; set; }
    
    // Job Requirements
    public string? EducationalRequirement { get; set; }
    public string? ExperienceRequired { get; set; }
    public List<string>? SkillsRequired { get; set; }
    
    // Job Description
    public string? JobPurpose { get; set; }
    public List<string>? KeyResponsibilities { get; set; }
    public string? ReportingTo { get; set; }
    
    // Justification
    public string? ReasonForRequest { get; set; }
    public string? Urgency { get; set; }
    public DateTime? ExpectedStartDate { get; set; }
    
    // Budget
    public bool? BudgetApproved { get; set; }
    public string? BudgetCode { get; set; }
    public decimal? AnnualCost { get; set; }
}

public class ReviewPersonnelRequestRequest
{
    public string? Comments { get; set; }
}

public class ApprovePersonnelRequestRequest
{
    public string? Comments { get; set; }
}

public class RejectPersonnelRequestRequest
{
    public string Reason { get; set; } = string.Empty;
}

public class UserSummaryDto
{
    public Guid Id { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class DepartmentSummaryDto
{
    public Guid Id { get; set; }
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
}
