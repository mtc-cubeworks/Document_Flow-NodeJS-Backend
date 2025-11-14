namespace DocumentFlow.Application.DTOs.Approvals;

public class ApprovalRequest
{
    public Guid EntityId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
}

public class ApprovalRecordDto
{
    public Guid Id { get; set; }
    public Guid ApproverId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public int Level { get; set; }
    public DateTime Timestamp { get; set; }
    public ApproverInfoDto? Approver { get; set; }
}

public class ApproverInfoDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
}
