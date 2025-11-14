using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class OtherRequest : BaseEntity
{
    public string RequestNumber { get; set; } = string.Empty;
    public RequestType RequestType { get; set; }
    public DateTime RequestDate { get; set; }
    public Guid RequesterId { get; set; }
    public Guid DepartmentId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public RequestStatus Status { get; set; }
    public int CurrentApprovalLevel { get; set; }

    // Navigation properties
    public User Requester { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public ICollection<ApprovalRecord> ApprovalHistory { get; set; } = new List<ApprovalRecord>();
}
