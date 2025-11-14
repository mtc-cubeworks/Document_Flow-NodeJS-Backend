using DocumentFlow.Application.DTOs.Payments;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VouchersController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public VouchersController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    /// <summary>
    /// Get all check vouchers
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CheckVoucherDto>>> GetAllCheckVouchers()
    {
        var vouchers = await _paymentService.GetAllCheckVouchersAsync();
        return Ok(vouchers);
    }

    /// <summary>
    /// Issue a check from an approved check voucher (requires FINANCE_STAFF role)
    /// </summary>
    [HttpPost("{id}/issue-check")]
    [Authorize(Roles = "FINANCE_STAFF,ACCOUNTING_HEAD,ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<CheckDto>> IssueCheck(Guid id, [FromBody] IssueCheckRequest request)
    {
        try
        {
            var check = await _paymentService.IssueCheckAsync(id, request.BankAccountId, request.CheckNumber);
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
}

public class IssueCheckRequest
{
    public Guid BankAccountId { get; set; }
    public string CheckNumber { get; set; } = string.Empty;
}
