namespace DocumentFlow.Application.DTOs.Payments;

public class RequisitionForPaymentDto
{
    public Guid Id { get; set; }
    public string RfpNumber { get; set; } = string.Empty;
    public string SeriesCode { get; set; } = string.Empty; // S, U, or G
    public DateTime RequestDate { get; set; }
    public DateTime DateNeeded { get; set; }
    public Guid RequesterId { get; set; }
    public Guid DepartmentId { get; set; }
    public string RequestingDepartment { get; set; } = string.Empty; // Department type enum
    public string PayeeName { get; set; } = string.Empty;
    public string PayeeDetails { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string Particulars { get; set; } = string.Empty; // Purpose of payment from form
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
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
    public int RevisionNumber { get; set; }
    public DateTime? RevisionEffectivityDate { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreatePaymentRequest
{
    public string SeriesCode { get; set; } = string.Empty; // S, U, or G - REQUIRED
    public DateTime DateNeeded { get; set; } // When payment is needed - REQUIRED
    public string RequestingDepartment { get; set; } = string.Empty; // Department type - REQUIRED
    public string PayeeName { get; set; } = string.Empty;
    public string PayeeDetails { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string Particulars { get; set; } = string.Empty; // Purpose of payment from form
    public string Category { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
}

public class CheckVoucherDto
{
    public Guid Id { get; set; }
    public string CvNumber { get; set; } = string.Empty;
    public Guid RfpId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CheckDto
{
    public Guid Id { get; set; }
    public string CheckNumber { get; set; } = string.Empty;
    public Guid CheckVoucherId { get; set; }
    public string Payee { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime IssueDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? ClearedDate { get; set; }
    public string? ReceivedBy { get; set; }
    public DateTime? ReceivedDate { get; set; }
}
