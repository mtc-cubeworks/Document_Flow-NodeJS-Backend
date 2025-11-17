using DocumentFlow.Application.DTOs.Adjustments;
using DocumentFlow.Application.DTOs.Auth;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using DocumentFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace DocumentFlow.Infrastructure.Services;

public class AdjustmentService : IAdjustmentService
{
    private readonly DocumentFlowDbContext _context;
    private readonly IConfiguration _configuration;
    private const decimal DEFAULT_AUTO_APPROVAL_THRESHOLD = 1000m;

    public AdjustmentService(DocumentFlowDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AdjustmentRequestDto> CreateAdjustmentAsync(CreateAdjustmentRequest request, Guid userId)
    {
        // Generate RFA number
        var count = await _context.AdjustmentRequests.CountAsync();
        var rfaNumber = $"RFA-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D4}";

        var adjustment = new AdjustmentRequest
        {
            Id = Guid.NewGuid(),
            RfaNumber = rfaNumber,
            RequestedById = userId,
            DateRequested = DateTime.UtcNow,
            PurposeOfAdjustment = request.PurposeOfAdjustment,
            DetailsOfAdjustment = request.DetailsOfAdjustment,
            AmountAdjusted = request.AmountAdjusted,
            BusinessManagerId = request.BusinessManagerId,
            Status = AdjustmentStatus.PENDING
        };

        // Auto-approval logic for amounts under threshold
        var thresholdValue = _configuration["BusinessRules:AdjustmentAutoApproval:Threshold"];
        var threshold = !string.IsNullOrEmpty(thresholdValue) && decimal.TryParse(thresholdValue, out var parsed)
            ? parsed
            : DEFAULT_AUTO_APPROVAL_THRESHOLD;

        if (adjustment.AmountAdjusted < threshold)
        {
            adjustment.Status = AdjustmentStatus.APPROVED;
            adjustment.ApprovedById = userId; // System auto-approval (using requester ID for now)
            adjustment.ApprovedDate = DateTime.UtcNow;
        }

        _context.AdjustmentRequests.Add(adjustment);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(adjustment.Id) 
               ?? throw new InvalidOperationException("Failed to create adjustment request");
    }

    public async Task<AdjustmentRequestDto?> GetByIdAsync(Guid id)
    {
        var adjustment = await _context.AdjustmentRequests
            .Include(a => a.RequestedBy)
                .ThenInclude(u => u.Department)
            .Include(a => a.BusinessManager)
                .ThenInclude(u => u.Department)
            .Include(a => a.ApprovedBy)
                .ThenInclude(u => u!.Department)
            .FirstOrDefaultAsync(a => a.Id == id);

        return adjustment == null ? null : MapToDto(adjustment);
    }

    public async Task<IEnumerable<AdjustmentRequestDto>> GetAllAsync()
    {
        var adjustments = await _context.AdjustmentRequests
            .Include(a => a.RequestedBy)
                .ThenInclude(u => u.Department)
            .Include(a => a.BusinessManager)
                .ThenInclude(u => u.Department)
            .Include(a => a.ApprovedBy)
                .ThenInclude(u => u!.Department)
            .OrderByDescending(a => a.DateRequested)
            .ToListAsync();

        return adjustments.Select(MapToDto);
    }

    public async Task<IEnumerable<AdjustmentRequestDto>> GetByRequesterAsync(Guid requesterId)
    {
        var adjustments = await _context.AdjustmentRequests
            .Include(a => a.RequestedBy)
                .ThenInclude(u => u.Department)
            .Include(a => a.BusinessManager)
                .ThenInclude(u => u.Department)
            .Include(a => a.ApprovedBy)
                .ThenInclude(u => u!.Department)
            .Where(a => a.RequestedById == requesterId)
            .OrderByDescending(a => a.DateRequested)
            .ToListAsync();

        return adjustments.Select(MapToDto);
    }

    public async Task<IEnumerable<AdjustmentRequestDto>> GetPendingAsync()
    {
        var adjustments = await _context.AdjustmentRequests
            .Include(a => a.RequestedBy)
                .ThenInclude(u => u.Department)
            .Include(a => a.BusinessManager)
                .ThenInclude(u => u.Department)
            .Where(a => a.Status == AdjustmentStatus.PENDING)
            .OrderByDescending(a => a.DateRequested)
            .ToListAsync();

        return adjustments.Select(MapToDto);
    }

    public async Task<AdjustmentRequestDto> ApproveAsync(Guid id, Guid approverId)
    {
        var adjustment = await _context.AdjustmentRequests.FindAsync(id);
        if (adjustment == null)
        {
            throw new KeyNotFoundException($"Adjustment request with ID {id} not found");
        }

        if (adjustment.Status != AdjustmentStatus.PENDING)
        {
            throw new InvalidOperationException($"Cannot approve adjustment in {adjustment.Status} status");
        }

        adjustment.Status = AdjustmentStatus.APPROVED;
        adjustment.ApprovedById = approverId;
        adjustment.ApprovedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id) 
               ?? throw new InvalidOperationException("Failed to retrieve approved adjustment");
    }

    public async Task<AdjustmentRequestDto> RejectAsync(Guid id, Guid approverId, string rejectionReason)
    {
        var adjustment = await _context.AdjustmentRequests.FindAsync(id);
        if (adjustment == null)
        {
            throw new KeyNotFoundException($"Adjustment request with ID {id} not found");
        }

        if (adjustment.Status != AdjustmentStatus.PENDING)
        {
            throw new InvalidOperationException($"Cannot reject adjustment in {adjustment.Status} status");
        }

        adjustment.Status = AdjustmentStatus.REJECTED;
        adjustment.ApprovedById = approverId;
        adjustment.ApprovedDate = DateTime.UtcNow;
        adjustment.RejectionReason = rejectionReason;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id) 
               ?? throw new InvalidOperationException("Failed to retrieve rejected adjustment");
    }

    private static AdjustmentRequestDto MapToDto(AdjustmentRequest adjustment)
    {
        return new AdjustmentRequestDto
        {
            Id = adjustment.Id,
            RfaNumber = adjustment.RfaNumber,
            RequestedById = adjustment.RequestedById,
            DateRequested = adjustment.DateRequested,
            PurposeOfAdjustment = adjustment.PurposeOfAdjustment,
            DetailsOfAdjustment = adjustment.DetailsOfAdjustment,
            AmountAdjusted = adjustment.AmountAdjusted,
            BusinessManagerId = adjustment.BusinessManagerId,
            ApprovedById = adjustment.ApprovedById,
            ApprovedDate = adjustment.ApprovedDate,
            Status = adjustment.Status.ToString(),
            RejectionReason = adjustment.RejectionReason,
            CreatedAt = adjustment.CreatedAt,
            UpdatedAt = adjustment.UpdatedAt,
            RequestedBy = adjustment.RequestedBy == null ? null : MapUserToDto(adjustment.RequestedBy),
            BusinessManager = adjustment.BusinessManager == null ? null : MapUserToDto(adjustment.BusinessManager),
            ApprovedBy = adjustment.ApprovedBy == null ? null : MapUserToDto(adjustment.ApprovedBy)
        };
    }

    private static UserDto MapUserToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            EmployeeId = user.EmployeeId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            DepartmentId = user.DepartmentId,
            Position = user.Position,
            Role = user.Role.ToString(),
            IsActive = user.IsActive
        };
    }
}
