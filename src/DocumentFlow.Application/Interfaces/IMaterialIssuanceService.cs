using DocumentFlow.Application.DTOs.MaterialIssuance;

namespace DocumentFlow.Application.Interfaces;

public interface IMaterialIssuanceService
{
    Task<IEnumerable<MaterialIssuanceSlipDto>> GetAllAsync();
    Task<MaterialIssuanceSlipDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<MaterialIssuanceSlipDto>> GetByDepartmentAsync(Guid departmentId);
    Task<IEnumerable<MaterialIssuanceSlipDto>> GetPendingAsync();
    Task<MaterialIssuanceSlipDto> CreateAsync(CreateMaterialIssuanceRequest request);
    Task<MaterialIssuanceSlipDto> ApproveAsync(Guid id, ApproveMaterialIssuanceRequest request);
    Task<MaterialIssuanceSlipDto> RejectAsync(Guid id, RejectMaterialIssuanceRequest request);
    Task<MaterialIssuanceSlipDto> IssueAsync(Guid id, IssueMaterialRequest request);
}
