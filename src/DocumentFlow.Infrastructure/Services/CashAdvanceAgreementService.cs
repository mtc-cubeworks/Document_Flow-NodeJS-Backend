using DocumentFlow.Application.DTOs.CashAdvances;
using DocumentFlow.Application.DTOs.PersonnelRequests;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using DocumentFlow.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DocumentFlow.Infrastructure.Services;

public class CashAdvanceAgreementService : ICashAdvanceAgreementService
{
    private readonly DocumentFlowDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CashAdvanceAgreementService(
        DocumentFlowDbContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException("User not authenticated"));
    }

    public async Task<IEnumerable<CashAdvanceAgreementDto>> GetAllAsync()
    {
        var agreements = await _context.CashAdvanceAgreements
            .Include(c => c.Employee)
            .Include(c => c.ApprovedBy)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return agreements.Select(MapToDto);
    }

    public async Task<CashAdvanceAgreementDto?> GetByIdAsync(Guid id)
    {
        var agreement = await _context.CashAdvanceAgreements
            .Include(c => c.Employee)
            .Include(c => c.ApprovedBy)
            .FirstOrDefaultAsync(c => c.Id == id);

        return agreement == null ? null : MapToDto(agreement);
    }

    public async Task<IEnumerable<CashAdvanceAgreementDto>> GetByEmployeeAsync(Guid employeeId)
    {
        var agreements = await _context.CashAdvanceAgreements
            .Include(c => c.Employee)
            .Include(c => c.ApprovedBy)
            .Where(c => c.EmployeeId == employeeId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return agreements.Select(MapToDto);
    }

    public async Task<IEnumerable<CashAdvanceAgreementDto>> GetPendingApprovalAsync()
    {
        var agreements = await _context.CashAdvanceAgreements
            .Include(c => c.Employee)
            .Include(c => c.ApprovedBy)
            .Where(c => c.Status == CashAdvanceStatus.SUBMITTED)
            .OrderBy(c => c.SignedDate)
            .ToListAsync();

        return agreements.Select(MapToDto);
    }

    public async Task<IEnumerable<CashAdvanceAgreementDto>> GetActiveAgreementsAsync()
    {
        var agreements = await _context.CashAdvanceAgreements
            .Include(c => c.Employee)
            .Include(c => c.ApprovedBy)
            .Where(c => c.Status == CashAdvanceStatus.DISBURSED || c.Status == CashAdvanceStatus.REPAYING)
            .OrderBy(c => c.SignedDate)
            .ToListAsync();

        return agreements.Select(MapToDto);
    }

    public async Task<CashAdvanceAgreementDto> CreateAsync(CreateCashAdvanceAgreementRequest request)
    {
        var agreement = new CashAdvanceAgreement
        {
            EmployeeId = request.EmployeeId,
            EmployeeName = request.EmployeeName,
            CashAdvanceAmount = request.CashAdvanceAmount,
            RepaymentAmount = request.RepaymentAmount,
            RepaymentTerms = request.RepaymentTerms,
            SignedDate = request.SignedDate,
            Purpose = request.Purpose,
            Notes = request.Notes,
            AgreementNumber = $"CA-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Status = CashAdvanceStatus.DRAFT,
            RemainingBalance = request.CashAdvanceAmount,
            AmountRepaid = 0,
            CreatedAt = DateTime.UtcNow
        };

        _context.CashAdvanceAgreements.Add(agreement);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(agreement.Id))!;
    }

    public async Task<CashAdvanceAgreementDto> UpdateAsync(Guid id, UpdateCashAdvanceAgreementRequest request)
    {
        var agreement = await _context.CashAdvanceAgreements.FindAsync(id);

        if (agreement == null)
            throw new KeyNotFoundException($"Cash advance agreement with ID {id} not found");

        if (agreement.Status != CashAdvanceStatus.DRAFT)
            throw new InvalidOperationException("Can only update agreements in DRAFT status");

        if (request.EmployeeName != null) agreement.EmployeeName = request.EmployeeName;
        if (request.CashAdvanceAmount != null)
        {
            agreement.CashAdvanceAmount = request.CashAdvanceAmount.Value;
            agreement.RemainingBalance = request.CashAdvanceAmount.Value;
        }
        if (request.RepaymentAmount != null) agreement.RepaymentAmount = request.RepaymentAmount.Value;
        if (request.RepaymentTerms != null) agreement.RepaymentTerms = request.RepaymentTerms;
        if (request.SignedDate != null) agreement.SignedDate = request.SignedDate.Value;
        if (request.Purpose != null) agreement.Purpose = request.Purpose;
        if (request.Notes != null) agreement.Notes = request.Notes;

        agreement.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task DeleteAsync(Guid id)
    {
        var agreement = await _context.CashAdvanceAgreements.FindAsync(id);

        if (agreement == null)
            throw new KeyNotFoundException($"Cash advance agreement with ID {id} not found");

        if (agreement.Status != CashAdvanceStatus.DRAFT)
            throw new InvalidOperationException("Can only delete agreements in DRAFT status");

        _context.CashAdvanceAgreements.Remove(agreement);
        await _context.SaveChangesAsync();
    }

    public async Task<CashAdvanceAgreementDto> SubmitAsync(Guid id)
    {
        var agreement = await _context.CashAdvanceAgreements.FindAsync(id);

        if (agreement == null)
            throw new KeyNotFoundException($"Cash advance agreement with ID {id} not found");

        if (agreement.Status != CashAdvanceStatus.DRAFT)
            throw new InvalidOperationException("Can only submit agreements in DRAFT status");

        agreement.Status = CashAdvanceStatus.SUBMITTED;
        agreement.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task<CashAdvanceAgreementDto> ApproveAsync(Guid id, ApproveCashAdvanceAgreementRequest request)
    {
        var currentUserId = GetCurrentUserId();
        var agreement = await _context.CashAdvanceAgreements.FindAsync(id);

        if (agreement == null)
            throw new KeyNotFoundException($"Cash advance agreement with ID {id} not found");

        if (agreement.Status != CashAdvanceStatus.SUBMITTED)
            throw new InvalidOperationException("Can only approve agreements in SUBMITTED status");

        agreement.Status = CashAdvanceStatus.APPROVED;
        agreement.ApprovedById = currentUserId;
        agreement.ApprovedDate = DateTime.UtcNow;
        agreement.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task<CashAdvanceAgreementDto> RejectAsync(Guid id, RejectCashAdvanceAgreementRequest request)
    {
        var currentUserId = GetCurrentUserId();
        var agreement = await _context.CashAdvanceAgreements.FindAsync(id);

        if (agreement == null)
            throw new KeyNotFoundException($"Cash advance agreement with ID {id} not found");

        if (agreement.Status != CashAdvanceStatus.SUBMITTED)
            throw new InvalidOperationException("Can only reject agreements in SUBMITTED status");

        agreement.Status = CashAdvanceStatus.REJECTED;
        agreement.RejectionReason = request.Reason;
        agreement.ApprovedById = currentUserId;
        agreement.ApprovedDate = DateTime.UtcNow;
        agreement.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task<CashAdvanceAgreementDto> DisburseAsync(Guid id, DisburseCashAdvanceRequest request)
    {
        var agreement = await _context.CashAdvanceAgreements.FindAsync(id);

        if (agreement == null)
            throw new KeyNotFoundException($"Cash advance agreement with ID {id} not found");

        if (agreement.Status != CashAdvanceStatus.APPROVED)
            throw new InvalidOperationException("Can only disburse agreements in APPROVED status");

        agreement.Status = CashAdvanceStatus.DISBURSED;
        agreement.DisbursementDate = request.DisbursementDate;
        agreement.DisbursementMethod = request.DisbursementMethod;
        agreement.DisbursementReference = request.DisbursementReference;
        agreement.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task<CashAdvanceAgreementDto> UpdateRepaymentAsync(Guid id, UpdateRepaymentRequest request)
    {
        var agreement = await _context.CashAdvanceAgreements.FindAsync(id);

        if (agreement == null)
            throw new KeyNotFoundException($"Cash advance agreement with ID {id} not found");

        if (agreement.Status != CashAdvanceStatus.DISBURSED && agreement.Status != CashAdvanceStatus.REPAYING)
            throw new InvalidOperationException("Can only update repayment for disbursed or repaying agreements");

        agreement.AmountRepaid = (agreement.AmountRepaid ?? 0) + request.AmountRepaid;
        agreement.RemainingBalance = agreement.CashAdvanceAmount - agreement.AmountRepaid;

        if (agreement.RemainingBalance <= 0)
        {
            agreement.Status = CashAdvanceStatus.COMPLETED;
            agreement.CompletionDate = DateTime.UtcNow;
        }
        else if (agreement.Status != CashAdvanceStatus.REPAYING)
        {
            agreement.Status = CashAdvanceStatus.REPAYING;
        }

        agreement.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task<CashAdvanceAgreementDto> CompleteAsync(Guid id)
    {
        var agreement = await _context.CashAdvanceAgreements.FindAsync(id);

        if (agreement == null)
            throw new KeyNotFoundException($"Cash advance agreement with ID {id} not found");

        if (agreement.Status != CashAdvanceStatus.REPAYING)
            throw new InvalidOperationException("Can only complete agreements in REPAYING status");

        if (agreement.RemainingBalance > 0)
            throw new InvalidOperationException("Cannot complete agreement with outstanding balance");

        agreement.Status = CashAdvanceStatus.COMPLETED;
        agreement.CompletionDate = DateTime.UtcNow;
        agreement.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    public async Task<CashAdvanceAgreementDto> CancelAsync(Guid id, string reason)
    {
        var agreement = await _context.CashAdvanceAgreements.FindAsync(id);

        if (agreement == null)
            throw new KeyNotFoundException($"Cash advance agreement with ID {id} not found");

        if (agreement.Status == CashAdvanceStatus.CANCELLED)
            throw new InvalidOperationException("Agreement is already cancelled");

        if (agreement.Status == CashAdvanceStatus.DISBURSED || agreement.Status == CashAdvanceStatus.REPAYING)
            throw new InvalidOperationException("Cannot cancel agreement that has been disbursed");

        agreement.Status = CashAdvanceStatus.CANCELLED;
        agreement.RejectionReason = reason;
        agreement.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    private CashAdvanceAgreementDto MapToDto(CashAdvanceAgreement agreement)
    {
        return new CashAdvanceAgreementDto
        {
            Id = agreement.Id,
            EmployeeId = agreement.EmployeeId,
            Employee = agreement.Employee != null ? new UserSummaryDto
            {
                Id = agreement.Employee.Id,
                EmployeeId = agreement.Employee.EmployeeId,
                FirstName = agreement.Employee.FirstName,
                LastName = agreement.Employee.LastName,
                Email = agreement.Employee.Email
            } : null,
            EmployeeName = agreement.EmployeeName,
            AgreementNumber = agreement.AgreementNumber,
            CashAdvanceAmount = agreement.CashAdvanceAmount,
            RepaymentAmount = agreement.RepaymentAmount,
            RepaymentTerms = agreement.RepaymentTerms,
            SignedDate = agreement.SignedDate,
            Status = agreement.Status,
            ApprovedById = agreement.ApprovedById,
            ApprovedBy = agreement.ApprovedBy != null ? new UserSummaryDto
            {
                Id = agreement.ApprovedBy.Id,
                EmployeeId = agreement.ApprovedBy.EmployeeId,
                FirstName = agreement.ApprovedBy.FirstName,
                LastName = agreement.ApprovedBy.LastName,
                Email = agreement.ApprovedBy.Email
            } : null,
            ApprovedDate = agreement.ApprovedDate,
            RejectionReason = agreement.RejectionReason,
            DisbursementDate = agreement.DisbursementDate,
            DisbursementMethod = agreement.DisbursementMethod,
            DisbursementReference = agreement.DisbursementReference,
            AmountRepaid = agreement.AmountRepaid,
            RemainingBalance = agreement.RemainingBalance,
            CompletionDate = agreement.CompletionDate,
            Purpose = agreement.Purpose,
            Notes = agreement.Notes,
            CreatedAt = agreement.CreatedAt,
            UpdatedAt = agreement.UpdatedAt
        };
    }
}
