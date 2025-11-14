using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class RequisitionForPayment : BaseEntity
{
    public string RfpNumber { get; set; } = string.Empty;
    public string SeriesCode { get; set; } = string.Empty; // S, U, or G
    public DateTime RequestDate { get; set; }
    public DateTime DateNeeded { get; set; }
    public Guid RequesterId { get; set; }
    public Guid DepartmentId { get; set; }
    public DepartmentType RequestingDepartment { get; set; }
    public string PayeeName { get; set; } = string.Empty;
    public string PayeeDetails { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Purpose { get; set; } = string.Empty; // Keeping for backward compatibility
    public string Particulars { get; set; } = string.Empty; // Purpose of payment (from form)
    public PaymentCategory Category { get; set; }
    public PaymentStatus Status { get; set; }
    public string? CheckNumber { get; set; }
    public int CurrentApprovalLevel { get; set; }
    
    // Requisition tracking
    public Guid? RequisitionedById { get; set; }
    public DateTime? RequisitionedDate { get; set; }
    
    // Business Manager approval
    public Guid? BusinessManagerApprovedId { get; set; }
    public DateTime? BusinessManagerApprovedDate { get; set; }
    
    // Processing dates
    public DateTime? AccountingDateClerkIssued { get; set; }
    public DateTime? TreasuryDateReleased { get; set; }
    
    // Version tracking
    public int RevisionNumber { get; set; } = 0;
    public DateTime? RevisionEffectivityDate { get; set; }

    // Navigation properties
    public User Requester { get; set; } = null!;
    public User? RequisitionedBy { get; set; }
    public User? BusinessManagerApproved { get; set; }
    public Department Department { get; set; } = null!;
    public ICollection<Document> Documents { get; set; } = new List<Document>();
    public ICollection<ApprovalRecord> ApprovalHistory { get; set; } = new List<ApprovalRecord>();
    public CheckVoucher? CheckVoucher { get; set; }
}
