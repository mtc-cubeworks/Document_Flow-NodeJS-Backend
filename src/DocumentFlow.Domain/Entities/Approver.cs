using DocumentFlow.Domain.Common;

namespace DocumentFlow.Domain.Entities;

public class Approver : BaseEntity
{
    public Guid UserId { get; set; }
    public int Level { get; set; }
    public decimal ApprovalLimit { get; set; }
    public bool CanApproveRequisitions { get; set; }
    public bool CanApprovePayments { get; set; }
    public Guid? DelegateToId { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public User? DelegateTo { get; set; }
}
