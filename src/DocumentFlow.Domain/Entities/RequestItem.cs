using DocumentFlow.Domain.Common;

namespace DocumentFlow.Domain.Entities;

public class RequestItem : BaseEntity
{
    public Guid RequisitionSlipId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public string Specification { get; set; } = string.Empty;

    // Navigation properties
    public RequisitionSlip RequisitionSlip { get; set; } = null!;
}
