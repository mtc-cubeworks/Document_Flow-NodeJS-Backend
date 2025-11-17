using DocumentFlow.Application.DTOs.PersonnelRequests;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Application.DTOs.CashAdvances;

public class CashAdvanceAgreementDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public UserSummaryDto? Employee { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string AgreementNumber { get; set; } = string.Empty;
    public decimal CashAdvanceAmount { get; set; }
    public decimal RepaymentAmount { get; set; }
    public string? RepaymentTerms { get; set; }
    public DateTime SignedDate { get; set; }
    public CashAdvanceStatus Status { get; set; }
    public Guid? ApprovedById { get; set; }
    public UserSummaryDto? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime? DisbursementDate { get; set; }
    public string? DisbursementMethod { get; set; }
    public string? DisbursementReference { get; set; }
    public decimal? AmountRepaid { get; set; }
    public decimal? RemainingBalance { get; set; }
    public DateTime? CompletionDate { get; set; }
    public string? Purpose { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateCashAdvanceAgreementRequest
{
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public decimal CashAdvanceAmount { get; set; }
    public decimal RepaymentAmount { get; set; }
    public string? RepaymentTerms { get; set; }
    public DateTime SignedDate { get; set; }
    public string? Purpose { get; set; }
    public string? Notes { get; set; }
}

public class UpdateCashAdvanceAgreementRequest
{
    public string? EmployeeName { get; set; }
    public decimal? CashAdvanceAmount { get; set; }
    public decimal? RepaymentAmount { get; set; }
    public string? RepaymentTerms { get; set; }
    public DateTime? SignedDate { get; set; }
    public string? Purpose { get; set; }
    public string? Notes { get; set; }
}

public class ApproveCashAdvanceAgreementRequest
{
    public string? Comments { get; set; }
}

public class RejectCashAdvanceAgreementRequest
{
    public string Reason { get; set; } = string.Empty;
}

public class DisburseCashAdvanceRequest
{
    public DateTime DisbursementDate { get; set; }
    public string DisbursementMethod { get; set; } = string.Empty;
    public string? DisbursementReference { get; set; }
}

public class UpdateRepaymentRequest
{
    public decimal AmountRepaid { get; set; }
}
