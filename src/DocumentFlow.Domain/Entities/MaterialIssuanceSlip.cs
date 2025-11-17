using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class MaterialIssuanceSlip : BaseEntity
{
    public string MisNumber { get; set; } = string.Empty;
    public string ChargedTo { get; set; } = string.Empty;
    public string ProjectNumber { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public Guid IssuedById { get; set; }
    public Guid? ApprovedById { get; set; }
    public Guid? ReceivedById { get; set; }
    public Guid DepartmentId { get; set; }
    public MaterialIssuanceStatus Status { get; set; } = MaterialIssuanceStatus.PENDING;
    public DateTime? ApprovedDate { get; set; }
    public DateTime? IssuedDate { get; set; }
    public string? Remarks { get; set; }
    
    // Navigation properties
    public User IssuedBy { get; set; } = null!;
    public User? ApprovedBy { get; set; }
    public User? ReceivedBy { get; set; }
    public Department Department { get; set; } = null!;
    public ICollection<MaterialItem> Items { get; set; } = new List<MaterialItem>();
}
