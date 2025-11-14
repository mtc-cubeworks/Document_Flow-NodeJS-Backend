using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Application.DTOs.Departments;

public class DepartmentDto
{
    public Guid Id { get; set; }
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public DepartmentType DepartmentType { get; set; }
    public string? CostCenter { get; set; }
    public decimal? BudgetLimit { get; set; }
    public Guid? HeadOfDepartmentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateDepartmentRequest
{
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public DepartmentType DepartmentType { get; set; }
    public string? CostCenter { get; set; }
    public decimal? BudgetLimit { get; set; }
    public Guid? HeadOfDepartmentId { get; set; }
}

public class UpdateDepartmentRequest
{
    public string? DepartmentCode { get; set; }
    public string? DepartmentName { get; set; }
    public DepartmentType? DepartmentType { get; set; }
    public string? CostCenter { get; set; }
    public decimal? BudgetLimit { get; set; }
    public Guid? HeadOfDepartmentId { get; set; }
}
