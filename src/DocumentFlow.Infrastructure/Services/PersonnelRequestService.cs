using DocumentFlow.Application.DTOs.PersonnelRequests;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using DocumentFlow.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace DocumentFlow.Infrastructure.Services;

public class PersonnelRequestService : IPersonnelRequestService
{
    private readonly DocumentFlowDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PersonnelRequestService(
        DocumentFlowDbContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            throw new UnauthorizedAccessException("User not authenticated");
        }
        return userId;
    }

    public async Task<IEnumerable<PersonnelRequestDto>> GetAllAsync()
    {
        var requests = await _context.PersonnelRequests
            .Include(p => p.RequestedBy)
            .Include(p => p.Department)
            .Include(p => p.ReviewedBy)
            .Include(p => p.ApprovedBy)
            .OrderByDescending(p => p.RequestDate)
            .ToListAsync();

        return requests.Select(MapToDto);
    }

    public async Task<PersonnelRequestDto?> GetByIdAsync(Guid id)
    {
        var request = await _context.PersonnelRequests
            .Include(p => p.RequestedBy)
            .Include(p => p.Department)
            .Include(p => p.ReviewedBy)
            .Include(p => p.ApprovedBy)
            .FirstOrDefaultAsync(p => p.Id == id);

        return request == null ? null : MapToDto(request);
    }

    public async Task<IEnumerable<PersonnelRequestDto>> GetByDepartmentAsync(Guid departmentId)
    {
        var requests = await _context.PersonnelRequests
            .Include(p => p.RequestedBy)
            .Include(p => p.Department)
            .Include(p => p.ReviewedBy)
            .Include(p => p.ApprovedBy)
            .Where(p => p.DepartmentId == departmentId)
            .OrderByDescending(p => p.RequestDate)
            .ToListAsync();

        return requests.Select(MapToDto);
    }

    public async Task<IEnumerable<PersonnelRequestDto>> GetPendingApprovalAsync()
    {
        var requests = await _context.PersonnelRequests
            .Include(p => p.RequestedBy)
            .Include(p => p.Department)
            .Include(p => p.ReviewedBy)
            .Include(p => p.ApprovedBy)
            .Where(p => p.Status == PersonnelRequestStatus.PENDING_APPROVAL)
            .OrderBy(p => p.RequestDate)
            .ToListAsync();

        return requests.Select(MapToDto);
    }

    public async Task<IEnumerable<PersonnelRequestDto>> GetPendingHRReviewAsync()
    {
        var requests = await _context.PersonnelRequests
            .Include(p => p.RequestedBy)
            .Include(p => p.Department)
            .Include(p => p.ReviewedBy)
            .Include(p => p.ApprovedBy)
            .Where(p => p.Status == PersonnelRequestStatus.HR_REVIEW)
            .OrderBy(p => p.RequestDate)
            .ToListAsync();

        return requests.Select(MapToDto);
    }

    public async Task<PersonnelRequestDto> CreateAsync(CreatePersonnelRequestRequest request)
    {
        var userId = GetCurrentUserId();
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            throw new UnauthorizedAccessException("User not found");
        }

        var requestNumber = await GenerateRequestNumberAsync();

        var personnelRequest = new PersonnelRequest
        {
            RequestNumber = requestNumber,
            RequestDate = DateTime.UtcNow,
            RequestedById = userId,
            DepartmentId = request.DepartmentId,
            
            // Position Details
            PositionTitle = request.PositionTitle,
            NumberOfPositions = request.NumberOfPositions,
            EmploymentType = Enum.Parse<EmploymentType>(request.EmploymentType),
            SalaryRange = string.IsNullOrEmpty(request.SalaryRange) 
                ? null 
                : Enum.Parse<SalaryRange>(request.SalaryRange),
            
            // Job Requirements
            EducationalRequirement = request.EducationalRequirement,
            ExperienceRequired = request.ExperienceRequired,
            SkillsRequired = JsonSerializer.Serialize(request.SkillsRequired),
            
            // Job Description
            JobPurpose = request.JobPurpose,
            KeyResponsibilities = JsonSerializer.Serialize(request.KeyResponsibilities),
            ReportingTo = request.ReportingTo,
            
            // Justification
            ReasonForRequest = request.ReasonForRequest,
            Urgency = Enum.Parse<UrgencyLevel>(request.Urgency),
            ExpectedStartDate = request.ExpectedStartDate,
            
            // Budget
            BudgetApproved = request.BudgetApproved,
            BudgetCode = request.BudgetCode,
            AnnualCost = request.AnnualCost,
            
            Status = PersonnelRequestStatus.DRAFT,
            CurrentApprovalLevel = 0
        };

        _context.PersonnelRequests.Add(personnelRequest);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(personnelRequest.Id))!;
    }

    public async Task<PersonnelRequestDto> UpdateAsync(Guid id, UpdatePersonnelRequestRequest request)
    {
        var personnelRequest = await _context.PersonnelRequests.FindAsync(id);
        if (personnelRequest == null)
        {
            throw new KeyNotFoundException("Personnel request not found");
        }

        if (personnelRequest.Status != PersonnelRequestStatus.DRAFT)
        {
            throw new InvalidOperationException("Can only update draft personnel requests");
        }

        var userId = GetCurrentUserId();
        if (personnelRequest.RequestedById != userId)
        {
            throw new UnauthorizedAccessException("Can only update your own personnel requests");
        }

        // Update fields if provided
        if (request.PositionTitle != null) personnelRequest.PositionTitle = request.PositionTitle;
        if (request.NumberOfPositions.HasValue) personnelRequest.NumberOfPositions = request.NumberOfPositions.Value;
        if (request.EmploymentType != null) personnelRequest.EmploymentType = Enum.Parse<EmploymentType>(request.EmploymentType);
        if (request.SalaryRange != null) personnelRequest.SalaryRange = Enum.Parse<SalaryRange>(request.SalaryRange);
        
        if (request.EducationalRequirement != null) personnelRequest.EducationalRequirement = request.EducationalRequirement;
        if (request.ExperienceRequired != null) personnelRequest.ExperienceRequired = request.ExperienceRequired;
        if (request.SkillsRequired != null) personnelRequest.SkillsRequired = JsonSerializer.Serialize(request.SkillsRequired);
        
        if (request.JobPurpose != null) personnelRequest.JobPurpose = request.JobPurpose;
        if (request.KeyResponsibilities != null) personnelRequest.KeyResponsibilities = JsonSerializer.Serialize(request.KeyResponsibilities);
        if (request.ReportingTo != null) personnelRequest.ReportingTo = request.ReportingTo;
        
        if (request.ReasonForRequest != null) personnelRequest.ReasonForRequest = request.ReasonForRequest;
        if (request.Urgency != null) personnelRequest.Urgency = Enum.Parse<UrgencyLevel>(request.Urgency);
        if (request.ExpectedStartDate.HasValue) personnelRequest.ExpectedStartDate = request.ExpectedStartDate;
        
        if (request.BudgetApproved.HasValue) personnelRequest.BudgetApproved = request.BudgetApproved.Value;
        if (request.BudgetCode != null) personnelRequest.BudgetCode = request.BudgetCode;
        if (request.AnnualCost.HasValue) personnelRequest.AnnualCost = request.AnnualCost;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(personnelRequest.Id))!;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var personnelRequest = await _context.PersonnelRequests.FindAsync(id);
        if (personnelRequest == null)
        {
            return false;
        }

        if (personnelRequest.Status != PersonnelRequestStatus.DRAFT)
        {
            throw new InvalidOperationException("Can only delete draft personnel requests");
        }

        var userId = GetCurrentUserId();
        if (personnelRequest.RequestedById != userId)
        {
            throw new UnauthorizedAccessException("Can only delete your own personnel requests");
        }

        _context.PersonnelRequests.Remove(personnelRequest);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<PersonnelRequestDto> SubmitAsync(Guid id)
    {
        var personnelRequest = await _context.PersonnelRequests.FindAsync(id);
        if (personnelRequest == null)
        {
            throw new KeyNotFoundException("Personnel request not found");
        }

        if (personnelRequest.Status != PersonnelRequestStatus.DRAFT)
        {
            throw new InvalidOperationException("Can only submit draft personnel requests");
        }

        var userId = GetCurrentUserId();
        if (personnelRequest.RequestedById != userId)
        {
            throw new UnauthorizedAccessException("Can only submit your own personnel requests");
        }

        personnelRequest.Status = PersonnelRequestStatus.HR_REVIEW;
        personnelRequest.CurrentApprovalLevel = 1;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(personnelRequest.Id))!;
    }

    public async Task<PersonnelRequestDto> ReviewAsync(Guid id, ReviewPersonnelRequestRequest request)
    {
        var personnelRequest = await _context.PersonnelRequests.FindAsync(id);
        if (personnelRequest == null)
        {
            throw new KeyNotFoundException("Personnel request not found");
        }

        if (personnelRequest.Status != PersonnelRequestStatus.HR_REVIEW)
        {
            throw new InvalidOperationException("Personnel request must be in HR_REVIEW status");
        }

        var userId = GetCurrentUserId();
        
        personnelRequest.Status = PersonnelRequestStatus.PENDING_APPROVAL;
        personnelRequest.ReviewedById = userId;
        personnelRequest.ReviewedDate = DateTime.UtcNow;
        personnelRequest.CurrentApprovalLevel = 2;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(personnelRequest.Id))!;
    }

    public async Task<PersonnelRequestDto> ApproveAsync(Guid id, ApprovePersonnelRequestRequest request)
    {
        var personnelRequest = await _context.PersonnelRequests.FindAsync(id);
        if (personnelRequest == null)
        {
            throw new KeyNotFoundException("Personnel request not found");
        }

        if (personnelRequest.Status != PersonnelRequestStatus.PENDING_APPROVAL)
        {
            throw new InvalidOperationException("Personnel request must be pending approval");
        }

        var userId = GetCurrentUserId();
        
        personnelRequest.Status = PersonnelRequestStatus.APPROVED;
        personnelRequest.ApprovedById = userId;
        personnelRequest.ApprovedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(personnelRequest.Id))!;
    }

    public async Task<PersonnelRequestDto> RejectAsync(Guid id, RejectPersonnelRequestRequest request)
    {
        var personnelRequest = await _context.PersonnelRequests.FindAsync(id);
        if (personnelRequest == null)
        {
            throw new KeyNotFoundException("Personnel request not found");
        }

        if (personnelRequest.Status != PersonnelRequestStatus.HR_REVIEW && 
            personnelRequest.Status != PersonnelRequestStatus.PENDING_APPROVAL)
        {
            throw new InvalidOperationException("Personnel request must be pending review or approval");
        }

        var userId = GetCurrentUserId();
        
        personnelRequest.Status = PersonnelRequestStatus.REJECTED;
        personnelRequest.ApprovedById = userId;
        personnelRequest.ApprovedDate = DateTime.UtcNow;
        personnelRequest.RejectionReason = request.Reason;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(personnelRequest.Id))!;
    }

    public async Task<PersonnelRequestDto> MarkAsRecruitingAsync(Guid id)
    {
        var personnelRequest = await _context.PersonnelRequests.FindAsync(id);
        if (personnelRequest == null)
        {
            throw new KeyNotFoundException("Personnel request not found");
        }

        if (personnelRequest.Status != PersonnelRequestStatus.APPROVED)
        {
            throw new InvalidOperationException("Personnel request must be approved");
        }

        personnelRequest.Status = PersonnelRequestStatus.RECRUITING;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(personnelRequest.Id))!;
    }

    public async Task<PersonnelRequestDto> MarkAsFilledAsync(Guid id)
    {
        var personnelRequest = await _context.PersonnelRequests.FindAsync(id);
        if (personnelRequest == null)
        {
            throw new KeyNotFoundException("Personnel request not found");
        }

        if (personnelRequest.Status != PersonnelRequestStatus.RECRUITING)
        {
            throw new InvalidOperationException("Personnel request must be in recruiting status");
        }

        personnelRequest.Status = PersonnelRequestStatus.FILLED;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(personnelRequest.Id))!;
    }

    private async Task<string> GenerateRequestNumberAsync()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var requestNumber = $"PR-{timestamp}";

        // Ensure uniqueness
        var exists = await _context.PersonnelRequests.AnyAsync(p => p.RequestNumber == requestNumber);
        if (exists)
        {
            requestNumber = $"PR-{timestamp}-{Guid.NewGuid().ToString("N").Substring(0, 4)}";
        }

        return requestNumber;
    }

    private PersonnelRequestDto MapToDto(PersonnelRequest request)
    {
        return new PersonnelRequestDto
        {
            Id = request.Id,
            RequestNumber = request.RequestNumber,
            RequestDate = request.RequestDate,
            RequestedById = request.RequestedById,
            DepartmentId = request.DepartmentId,
            
            // Position Details
            PositionTitle = request.PositionTitle,
            NumberOfPositions = request.NumberOfPositions,
            EmploymentType = request.EmploymentType.ToString(),
            SalaryRange = request.SalaryRange?.ToString(),
            
            // Job Requirements
            EducationalRequirement = request.EducationalRequirement,
            ExperienceRequired = request.ExperienceRequired,
            SkillsRequired = JsonSerializer.Deserialize<List<string>>(request.SkillsRequired) ?? new List<string>(),
            
            // Job Description
            JobPurpose = request.JobPurpose,
            KeyResponsibilities = JsonSerializer.Deserialize<List<string>>(request.KeyResponsibilities) ?? new List<string>(),
            ReportingTo = request.ReportingTo,
            
            // Justification
            ReasonForRequest = request.ReasonForRequest,
            Urgency = request.Urgency.ToString(),
            ExpectedStartDate = request.ExpectedStartDate,
            
            // Budget
            BudgetApproved = request.BudgetApproved,
            BudgetCode = request.BudgetCode,
            AnnualCost = request.AnnualCost,
            
            // Approvals
            ReviewedById = request.ReviewedById,
            ReviewedDate = request.ReviewedDate,
            ApprovedById = request.ApprovedById,
            ApprovedDate = request.ApprovedDate,
            RejectionReason = request.RejectionReason,
            
            Status = request.Status.ToString(),
            CurrentApprovalLevel = request.CurrentApprovalLevel,
            CreatedAt = request.CreatedAt,
            UpdatedAt = request.UpdatedAt,
            
            // Navigation
            RequestedBy = request.RequestedBy == null ? null : new UserSummaryDto
            {
                Id = request.RequestedBy.Id,
                EmployeeId = request.RequestedBy.EmployeeId,
                FirstName = request.RequestedBy.FirstName,
                LastName = request.RequestedBy.LastName,
                Email = request.RequestedBy.Email
            },
            Department = request.Department == null ? null : new DepartmentSummaryDto
            {
                Id = request.Department.Id,
                DepartmentCode = request.Department.DepartmentCode,
                DepartmentName = request.Department.DepartmentName
            },
            ReviewedBy = request.ReviewedBy == null ? null : new UserSummaryDto
            {
                Id = request.ReviewedBy.Id,
                EmployeeId = request.ReviewedBy.EmployeeId,
                FirstName = request.ReviewedBy.FirstName,
                LastName = request.ReviewedBy.LastName,
                Email = request.ReviewedBy.Email
            },
            ApprovedBy = request.ApprovedBy == null ? null : new UserSummaryDto
            {
                Id = request.ApprovedBy.Id,
                EmployeeId = request.ApprovedBy.EmployeeId,
                FirstName = request.ApprovedBy.FirstName,
                LastName = request.ApprovedBy.LastName,
                Email = request.ApprovedBy.Email
            }
        };
    }
}
