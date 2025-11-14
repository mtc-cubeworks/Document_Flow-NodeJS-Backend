using DocumentFlow.Application.DTOs.Requisitions;

namespace DocumentFlow.Application.Interfaces;

public interface IRequisitionService
{
    Task<RequisitionSlipDto> CreateRequisitionAsync(CreateRequisitionRequest request, Guid requesterId);
    Task<IEnumerable<RequisitionSlipDto>> GetAllRequisitionsAsync();
    Task<RequisitionSlipDto?> GetRequisitionByIdAsync(Guid id);
    Task<RequisitionSlipDto> SubmitRequisitionAsync(Guid id);
    Task<RequisitionSlipDto> ApproveRequisitionAsync(Guid id, Guid approverId, string comments);
    Task<RequisitionSlipDto> RejectRequisitionAsync(Guid id, Guid approverId, string comments);
    Task<RequisitionSlipDto> UpdateRequisitionAsync(Guid id, CreateRequisitionRequest request);
    Task DeleteRequisitionAsync(Guid id);
}
