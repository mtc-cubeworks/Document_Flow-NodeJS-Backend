using DocumentFlow.Application.DTOs.Payments;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChecksController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public ChecksController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    /// <summary>
    /// Get all checks
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CheckDto>>> GetAllChecks()
    {
        var checks = await _paymentService.GetAllChecksAsync();
        return Ok(checks);
    }

    /// <summary>
    /// Disburse a check (mark as disbursed/released) (requires FINANCE_STAFF role)
    /// </summary>
    [HttpPost("{id}/disburse")]
    [Authorize(Roles = "FINANCE_STAFF,ACCOUNTING_HEAD,ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<CheckDto>> DisburseCheck(Guid id, [FromBody] DisburseCheckRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var check = await _paymentService.DisburseCheckAsync(id, userId, request.ReceivedBy);
            return Ok(check);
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

public class DisburseCheckRequest
{
    public string ReceivedBy { get; set; } = string.Empty;
}
