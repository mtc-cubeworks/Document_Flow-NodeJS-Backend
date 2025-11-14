namespace DocumentFlow.Application.DTOs.Requisitions;

public class RequisitionSlipDto
{
    public Guid Id { get; set; }
    public string RequisitionNumber { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public Guid RequesterId { get; set; }
    public Guid DepartmentId { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int CurrentApprovalLevel { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public List<RequestItemDto> Items { get; set; } = new();
    public RequesterDto? Requester { get; set; }
    public DepartmentSummaryDto? Department { get; set; }
}

public class RequestItemDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public string Specification { get; set; } = string.Empty;
}

public class CreateRequisitionRequest
{
    public string Purpose { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public List<CreateRequestItemDto> Items { get; set; } = new();
}

public class CreateRequestItemDto
{
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public string Specification { get; set; } = string.Empty;
}

public class RequesterDto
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
