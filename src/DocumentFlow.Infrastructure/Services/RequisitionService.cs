using DocumentFlow.Application.DTOs.Requisitions;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using DocumentFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocumentFlow.Infrastructure.Services;

public class RequisitionService : IRequisitionService
{
    private readonly DocumentFlowDbContext _context;

    public RequisitionService(DocumentFlowDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RequisitionSlipDto>> GetAllRequisitionsAsync()
    {
        var requisitions = await _context.RequisitionSlips
            .Include(r => r.Requester)
                .ThenInclude(u => u.Department)
            .Include(r => r.Items)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return requisitions.Select(MapToDto);
    }

    public async Task<RequisitionSlipDto?> GetRequisitionByIdAsync(Guid id)
    {
        var requisition = await _context.RequisitionSlips
            .Include(r => r.Requester)
                .ThenInclude(u => u.Department)
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id);

        return requisition == null ? null : MapToDto(requisition);
    }

    public async Task<RequisitionSlipDto> CreateRequisitionAsync(CreateRequisitionRequest request, Guid userId)
    {
        // Validate requester exists
        var requester = await _context.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (requester == null)
        {
            throw new UnauthorizedAccessException("User not found");
        }

        // Generate requisition number (simple timestamp-based)
        var requisitionNumber = $"REQ-{DateTime.UtcNow:yyyyMMddHHmmss}";

        var requisition = new RequisitionSlip
        {
            Id = Guid.NewGuid(),
            RequisitionNumber = requisitionNumber,
            RequesterId = userId,
            DepartmentId = request.DepartmentId,
            Purpose = request.Purpose,
            RequestDate = DateTime.UtcNow,
            Status = RequisitionStatus.DRAFT,
            CurrentApprovalLevel = 0,
            Items = request.Items.Select(item => new RequestItem
            {
                Id = Guid.NewGuid(),
                Description = item.Description,
                Quantity = item.Quantity,
                Unit = item.Unit,
                EstimatedCost = item.EstimatedCost,
                Specification = item.Specification
            }).ToList()
        };

        _context.RequisitionSlips.Add(requisition);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        return (await GetRequisitionByIdAsync(requisition.Id))!;
    }

    public async Task<RequisitionSlipDto> UpdateRequisitionAsync(Guid id, CreateRequisitionRequest request)
    {
        var requisition = await _context.RequisitionSlips
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (requisition == null)
        {
            throw new KeyNotFoundException($"Requisition with ID {id} not found");
        }

        // Only allow updates if in DRAFT status
        if (requisition.Status != RequisitionStatus.DRAFT)
        {
            throw new InvalidOperationException("Only draft requisitions can be updated");
        }

        requisition.Purpose = request.Purpose;
        requisition.DepartmentId = request.DepartmentId;

        // Update items - remove old ones and add new ones
        _context.RequestItems.RemoveRange(requisition.Items);
        requisition.Items = request.Items.Select(item => new RequestItem
        {
            Id = Guid.NewGuid(),
            RequisitionSlipId = requisition.Id,
            Description = item.Description,
            Quantity = item.Quantity,
            Unit = item.Unit,
            EstimatedCost = item.EstimatedCost,
            Specification = item.Specification
        }).ToList();

        await _context.SaveChangesAsync();

        return (await GetRequisitionByIdAsync(requisition.Id))!;
    }

    public async Task<RequisitionSlipDto> SubmitRequisitionAsync(Guid id)
    {
        var requisition = await _context.RequisitionSlips
            .Include(r => r.Requester)
                .ThenInclude(u => u.Department)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (requisition == null)
        {
            throw new KeyNotFoundException($"Requisition with ID {id} not found");
        }

        if (requisition.Status != RequisitionStatus.DRAFT)
        {
            throw new InvalidOperationException("Only draft requisitions can be submitted");
        }

        // Transition to SUBMITTED status
        requisition.Status = RequisitionStatus.SUBMITTED;
        requisition.CurrentApprovalLevel = 1;

        // Create approval record for submission
        var approvalRecord = new ApprovalRecord
        {
            Id = Guid.NewGuid(),
            EntityId = requisition.Id,
            EntityType = EntityType.REQUISITION_SLIP,
            ApproverId = requisition.RequesterId,
            Level = 0,
            Action = ApprovalAction.SUBMITTED,
            Comments = "Requisition submitted for approval",
            Timestamp = DateTime.UtcNow
        };

        _context.ApprovalRecords.Add(approvalRecord);
        await _context.SaveChangesAsync();

        return (await GetRequisitionByIdAsync(requisition.Id))!;
    }

    public async Task<RequisitionSlipDto> ApproveRequisitionAsync(Guid id, Guid approverId, string? comments)
    {
        var requisition = await _context.RequisitionSlips
            .Include(r => r.Requester)
                .ThenInclude(u => u.Department)
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (requisition == null)
        {
            throw new KeyNotFoundException($"Requisition with ID {id} not found");
        }

        if (requisition.Status != RequisitionStatus.SUBMITTED)
        {
            throw new InvalidOperationException("Only submitted requisitions can be approved");
        }

        // Validate approver exists and has proper role
        var approver = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == approverId);

