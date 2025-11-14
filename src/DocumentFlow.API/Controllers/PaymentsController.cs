using DocumentFlow.Application.DTOs.Payments;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    /// <summary>
    /// Get all payment requests (RFPs)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RequisitionForPaymentDto>>> GetAllPaymentRequests()
    {
        var payments = await _paymentService.GetAllPaymentRequestsAsync();
        return Ok(payments);
    }

    /// <summary>
    /// Get a payment request by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<RequisitionForPaymentDto>> GetPaymentRequestById(Guid id)
    {
        var payment = await _paymentService.GetPaymentRequestByIdAsync(id);
        
        if (payment == null)
        {
            return NotFound(new { message = $"Payment request with ID {id} not found" });
        }

        return Ok(payment);
    }

    /// <summary>
    /// Create a new payment request (DRAFT status)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<RequisitionForPaymentDto>> CreatePaymentRequest([FromBody] CreatePaymentRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var payment = await _paymentService.CreatePaymentRequestAsync(request, userId);
            return CreatedAtAction(nameof(GetPaymentRequestById), new { id = payment.Id }, payment);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Submit a payment request for approval (DRAFT -> SUBMITTED)
    /// </summary>
    [HttpPost("{id}/submit")]
    public async Task<ActionResult<RequisitionForPaymentDto>> SubmitPaymentRequest(Guid id)
    {
        try
        {
            var payment = await _paymentService.SubmitPaymentRequestAsync(id);
            return Ok(payment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Approve a payment request (requires APPROVER role or higher)
    /// </summary>
    [HttpPost("{id}/approve")]
    [Authorize(Roles = "APPROVER,DEPARTMENT_HEAD,ACCOUNTING_HEAD,FINANCE_STAFF,ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<RequisitionForPaymentDto>> ApprovePaymentRequest(Guid id, [FromBody] ApprovalRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var payment = await _paymentService.ApprovePaymentRequestAsync(id, userId, request.Comments);
            return Ok(payment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Reject a payment request (requires APPROVER role or higher)
    /// </summary>
    [HttpPost("{id}/reject")]
    [Authorize(Roles = "APPROVER,DEPARTMENT_HEAD,ACCOUNTING_HEAD,FINANCE_STAFF,ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<RequisitionForPaymentDto>> RejectPaymentRequest(Guid id, [FromBody] ApprovalRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            
            if (string.IsNullOrEmpty(request.Comments))
            {
                return BadRequest(new { message = "Comments are required when rejecting a payment request" });
            }

            var payment = await _paymentService.RejectPaymentRequestAsync(id, userId, request.Comments);
            return Ok(payment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Generate a check voucher from an approved payment request (requires FINANCE_STAFF role)
    /// </summary>
    [HttpPost("{id}/generate-cv")]
    [Authorize(Roles = "FINANCE_STAFF,ACCOUNTING_HEAD,ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<CheckVoucherDto>> GenerateCheckVoucher(Guid id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var cv = await _paymentService.GenerateCheckVoucherAsync(id, userId);
            return Ok(cv);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim))
        {
            throw new UnauthorizedAccessException("User ID not found in token");
        }

        return Guid.Parse(userIdClaim);
    }
}
