using DocumentFlow.Domain.Common;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Entities;

public class CashAdvanceAgreement : BaseEntity
{
    // Employee Information
    public Guid EmployeeId { get; set; }
    public User Employee { get; set; } = null!;
    public string EmployeeName { get; set; } = string.Empty;
    
    // Agreement Details
    public string AgreementNumber { get; set; } = string.Empty;
    public decimal CashAdvanceAmount { get; set; }
    public decimal RepaymentAmount { get; set; }
    public string? RepaymentTerms { get; set; }
    public DateTime SignedDate { get; set; }
    
    // Workflow Fields
    public CashAdvanceStatus Status { get; set; } = CashAdvanceStatus.DRAFT;
    public Guid? ApprovedById { get; set; }
    public User? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? RejectionReason { get; set; }
    
    // Disbursement Details
    public DateTime? DisbursementDate { get; set; }
    public string? DisbursementMethod { get; set; }
    public string? DisbursementReference { get; set; }
    
    // Repayment Tracking
    public decimal? AmountRepaid { get; set; }
    public decimal? RemainingBalance { get; set; }
    public DateTime? CompletionDate { get; set; }
    
    // Additional Information
    public string? Purpose { get; set; }
    public string? Notes { get; set; }
}
