using DocumentFlow.Application.DTOs.CashAdvances;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CashAdvanceAgreementsController : ControllerBase
{
    private readonly ICashAdvanceAgreementService _cashAdvanceService;
    private readonly ILogger<CashAdvanceAgreementsController> _logger;

    public CashAdvanceAgreementsController(
        ICashAdvanceAgreementService cashAdvanceService,
        ILogger<CashAdvanceAgreementsController> logger)
    {
        _cashAdvanceService = cashAdvanceService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CashAdvanceAgreementDto>>> GetAll()
    {
        try
        {
            var agreements = await _cashAdvanceService.GetAllAsync();
            return Ok(agreements);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all cash advance agreements");
            return StatusCode(500, "An error occurred while retrieving cash advance agreements");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CashAdvanceAgreementDto>> GetById(Guid id)
    {
        try
        {
            var agreement = await _cashAdvanceService.GetByIdAsync(id);
            if (agreement == null)
                return NotFound($"Cash advance agreement with ID {id} not found");

            return Ok(agreement);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cash advance agreement {Id}", id);
            return StatusCode(500, "An error occurred while retrieving the cash advance agreement");
        }
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<ActionResult<IEnumerable<CashAdvanceAgreementDto>>> GetByEmployee(Guid employeeId)
    {
        try
        {
            var agreements = await _cashAdvanceService.GetByEmployeeAsync(employeeId);
            return Ok(agreements);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cash advance agreements for employee {EmployeeId}", employeeId);
            return StatusCode(500, "An error occurred while retrieving cash advance agreements");
        }
    }

    [HttpGet("pending-approval")]
    public async Task<ActionResult<IEnumerable<CashAdvanceAgreementDto>>> GetPendingApproval()
    {
        try
        {
            var agreements = await _cashAdvanceService.GetPendingApprovalAsync();
            return Ok(agreements);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pending approval cash advance agreements");
            return StatusCode(500, "An error occurred while retrieving pending approvals");
        }
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<CashAdvanceAgreementDto>>> GetActive()
    {
        try
        {
            var agreements = await _cashAdvanceService.GetActiveAgreementsAsync();
            return Ok(agreements);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active cash advance agreements");
            return StatusCode(500, "An error occurred while retrieving active agreements");
        }
    }

    [HttpPost]
    public async Task<ActionResult<CashAdvanceAgreementDto>> Create([FromBody] CreateCashAdvanceAgreementRequest request)
    {
        try
        {
            var created = await _cashAdvanceService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating cash advance agreement");
            return StatusCode(500, "An error occurred while creating the cash advance agreement");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CashAdvanceAgreementDto>> Update(Guid id, [FromBody] UpdateCashAdvanceAgreementRequest request)
    {
        try
        {
            var updated = await _cashAdvanceService.UpdateAsync(id, request);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Cash advance agreement {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on cash advance agreement {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating cash advance agreement {Id}", id);
            return StatusCode(500, "An error occurred while updating the cash advance agreement");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            await _cashAdvanceService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Cash advance agreement {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on cash advance agreement {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting cash advance agreement {Id}", id);
            return StatusCode(500, "An error occurred while deleting the cash advance agreement");
        }
    }

    [HttpPost("{id}/submit")]
    public async Task<ActionResult<CashAdvanceAgreementDto>> Submit(Guid id)
    {
        try
        {
            var submitted = await _cashAdvanceService.SubmitAsync(id);
            return Ok(submitted);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Cash advance agreement {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on cash advance agreement {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting cash advance agreement {Id}", id);
            return StatusCode(500, "An error occurred while submitting the cash advance agreement");
        }
    }

    [HttpPost("{id}/approve")]
    public async Task<ActionResult<CashAdvanceAgreementDto>> Approve(Guid id, [FromBody] ApproveCashAdvanceAgreementRequest request)
    {
        try
        {
            var approved = await _cashAdvanceService.ApproveAsync(id, request);
            return Ok(approved);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Cash advance agreement {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on cash advance agreement {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving cash advance agreement {Id}", id);
            return StatusCode(500, "An error occurred while approving the cash advance agreement");
        }
    }

    [HttpPost("{id}/reject")]
    public async Task<ActionResult<CashAdvanceAgreementDto>> Reject(Guid id, [FromBody] RejectCashAdvanceAgreementRequest request)
    {
        try
        {
            var rejected = await _cashAdvanceService.RejectAsync(id, request);
            return Ok(rejected);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Cash advance agreement {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on cash advance agreement {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting cash advance agreement {Id}", id);
            return StatusCode(500, "An error occurred while rejecting the cash advance agreement");
        }
    }

    [HttpPost("{id}/disburse")]
    public async Task<ActionResult<CashAdvanceAgreementDto>> Disburse(Guid id, [FromBody] DisburseCashAdvanceRequest request)
    {
        try
        {
            var disbursed = await _cashAdvanceService.DisburseAsync(id, request);
            return Ok(disbursed);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Cash advance agreement {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on cash advance agreement {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disbursing cash advance agreement {Id}", id);
            return StatusCode(500, "An error occurred while disbursing the cash advance");
        }
    }

    [HttpPost("{id}/repayment")]
    public async Task<ActionResult<CashAdvanceAgreementDto>> UpdateRepayment(Guid id, [FromBody] UpdateRepaymentRequest request)
    {
        try
        {
            var updated = await _cashAdvanceService.UpdateRepaymentAsync(id, request);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Cash advance agreement {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on cash advance agreement {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating repayment for cash advance agreement {Id}", id);
            return StatusCode(500, "An error occurred while updating repayment");
        }
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<CashAdvanceAgreementDto>> Complete(Guid id)
    {
        try
        {
            var completed = await _cashAdvanceService.CompleteAsync(id);
            return Ok(completed);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Cash advance agreement {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on cash advance agreement {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error completing cash advance agreement {Id}", id);
            return StatusCode(500, "An error occurred while completing the cash advance agreement");
        }
    }

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<CashAdvanceAgreementDto>> Cancel(Guid id, [FromBody] string reason)
    {
        try
        {
            var cancelled = await _cashAdvanceService.CancelAsync(id, reason);
            return Ok(cancelled);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Cash advance agreement {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on cash advance agreement {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling cash advance agreement {Id}", id);
            return StatusCode(500, "An error occurred while cancelling the cash advance agreement");
        }
    }
}
