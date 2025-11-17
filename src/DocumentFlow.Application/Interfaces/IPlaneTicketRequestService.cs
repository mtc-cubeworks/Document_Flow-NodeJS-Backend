using DocumentFlow.Application.DTOs.PlaneTickets;

namespace DocumentFlow.Application.Interfaces;

public interface IPlaneTicketRequestService
{
    Task<IEnumerable<PlaneTicketRequestDto>> GetAllAsync();
    Task<PlaneTicketRequestDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<PlaneTicketRequestDto>> GetPendingApprovalAsync();
    Task<IEnumerable<PlaneTicketRequestDto>> GetByPreparedByAsync(Guid preparedById);
    Task<PlaneTicketRequestDto> CreateAsync(CreatePlaneTicketRequestRequest request);
    Task<PlaneTicketRequestDto> UpdateAsync(Guid id, UpdatePlaneTicketRequestRequest request);
    Task DeleteAsync(Guid id);
    Task<PlaneTicketRequestDto> SubmitAsync(Guid id);
    Task<PlaneTicketRequestDto> ApproveAsync(Guid id, ApprovePlaneTicketRequestRequest request);
    Task<PlaneTicketRequestDto> RejectAsync(Guid id, RejectPlaneTicketRequestRequest request);
    Task<PlaneTicketRequestDto> MarkAsBookedAsync(Guid id, BookPlaneTicketRequest request);
    Task<PlaneTicketRequestDto> CancelAsync(Guid id, string reason);
}
