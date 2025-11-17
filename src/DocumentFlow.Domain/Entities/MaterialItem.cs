using DocumentFlow.Domain.Common;

namespace DocumentFlow.Domain.Entities;

public class MaterialItem : BaseEntity
{
    public Guid MaterialIssuanceSlipId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string UOM { get; set; } = string.Empty; // Unit of Measure
    public decimal RequiredQuantity { get; set; }
    public decimal IssuedQuantity { get; set; }
    public string? Remarks { get; set; }
    
    // Navigation properties
    public MaterialIssuanceSlip MaterialIssuanceSlip { get; set; } = null!;
}
