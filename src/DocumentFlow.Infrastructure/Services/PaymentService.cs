using DocumentFlow.Application.DTOs.Payments;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using DocumentFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocumentFlow.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly DocumentFlowDbContext _context;

    public PaymentService(DocumentFlowDbContext context)
    {
        _context = context;
    }

    public async Task<RequisitionForPaymentDto> CreatePaymentRequestAsync(CreatePaymentRequest request, Guid requesterId)
    {
        var requester = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == requesterId);

        if (requester == null)
        {
            throw new UnauthorizedAccessException("User not found");
        }

        // Validate series code
        if (string.IsNullOrEmpty(request.SeriesCode) || !"SUG".Contains(request.SeriesCode.ToUpper()))
        {
            throw new ArgumentException("Series code must be S, U, or G");
        }

        // Parse requesting department
        if (!Enum.TryParse<DepartmentType>(request.RequestingDepartment, out var deptType))
        {
            throw new ArgumentException($"Invalid requesting department: {request.RequestingDepartment}");
        }

        // Generate RFP number
        var rfpNumber = $"RFP-{request.SeriesCode.ToUpper()}-{DateTime.UtcNow:yyyyMMddHHmmss}";

        var rfp = new RequisitionForPayment
        {
            Id = Guid.NewGuid(),
            RfpNumber = rfpNumber,
            SeriesCode = request.SeriesCode.ToUpper(),
            RequesterId = requesterId,
            DepartmentId = request.DepartmentId,
            RequestDate = DateTime.UtcNow,
            DateNeeded = request.DateNeeded,
            RequestingDepartment = deptType,
            PayeeName = request.PayeeName,
            PayeeDetails = request.PayeeDetails,
            Amount = request.Amount,
            Purpose = request.Purpose,
            Particulars = request.Particulars,
            Category = Enum.Parse<PaymentCategory>(request.Category),
            Status = PaymentStatus.DRAFT,
            CurrentApprovalLevel = 0,
            RevisionNumber = 0,
            RequisitionedById = requesterId,
            RequisitionedDate = DateTime.UtcNow
        };

        _context.RequisitionsForPayment.Add(rfp);
        await _context.SaveChangesAsync();

        return (await GetPaymentRequestByIdAsync(rfp.Id))!;
    }

    public async Task<IEnumerable<RequisitionForPaymentDto>> GetAllPaymentRequestsAsync()
    {
        var payments = await _context.RequisitionsForPayment
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return payments.Select(MapToDto);
    }

    public async Task<RequisitionForPaymentDto?> GetPaymentRequestByIdAsync(Guid id)
    {
        var payment = await _context.RequisitionsForPayment
            .FirstOrDefaultAsync(p => p.Id == id);

        return payment == null ? null : MapToDto(payment);
    }

    public async Task<RequisitionForPaymentDto> SubmitPaymentRequestAsync(Guid id)
    {
        var payment = await _context.RequisitionsForPayment
            .FirstOrDefaultAsync(p => p.Id == id);

        if (payment == null)
        {
            throw new KeyNotFoundException($"Payment request with ID {id} not found");
        }

        if (payment.Status != PaymentStatus.DRAFT)
        {
            throw new InvalidOperationException("Only draft payment requests can be submitted");
        }

        payment.Status = PaymentStatus.SUBMITTED;
        payment.CurrentApprovalLevel = 1;

        // Create approval record
        var approvalRecord = new ApprovalRecord
        {
            Id = Guid.NewGuid(),
            EntityId = payment.Id,
            EntityType = EntityType.REQUISITION_FOR_PAYMENT,
            ApproverId = payment.RequesterId,
            Level = 0,
            Action = ApprovalAction.SUBMITTED,
            Comments = "Payment request submitted for approval",
            Timestamp = DateTime.UtcNow
        };

        _context.ApprovalRecords.Add(approvalRecord);
        await _context.SaveChangesAsync();

        return (await GetPaymentRequestByIdAsync(payment.Id))!;
    }

    public async Task<RequisitionForPaymentDto> ApprovePaymentRequestAsync(Guid id, Guid approverId, string comments)
    {
        var payment = await _context.RequisitionsForPayment
            .FirstOrDefaultAsync(p => p.Id == id);

        if (payment == null)
        {
            throw new KeyNotFoundException($"Payment request with ID {id} not found");
        }

        if (payment.Status != PaymentStatus.SUBMITTED)
        {
            throw new InvalidOperationException("Only submitted payment requests can be approved");
        }

        var approver = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == approverId);

        if (approver == null || !IsApproverRole(approver.Role))
        {
            throw new UnauthorizedAccessException("User is not authorized to approve payment requests");
        }

        // Check if approver has sufficient approval limit
        var approverRecord = await _context.Approvers
            .FirstOrDefaultAsync(a => a.UserId == approverId);

        bool needsHigherApproval = false;
        if (approverRecord != null && payment.Amount > approverRecord.ApprovalLimit)
        {
            needsHigherApproval = true;
        }

        // Create approval record
        var approvalRecord = new ApprovalRecord
        {
            Id = Guid.NewGuid(),
            EntityId = payment.Id,
            EntityType = EntityType.REQUISITION_FOR_PAYMENT,
            ApproverId = approverId,
            Level = payment.CurrentApprovalLevel,
            Action = ApprovalAction.APPROVED,
            Comments = comments ?? "Approved",
            Timestamp = DateTime.UtcNow
        };

        _context.ApprovalRecords.Add(approvalRecord);

        if (needsHigherApproval)
        {
            payment.CurrentApprovalLevel++;
        }
        else
        {
            payment.Status = PaymentStatus.APPROVED;
        }

        await _context.SaveChangesAsync();

        return (await GetPaymentRequestByIdAsync(payment.Id))!;
    }

    public async Task<RequisitionForPaymentDto> RejectPaymentRequestAsync(Guid id, Guid approverId, string comments)
    {
        var payment = await _context.RequisitionsForPayment
            .FirstOrDefaultAsync(p => p.Id == id);

        if (payment == null)
        {
            throw new KeyNotFoundException($"Payment request with ID {id} not found");
        }

        if (payment.Status != PaymentStatus.SUBMITTED)
        {
            throw new InvalidOperationException("Only submitted payment requests can be rejected");
        }

        var approver = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == approverId);

        if (approver == null || !IsApproverRole(approver.Role))
        {
            throw new UnauthorizedAccessException("User is not authorized to reject payment requests");
        }

        var approvalRecord = new ApprovalRecord
        {
            Id = Guid.NewGuid(),
            EntityId = payment.Id,
            EntityType = EntityType.REQUISITION_FOR_PAYMENT,
            ApproverId = approverId,
            Level = payment.CurrentApprovalLevel,
            Action = ApprovalAction.REJECTED,
            Comments = comments,
            Timestamp = DateTime.UtcNow
        };

        _context.ApprovalRecords.Add(approvalRecord);
        payment.Status = PaymentStatus.REJECTED;

        await _context.SaveChangesAsync();

        return (await GetPaymentRequestByIdAsync(payment.Id))!;
    }

    public async Task<CheckVoucherDto> GenerateCheckVoucherAsync(Guid rfpId, Guid preparedById)
    {
        var payment = await _context.RequisitionsForPayment
            .FirstOrDefaultAsync(p => p.Id == rfpId);

        if (payment == null)
        {
            throw new KeyNotFoundException($"Payment request with ID {rfpId} not found");
        }

        if (payment.Status != PaymentStatus.APPROVED)
        {
            throw new InvalidOperationException("Only approved payment requests can have check vouchers generated");
        }

        // Check if CV already exists
        var existingCv = await _context.CheckVouchers
            .FirstOrDefaultAsync(cv => cv.RfpId == rfpId);

        if (existingCv != null)
        {
            throw new InvalidOperationException("Check voucher already exists for this payment request");
        }

        // Generate CV number
        var cvNumber = $"CV-{DateTime.UtcNow:yyyyMMddHHmmss}";

        var checkVoucher = new CheckVoucher
        {
            Id = Guid.NewGuid(),
            CvNumber = cvNumber,
            RfpId = rfpId,
            PreparedById = preparedById,
            Amount = payment.Amount,
            IssueDate = DateTime.UtcNow,
            Status = CVStatus.GENERATED
        };

        _context.CheckVouchers.Add(checkVoucher);

        // Update payment status
        payment.Status = PaymentStatus.CV_GENERATED;

        await _context.SaveChangesAsync();

        return MapCvToDto(checkVoucher);
    }

    public async Task<CheckDto> IssueCheckAsync(Guid cvId, Guid bankAccountId, string checkNumber)
    {
        var cv = await _context.CheckVouchers
            .Include(c => c.Rfp)
            .FirstOrDefaultAsync(c => c.Id == cvId);

        if (cv == null)
        {
            throw new KeyNotFoundException($"Check voucher with ID {cvId} not found");
        }

        if (cv.Status != CVStatus.APPROVED)
        {
            throw new InvalidOperationException("Only approved check vouchers can have checks issued");
        }

        var bankAccount = await _context.BankAccounts
            .FirstOrDefaultAsync(ba => ba.Id == bankAccountId);

        if (bankAccount == null)
        {
            throw new KeyNotFoundException($"Bank account with ID {bankAccountId} not found");
        }

        // Check if check already exists
        var existingCheck = await _context.Checks
            .FirstOrDefaultAsync(c => c.CheckVoucherId == cvId);

        if (existingCheck != null)
        {
            throw new InvalidOperationException("Check already exists for this voucher");
        }

        var check = new Check
        {
            Id = Guid.NewGuid(),
            CheckNumber = checkNumber,
            CheckVoucherId = cvId,
            BankAccountId = bankAccountId,
            Payee = cv.Rfp!.PayeeName,
            Amount = cv.Amount,
            IssueDate = DateTime.UtcNow,
            Status = CheckStatus.ISSUED
        };

        _context.Checks.Add(check);

        // Update RFP status
        if (cv.Rfp != null)
        {
            cv.Rfp.Status = PaymentStatus.CHECK_ISSUED;
            cv.Rfp.CheckNumber = checkNumber;
        }

        await _context.SaveChangesAsync();

        return MapCheckToDto(check);
    }

    public async Task<CheckDto> DisburseCheckAsync(Guid checkId, Guid disbursedById, string receivedBy)
    {
        var check = await _context.Checks
            .Include(c => c.CheckVoucher)
                .ThenInclude(cv => cv.Rfp)
            .FirstOrDefaultAsync(c => c.Id == checkId);

        if (check == null)
        {
            throw new KeyNotFoundException($"Check with ID {checkId} not found");
        }

        if (check.Status != CheckStatus.ISSUED)
        {
            throw new InvalidOperationException("Only issued checks can be disbursed");
        }

        check.Status = CheckStatus.DISBURSED;
        check.ReceivedBy = receivedBy;
        check.ReceivedDate = DateTime.UtcNow;

        // Update RFP status
        if (check.CheckVoucher?.Rfp != null)
        {
            check.CheckVoucher.Rfp.Status = PaymentStatus.DISBURSED;
        }

        await _context.SaveChangesAsync();

        return MapCheckToDto(check);
    }

    public async Task<IEnumerable<CheckVoucherDto>> GetAllCheckVouchersAsync()
    {
        var vouchers = await _context.CheckVouchers
            .OrderByDescending(cv => cv.CreatedAt)
            .ToListAsync();

        return vouchers.Select(MapCvToDto);
    }

    public async Task<IEnumerable<CheckDto>> GetAllChecksAsync()
    {
        var checks = await _context.Checks
            .OrderByDescending(c => c.IssueDate)
            .ToListAsync();

        return checks.Select(MapCheckToDto);
    }

    private bool IsApproverRole(UserRole role)
    {
        return role == UserRole.APPROVER ||
               role == UserRole.DEPARTMENT_HEAD ||
               role == UserRole.ACCOUNTING_HEAD ||
               role == UserRole.FINANCE_STAFF ||
               role == UserRole.ADMIN ||
               role == UserRole.SYSTEM_ADMIN;
    }

    private RequisitionForPaymentDto MapToDto(RequisitionForPayment payment)
    {
        return new RequisitionForPaymentDto
        {
            Id = payment.Id,
            RfpNumber = payment.RfpNumber,
            SeriesCode = payment.SeriesCode,
            RequestDate = payment.RequestDate,
            DateNeeded = payment.DateNeeded,
            RequesterId = payment.RequesterId,
            DepartmentId = payment.DepartmentId,
            RequestingDepartment = payment.RequestingDepartment.ToString(),
            PayeeName = payment.PayeeName,
            PayeeDetails = payment.PayeeDetails,
            Amount = payment.Amount,
            Purpose = payment.Purpose,
            Particulars = payment.Particulars,
            Category = payment.Category.ToString(),
            Status = payment.Status.ToString(),
            CheckNumber = payment.CheckNumber,
            CurrentApprovalLevel = payment.CurrentApprovalLevel,
            RequisitionedById = payment.RequisitionedById,
            RequisitionedDate = payment.RequisitionedDate,
            BusinessManagerApprovedId = payment.BusinessManagerApprovedId,
            BusinessManagerApprovedDate = payment.BusinessManagerApprovedDate,
            AccountingDateClerkIssued = payment.AccountingDateClerkIssued,
            TreasuryDateReleased = payment.TreasuryDateReleased,
            RevisionNumber = payment.RevisionNumber,
            RevisionEffectivityDate = payment.RevisionEffectivityDate,
            CreatedAt = payment.CreatedAt,
            UpdatedAt = payment.UpdatedAt
        };
    }

    private CheckVoucherDto MapCvToDto(CheckVoucher cv)
    {
        return new CheckVoucherDto
        {
            Id = cv.Id,
            CvNumber = cv.CvNumber,
            RfpId = cv.RfpId,
            Amount = cv.Amount,
            Status = cv.Status.ToString(),
            IssueDate = cv.IssueDate,
            CreatedAt = cv.CreatedAt
        };
    }

    private CheckDto MapCheckToDto(Check check)
    {
        return new CheckDto
        {
            Id = check.Id,
            CheckNumber = check.CheckNumber,
            CheckVoucherId = check.CheckVoucherId,
            Payee = check.Payee,
            Amount = check.Amount,
            IssueDate = check.IssueDate,
            Status = check.Status.ToString(),
            ClearedDate = check.ClearedDate,
            ReceivedBy = check.ReceivedBy,
            ReceivedDate = check.ReceivedDate
        };
    }
}
