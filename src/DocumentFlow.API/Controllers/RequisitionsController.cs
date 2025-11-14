using DocumentFlow.Application.DTOs.Requisitions;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RequisitionsController : ControllerBase
{
    private readonly IRequisitionService _requisitionService;

    public RequisitionsController(IRequisitionService requisitionService)
    {
        _requisitionService = requisitionService;
    }

    /// <summary>
    /// Get all requisition slips
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RequisitionSlipDto>>> GetAllRequisitions()
    {
        var requisitions = await _requisitionService.GetAllRequisitionsAsync();
        return Ok(requisitions);
    }

    /// <summary>
    /// Get a requisition slip by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<RequisitionSlipDto>> GetRequisitionById(Guid id)
    {
        var requisition = await _requisitionService.GetRequisitionByIdAsync(id);
        
        if (requisition == null)
        {
            return NotFound(new { message = $"Requisition with ID {id} not found" });
        }

        return Ok(requisition);
    }

    /// <summary>
    /// Create a new requisition slip (DRAFT status)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<RequisitionSlipDto>> CreateRequisition([FromBody] CreateRequisitionRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var requisition = await _requisitionService.CreateRequisitionAsync(request, userId);
            return CreatedAtAction(nameof(GetRequisitionById), new { id = requisition.Id }, requisition);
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
    /// Update a draft requisition slip
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<RequisitionSlipDto>> UpdateRequisition(Guid id, [FromBody] CreateRequisitionRequest request)
    {
        try
        {
            var requisition = await _requisitionService.UpdateRequisitionAsync(id, request);
            return Ok(requisition);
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
    /// Submit a requisition for approval (DRAFT -> SUBMITTED)
    /// </summary>
    [HttpPost("{id}/submit")]
    public async Task<ActionResult<RequisitionSlipDto>> SubmitRequisition(Guid id)
    {
        try
        {
            var requisition = await _requisitionService.SubmitRequisitionAsync(id);
            return Ok(requisition);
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
    /// Approve a requisition (requires APPROVER role or higher)
    /// </summary>
    [HttpPost("{id}/approve")]
    [Authorize(Roles = "APPROVER,DEPARTMENT_HEAD,ACCOUNTING_HEAD,ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<RequisitionSlipDto>> ApproveRequisition(Guid id, [FromBody] ApprovalRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var requisition = await _requisitionService.ApproveRequisitionAsync(id, userId, request.Comments);
            return Ok(requisition);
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
    /// Reject a requisition (requires APPROVER role or higher)
    /// </summary>
    [HttpPost("{id}/reject")]
    [Authorize(Roles = "APPROVER,DEPARTMENT_HEAD,ACCOUNTING_HEAD,ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<RequisitionSlipDto>> RejectRequisition(Guid id, [FromBody] ApprovalRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            
            if (string.IsNullOrEmpty(request.Comments))
            {
                return BadRequest(new { message = "Comments are required when rejecting a requisition" });
            }

            var requisition = await _requisitionService.RejectRequisitionAsync(id, userId, request.Comments);
            return Ok(requisition);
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
    /// Delete a draft requisition
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteRequisition(Guid id)
    {
        try
        {
            await _requisitionService.DeleteRequisitionAsync(id);
            return NoContent();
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

public class ApprovalRequest
{
    public string Comments { get; set; } = string.Empty;
}
