using DocumentFlow.Application.DTOs.CashAdvances;

namespace DocumentFlow.Application.Interfaces;

public interface ICashAdvanceAgreementService
{
    Task<IEnumerable<CashAdvanceAgreementDto>> GetAllAsync();
    Task<CashAdvanceAgreementDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<CashAdvanceAgreementDto>> GetByEmployeeAsync(Guid employeeId);
    Task<IEnumerable<CashAdvanceAgreementDto>> GetPendingApprovalAsync();
    Task<IEnumerable<CashAdvanceAgreementDto>> GetActiveAgreementsAsync();
    Task<CashAdvanceAgreementDto> CreateAsync(CreateCashAdvanceAgreementRequest request);
    Task<CashAdvanceAgreementDto> UpdateAsync(Guid id, UpdateCashAdvanceAgreementRequest request);
    Task DeleteAsync(Guid id);
    Task<CashAdvanceAgreementDto> SubmitAsync(Guid id);
    Task<CashAdvanceAgreementDto> ApproveAsync(Guid id, ApproveCashAdvanceAgreementRequest request);
    Task<CashAdvanceAgreementDto> RejectAsync(Guid id, RejectCashAdvanceAgreementRequest request);
    Task<CashAdvanceAgreementDto> DisburseAsync(Guid id, DisburseCashAdvanceRequest request);
    Task<CashAdvanceAgreementDto> UpdateRepaymentAsync(Guid id, UpdateRepaymentRequest request);
    Task<CashAdvanceAgreementDto> CompleteAsync(Guid id);
    Task<CashAdvanceAgreementDto> CancelAsync(Guid id, string reason);
}
