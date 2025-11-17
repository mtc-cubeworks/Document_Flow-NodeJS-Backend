using DocumentFlow.Application.DTOs.Departments;
using DocumentFlow.Application.DTOs.MaterialIssuance;
using DocumentFlow.Application.DTOs.Users;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using DocumentFlow.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DocumentFlow.Infrastructure.Services;

public class MaterialIssuanceService : IMaterialIssuanceService
{
    private readonly DocumentFlowDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public MaterialIssuanceService(
        DocumentFlowDbContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("User not authenticated");
        }
        return userId;
    }

    public async Task<IEnumerable<MaterialIssuanceSlipDto>> GetAllAsync()
    {
        var slips = await _context.MaterialIssuanceSlips
            .Include(m => m.IssuedBy)
            .Include(m => m.ApprovedBy)
            .Include(m => m.ReceivedBy)
            .Include(m => m.Department)
            .Include(m => m.Items)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        return slips.Select(MapToDto);
    }

    public async Task<MaterialIssuanceSlipDto?> GetByIdAsync(Guid id)
    {
        var slip = await _context.MaterialIssuanceSlips
            .Include(m => m.IssuedBy)
            .Include(m => m.ApprovedBy)
            .Include(m => m.ReceivedBy)
            .Include(m => m.Department)
            .Include(m => m.Items)
            .FirstOrDefaultAsync(m => m.Id == id);

        return slip == null ? null : MapToDto(slip);
    }

    public async Task<IEnumerable<MaterialIssuanceSlipDto>> GetByDepartmentAsync(Guid departmentId)
    {
        var slips = await _context.MaterialIssuanceSlips
            .Include(m => m.IssuedBy)
            .Include(m => m.ApprovedBy)
            .Include(m => m.ReceivedBy)
            .Include(m => m.Department)
            .Include(m => m.Items)
            .Where(m => m.DepartmentId == departmentId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        return slips.Select(MapToDto);
    }

    public async Task<IEnumerable<MaterialIssuanceSlipDto>> GetPendingAsync()
    {
        var slips = await _context.MaterialIssuanceSlips
            .Include(m => m.IssuedBy)
            .Include(m => m.ApprovedBy)
            .Include(m => m.ReceivedBy)
            .Include(m => m.Department)
            .Include(m => m.Items)
            .Where(m => m.Status == MaterialIssuanceStatus.PENDING)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        return slips.Select(MapToDto);
    }

    public async Task<MaterialIssuanceSlipDto> CreateAsync(CreateMaterialIssuanceRequest request)
    {
        var userId = GetCurrentUserId();
        
        var slip = new MaterialIssuanceSlip
        {
            MisNumber = GenerateMisNumber(),
            ChargedTo = request.ChargedTo,
            ProjectNumber = request.ProjectNumber,
            Date = request.Date,
            IssuedById = userId,
            DepartmentId = request.DepartmentId,
            Status = MaterialIssuanceStatus.PENDING,
            Remarks = request.Remarks,
            Items = request.Items.Select(i => new MaterialItem
            {
                Description = i.Description,
                UOM = i.UOM,
                RequiredQuantity = i.RequiredQuantity,
                IssuedQuantity = 0,
                Remarks = i.Remarks
            }).ToList()
        };

        _context.MaterialIssuanceSlips.Add(slip);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(slip.Id))!;
    }

    public async Task<MaterialIssuanceSlipDto> ApproveAsync(Guid id, ApproveMaterialIssuanceRequest request)
    {
        var userId = GetCurrentUserId();
        var slip = await _context.MaterialIssuanceSlips
            .Include(m => m.Items)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (slip == null)
        {
            throw new KeyNotFoundException($"Material issuance slip with ID {id} not found");
        }

        if (slip.Status != MaterialIssuanceStatus.PENDING)
        {
            throw new InvalidOperationException($"Cannot approve material issuance slip with status {slip.Status}");
        }

        slip.Status = MaterialIssuanceStatus.APPROVED;
        slip.ApprovedById = userId;
        slip.ApprovedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(slip.Id))!;
    }

    public async Task<MaterialIssuanceSlipDto> RejectAsync(Guid id, RejectMaterialIssuanceRequest request)
    {
        var slip = await _context.MaterialIssuanceSlips
            .FirstOrDefaultAsync(m => m.Id == id);

        if (slip == null)
        {
            throw new KeyNotFoundException($"Material issuance slip with ID {id} not found");
        }

        if (slip.Status != MaterialIssuanceStatus.PENDING)
        {
            throw new InvalidOperationException($"Cannot reject material issuance slip with status {slip.Status}");
        }

        slip.Status = MaterialIssuanceStatus.REJECTED;
        slip.Remarks = request.Reason;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(slip.Id))!;
    }

    public async Task<MaterialIssuanceSlipDto> IssueAsync(Guid id, IssueMaterialRequest request)
    {
        var userId = GetCurrentUserId();
        var slip = await _context.MaterialIssuanceSlips
            .Include(m => m.Items)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (slip == null)
        {
            throw new KeyNotFoundException($"Material issuance slip with ID {id} not found");
        }

        if (slip.Status != MaterialIssuanceStatus.APPROVED)
        {
            throw new InvalidOperationException($"Cannot issue material from slip with status {slip.Status}. Must be APPROVED first.");
        }

        // Update issued quantities for each item
        foreach (var issueItem in request.Items)
        {
            var item = slip.Items.FirstOrDefault(i => i.Id == issueItem.ItemId);
            if (item != null)
            {
                item.IssuedQuantity = issueItem.IssuedQuantity;
            }
        }

        slip.Status = MaterialIssuanceStatus.ISSUED;
        slip.IssuedDate = DateTime.UtcNow;
        slip.ReceivedById = userId; // Assuming the person issuing is also the receiver

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(slip.Id))!;
    }

    private string GenerateMisNumber()
    {
        return $"MIS-{DateTime.UtcNow:yyyyMMddHHmmss}";
    }

    private MaterialIssuanceSlipDto MapToDto(MaterialIssuanceSlip slip)
    {
        return new MaterialIssuanceSlipDto
        {
            Id = slip.Id,
            MisNumber = slip.MisNumber,
            ChargedTo = slip.ChargedTo,
            ProjectNumber = slip.ProjectNumber,
            Date = slip.Date,
            IssuedById = slip.IssuedById,
            ApprovedById = slip.ApprovedById,
            ReceivedById = slip.ReceivedById,
            DepartmentId = slip.DepartmentId,
            Status = slip.Status,
            ApprovedDate = slip.ApprovedDate,
            IssuedDate = slip.IssuedDate,
            Remarks = slip.Remarks,
            CreatedAt = slip.CreatedAt,
            UpdatedAt = slip.UpdatedAt,
            IssuedBy = slip.IssuedBy != null ? new UserDto
            {
                Id = slip.IssuedBy.Id,
                Email = slip.IssuedBy.Email,
                EmployeeId = slip.IssuedBy.EmployeeId,
                FirstName = slip.IssuedBy.FirstName,
                LastName = slip.IssuedBy.LastName,
                Position = slip.IssuedBy.Position,
                Role = slip.IssuedBy.Role,
                DepartmentId = slip.IssuedBy.DepartmentId,
                IsActive = slip.IssuedBy.IsActive,
                CreatedAt = slip.IssuedBy.CreatedAt,
                UpdatedAt = slip.IssuedBy.UpdatedAt
            } : null,
            ApprovedBy = slip.ApprovedBy != null ? new UserDto
            {
                Id = slip.ApprovedBy.Id,
                Email = slip.ApprovedBy.Email,
                EmployeeId = slip.ApprovedBy.EmployeeId,
                FirstName = slip.ApprovedBy.FirstName,
                LastName = slip.ApprovedBy.LastName,
                Position = slip.ApprovedBy.Position,
                Role = slip.ApprovedBy.Role,
                DepartmentId = slip.ApprovedBy.DepartmentId,
                IsActive = slip.ApprovedBy.IsActive,
                CreatedAt = slip.ApprovedBy.CreatedAt,
                UpdatedAt = slip.ApprovedBy.UpdatedAt
            } : null,
            ReceivedBy = slip.ReceivedBy != null ? new UserDto
            {
                Id = slip.ReceivedBy.Id,
                Email = slip.ReceivedBy.Email,
                EmployeeId = slip.ReceivedBy.EmployeeId,
                FirstName = slip.ReceivedBy.FirstName,
                LastName = slip.ReceivedBy.LastName,
                Position = slip.ReceivedBy.Position,
                Role = slip.ReceivedBy.Role,
                DepartmentId = slip.ReceivedBy.DepartmentId,
                IsActive = slip.ReceivedBy.IsActive,
                CreatedAt = slip.ReceivedBy.CreatedAt,
                UpdatedAt = slip.ReceivedBy.UpdatedAt
            } : null,
            Department = slip.Department != null ? new DepartmentDto
            {
                Id = slip.Department.Id,
                DepartmentCode = slip.Department.DepartmentCode,
                DepartmentName = slip.Department.DepartmentName,
                DepartmentType = slip.Department.DepartmentType,
                HeadOfDepartmentId = slip.Department.HeadOfDepartmentId,
                CostCenter = slip.Department.CostCenter,
                BudgetLimit = slip.Department.BudgetLimit,
                CreatedAt = slip.Department.CreatedAt,
                UpdatedAt = slip.Department.UpdatedAt
            } : null,
            Items = slip.Items.Select(i => new MaterialItemDto
            {
                Id = i.Id,
                MaterialIssuanceSlipId = i.MaterialIssuanceSlipId,
                Description = i.Description,
                UOM = i.UOM,
                RequiredQuantity = i.RequiredQuantity,
                IssuedQuantity = i.IssuedQuantity,
                Remarks = i.Remarks,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt
            }).ToList()
        };
    }
}
