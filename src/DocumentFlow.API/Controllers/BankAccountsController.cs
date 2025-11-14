using DocumentFlow.Application.DTOs.BankAccounts;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BankAccountsController : ControllerBase
{
    private readonly IBankAccountService _bankAccountService;

    public BankAccountsController(IBankAccountService bankAccountService)
    {
        _bankAccountService = bankAccountService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BankAccountDto>>> GetBankAccounts([FromQuery] bool activeOnly = false)
    {
        var accounts = activeOnly 
            ? await _bankAccountService.GetActiveBankAccountsAsync()
            : await _bankAccountService.GetAllBankAccountsAsync();
        return Ok(accounts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BankAccountDto>> GetBankAccount(Guid id)
    {
        var account = await _bankAccountService.GetBankAccountByIdAsync(id);
        if (account == null)
        {
            return NotFound(new { message = "Bank account not found" });
        }
        return Ok(account);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<BankAccountDto>> CreateBankAccount(CreateBankAccountRequest request)
    {
        try
        {
            var account = await _bankAccountService.CreateBankAccountAsync(request);
            return CreatedAtAction(nameof(GetBankAccount), new { id = account.Id }, account);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<BankAccountDto>> UpdateBankAccount(Guid id, UpdateBankAccountRequest request)
    {
        try
        {
            var account = await _bankAccountService.UpdateBankAccountAsync(id, request);
            return Ok(account);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "ADMIN,SYSTEM_ADMIN")]
    public async Task<IActionResult> DeactivateBankAccount(Guid id)
    {
        var deactivated = await _bankAccountService.DeactivateBankAccountAsync(id);
        if (!deactivated)
        {
            return NotFound(new { message = "Bank account not found" });
        }
        return NoContent();
    }
}
