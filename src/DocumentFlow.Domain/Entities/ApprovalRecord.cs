using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class ApprovalRecord : BaseEntity
{
    public Guid ApproverId { get; set; }
    public ApprovalAction Action { get; set; }
    public string Comments { get; set; } = string.Empty;
    public int Level { get; set; }
    public EntityType EntityType { get; set; }
    public Guid EntityId { get; set; }
    public DateTime Timestamp { get; set; }

    // Navigation properties
    public User Approver { get; set; } = null!;
}
