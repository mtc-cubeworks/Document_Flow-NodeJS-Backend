using DocumentFlow.Application.DTOs.Payments;

namespace DocumentFlow.Application.Interfaces;

public interface IPaymentService
{
    Task<RequisitionForPaymentDto> CreatePaymentRequestAsync(CreatePaymentRequest request, Guid requesterId);
    Task<IEnumerable<RequisitionForPaymentDto>> GetAllPaymentRequestsAsync();
    Task<RequisitionForPaymentDto?> GetPaymentRequestByIdAsync(Guid id);
    Task<RequisitionForPaymentDto> SubmitPaymentRequestAsync(Guid id);
    Task<RequisitionForPaymentDto> ApprovePaymentRequestAsync(Guid id, Guid approverId, string comments);
    Task<RequisitionForPaymentDto> RejectPaymentRequestAsync(Guid id, Guid approverId, string comments);
    Task<CheckVoucherDto> GenerateCheckVoucherAsync(Guid rfpId, Guid preparedById);
    Task<CheckDto> IssueCheckAsync(Guid cvId, Guid bankAccountId, string checkNumber);
    Task<CheckDto> DisburseCheckAsync(Guid checkId, Guid disbursedById, string receivedBy);
    Task<IEnumerable<CheckVoucherDto>> GetAllCheckVouchersAsync();
    Task<IEnumerable<CheckDto>> GetAllChecksAsync();
}
