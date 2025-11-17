using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class AdjustmentRequest : BaseEntity
{
    public string RfaNumber { get; set; } = string.Empty;
    public Guid RequestedById { get; set; }
    public DateTime DateRequested { get; set; }
    public string PurposeOfAdjustment { get; set; } = string.Empty;
    public string DetailsOfAdjustment { get; set; } = string.Empty;
    public decimal AmountAdjusted { get; set; }
    public Guid BusinessManagerId { get; set; }
    public Guid? ApprovedById { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public AdjustmentStatus Status { get; set; } = AdjustmentStatus.PENDING;
    public string? RejectionReason { get; set; }
    
    // Navigation properties
    public User RequestedBy { get; set; } = null!;
    public User BusinessManager { get; set; } = null!;
    public User? ApprovedBy { get; set; }
}
