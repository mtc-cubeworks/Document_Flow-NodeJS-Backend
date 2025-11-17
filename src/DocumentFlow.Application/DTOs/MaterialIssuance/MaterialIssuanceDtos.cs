using DocumentFlow.Domain.Enums;
using DocumentFlow.Application.DTOs.Users;
using DocumentFlow.Application.DTOs.Departments;

namespace DocumentFlow.Application.DTOs.MaterialIssuance;

public class MaterialItemDto
{
    public Guid Id { get; set; }
    public Guid MaterialIssuanceSlipId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string UOM { get; set; } = string.Empty;
    public decimal RequiredQuantity { get; set; }
    public decimal IssuedQuantity { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class MaterialIssuanceSlipDto
{
    public Guid Id { get; set; }
    public string MisNumber { get; set; } = string.Empty;
    public string ChargedTo { get; set; } = string.Empty;
    public string ProjectNumber { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public Guid IssuedById { get; set; }
    public Guid? ApprovedById { get; set; }
    public Guid? ReceivedById { get; set; }
    public Guid DepartmentId { get; set; }
    public MaterialIssuanceStatus Status { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public DateTime? IssuedDate { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public UserDto? IssuedBy { get; set; }
    public UserDto? ApprovedBy { get; set; }
    public UserDto? ReceivedBy { get; set; }
    public DepartmentDto? Department { get; set; }
    public List<MaterialItemDto> Items { get; set; } = new();
}

public class CreateMaterialIssuanceRequest
{
    public string ChargedTo { get; set; } = string.Empty;
    public string ProjectNumber { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public Guid DepartmentId { get; set; }
    public string? Remarks { get; set; }
    public List<CreateMaterialItemRequest> Items { get; set; } = new();
}

public class CreateMaterialItemRequest
{
    public string Description { get; set; } = string.Empty;
    public string UOM { get; set; } = string.Empty;
    public decimal RequiredQuantity { get; set; }
    public string? Remarks { get; set; }
}

public class ApproveMaterialIssuanceRequest
{
    public string? Comments { get; set; }
}

public class RejectMaterialIssuanceRequest
{
    public string Reason { get; set; } = string.Empty;
}

public class IssueMaterialRequest
{
    public List<IssueMaterialItemRequest> Items { get; set; } = new();
}

public class IssueMaterialItemRequest
{
    public Guid ItemId { get; set; }
    public decimal IssuedQuantity { get; set; }
}
