using DocumentFlow.Application.DTOs.PersonnelRequests;

namespace DocumentFlow.Application.Interfaces;

public interface IPersonnelRequestService
{
    Task<IEnumerable<PersonnelRequestDto>> GetAllAsync();
    Task<PersonnelRequestDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<PersonnelRequestDto>> GetByDepartmentAsync(Guid departmentId);
    Task<IEnumerable<PersonnelRequestDto>> GetPendingApprovalAsync();
    Task<IEnumerable<PersonnelRequestDto>> GetPendingHRReviewAsync();
    Task<PersonnelRequestDto> CreateAsync(CreatePersonnelRequestRequest request);
    Task<PersonnelRequestDto> UpdateAsync(Guid id, UpdatePersonnelRequestRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<PersonnelRequestDto> SubmitAsync(Guid id);
    Task<PersonnelRequestDto> ReviewAsync(Guid id, ReviewPersonnelRequestRequest request);
    Task<PersonnelRequestDto> ApproveAsync(Guid id, ApprovePersonnelRequestRequest request);
    Task<PersonnelRequestDto> RejectAsync(Guid id, RejectPersonnelRequestRequest request);
    Task<PersonnelRequestDto> MarkAsRecruitingAsync(Guid id);
    Task<PersonnelRequestDto> MarkAsFilledAsync(Guid id);
}