        if (approver == null || !IsApproverRole(approver.Role))
        {
            throw new UnauthorizedAccessException("User is not authorized to approve requisitions");
        }

        // Calculate total amount for approval routing
        var totalAmount = requisition.Items.Sum(i => i.EstimatedCost * i.Quantity);

        // Check if approver has sufficient approval limit
        var approverRecord = await _context.Approvers
            .FirstOrDefaultAsync(a => a.UserId == approverId);

        bool needsHigherApproval = false;
        if (approverRecord != null && totalAmount > approverRecord.ApprovalLimit)
        {
            needsHigherApproval = true;
        }

        // Create approval record
        var approvalRecord = new ApprovalRecord
        {
            Id = Guid.NewGuid(),
            EntityId = requisition.Id,
            EntityType = EntityType.REQUISITION_SLIP,
            ApproverId = approverId,
            Level = requisition.CurrentApprovalLevel,
            Action = ApprovalAction.APPROVED,
            Comments = comments ?? "Approved",
            Timestamp = DateTime.UtcNow
        };

        _context.ApprovalRecords.Add(approvalRecord);

        if (needsHigherApproval)
        {
            // Escalate to next approval level
            requisition.CurrentApprovalLevel++;
        }
        else
        {
            // Final approval - mark as approved
            requisition.Status = RequisitionStatus.APPROVED;
        }

        await _context.SaveChangesAsync();

        return (await GetRequisitionByIdAsync(requisition.Id))!;
    }

    public async Task<RequisitionSlipDto> RejectRequisitionAsync(Guid id, Guid approverId, string comments)
    {
        var requisition = await _context.RequisitionSlips
            .FirstOrDefaultAsync(r => r.Id == id);

        if (requisition == null)
        {
            throw new KeyNotFoundException($"Requisition with ID {id} not found");
        }

        if (requisition.Status != RequisitionStatus.SUBMITTED)
        {
            throw new InvalidOperationException("Only submitted requisitions can be rejected");
        }

        // Validate approver
        var approver = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == approverId);

        if (approver == null || !IsApproverRole(approver.Role))
        {
            throw new UnauthorizedAccessException("User is not authorized to reject requisitions");
        }

        // Create rejection record
        var approvalRecord = new ApprovalRecord
        {
            Id = Guid.NewGuid(),
            EntityId = requisition.Id,
            EntityType = EntityType.REQUISITION_SLIP,
            ApproverId = approverId,
            Level = requisition.CurrentApprovalLevel,
            Action = ApprovalAction.REJECTED,
            Comments = comments,
            Timestamp = DateTime.UtcNow
        };

        _context.ApprovalRecords.Add(approvalRecord);

        // Update requisition status
        requisition.Status = RequisitionStatus.REJECTED;

        await _context.SaveChangesAsync();

        return (await GetRequisitionByIdAsync(requisition.Id))!;
    }

    public async Task DeleteRequisitionAsync(Guid id)
    {
        var requisition = await _context.RequisitionSlips
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (requisition == null)
        {
            throw new KeyNotFoundException($"Requisition with ID {id} not found");
        }

        if (requisition.Status != RequisitionStatus.DRAFT)
        {
            throw new InvalidOperationException("Only draft requisitions can be deleted");
        }

        _context.RequisitionSlips.Remove(requisition);
        await _context.SaveChangesAsync();
    }

    private bool IsApproverRole(UserRole role)
    {
        return role == UserRole.APPROVER ||
               role == UserRole.DEPARTMENT_HEAD ||
               role == UserRole.ACCOUNTING_HEAD ||
               role == UserRole.ADMIN ||
               role == UserRole.SYSTEM_ADMIN;
    }

    private RequisitionSlipDto MapToDto(RequisitionSlip requisition)
    {
        return new RequisitionSlipDto
        {
            Id = requisition.Id,
            RequisitionNumber = requisition.RequisitionNumber,
            RequestDate = requisition.RequestDate,
            RequesterId = requisition.RequesterId,
            DepartmentId = requisition.DepartmentId,
            Purpose = requisition.Purpose,
            Status = requisition.Status.ToString(),
            CurrentApprovalLevel = requisition.CurrentApprovalLevel,
            Items = requisition.Items?.Select(i => new RequestItemDto
            {
                Id = i.Id,
                Description = i.Description,
                Quantity = i.Quantity,
                Unit = i.Unit,
                EstimatedCost = i.EstimatedCost,
                Specification = i.Specification
            }).ToList() ?? new List<RequestItemDto>(),
            Requester = requisition.Requester != null ? new RequesterDto
            {
                Id = requisition.Requester.Id,
                EmployeeId = requisition.Requester.EmployeeId,
                FirstName = requisition.Requester.FirstName,
                LastName = requisition.Requester.LastName,
                Email = requisition.Requester.Email
            } : null,
            Department = requisition.Department != null ? new DepartmentSummaryDto
            {
                Id = requisition.Department.Id,
                DepartmentCode = requisition.Department.DepartmentCode,
                DepartmentName = requisition.Department.DepartmentName
            } : null,
            CreatedAt = requisition.CreatedAt,
            UpdatedAt = requisition.UpdatedAt
        };
    }
}
