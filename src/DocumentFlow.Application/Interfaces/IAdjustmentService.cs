using DocumentFlow.Application.DTOs.Adjustments;

namespace DocumentFlow.Application.Interfaces;

public interface IAdjustmentService
{
    Task<AdjustmentRequestDto> CreateAdjustmentAsync(CreateAdjustmentRequest request, Guid userId);
    Task<AdjustmentRequestDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<AdjustmentRequestDto>> GetAllAsync();
    Task<IEnumerable<AdjustmentRequestDto>> GetByRequesterAsync(Guid requesterId);
    Task<IEnumerable<AdjustmentRequestDto>> GetPendingAsync();
    Task<AdjustmentRequestDto> ApproveAsync(Guid id, Guid approverId);
    Task<AdjustmentRequestDto> RejectAsync(Guid id, Guid approverId, string rejectionReason);
}
