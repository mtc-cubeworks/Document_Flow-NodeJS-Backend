using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class CheckVoucher : BaseEntity
{
    public string CvNumber { get; set; } = string.Empty;
    public Guid RfpId { get; set; }
    public decimal Amount { get; set; }
    public Guid PreparedById { get; set; }
    public Guid? CheckedById { get; set; }
    public Guid? ApprovedById { get; set; }
    public CVStatus Status { get; set; }
    public DateTime IssueDate { get; set; }

    // Navigation properties
    public RequisitionForPayment Rfp { get; set; } = null!;
    public User PreparedBy { get; set; } = null!;
    public User? CheckedBy { get; set; }
    public User? ApprovedBy { get; set; }
    public Check? Check { get; set; }
}
