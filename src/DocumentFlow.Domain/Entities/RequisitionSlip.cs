using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class RequisitionSlip : BaseEntity
{
    public string RequisitionNumber { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public Guid RequesterId { get; set; }
    public Guid DepartmentId { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public RequisitionStatus Status { get; set; }
    public int CurrentApprovalLevel { get; set; }

    // Navigation properties
    public User Requester { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public ICollection<RequestItem> Items { get; set; } = new List<RequestItem>();
    public ICollection<ApprovalRecord> ApprovalHistory { get; set; } = new List<ApprovalRecord>();
}
