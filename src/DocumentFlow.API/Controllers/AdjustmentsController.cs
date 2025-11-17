using DocumentFlow.Application.DTOs.Adjustments;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AdjustmentsController : ControllerBase
{
    private readonly IAdjustmentService _adjustmentService;

    public AdjustmentsController(IAdjustmentService adjustmentService)
    {
        _adjustmentService = adjustmentService;
    }

    /// <summary>
    /// Get all adjustment requests
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AdjustmentRequestDto>>> GetAll()
    {
        try
        {
            var adjustments = await _adjustmentService.GetAllAsync();
            return Ok(adjustments);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    /// <summary>
    /// Get adjustment request by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AdjustmentRequestDto>> GetById(Guid id)
    {
        try
        {
            var adjustment = await _adjustmentService.GetByIdAsync(id);
            
            if (adjustment == null)
            {
                return NotFound(new { message = $"Adjustment request with ID {id} not found" });
            }

            return Ok(adjustment);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    /// <summary>
    /// Get adjustment requests by requester
    /// </summary>
    [HttpGet("requester/{requesterId}")]
    public async Task<ActionResult<IEnumerable<AdjustmentRequestDto>>> GetByRequester(Guid requesterId)
    {
        try
        {
            var adjustments = await _adjustmentService.GetByRequesterAsync(requesterId);
            return Ok(adjustments);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    /// <summary>
    /// Get pending adjustment requests
    /// </summary>
    [HttpGet("pending")]
    public async Task<ActionResult<IEnumerable<AdjustmentRequestDto>>> GetPending()
    {
        try
        {
            var adjustments = await _adjustmentService.GetPendingAsync();
            return Ok(adjustments);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new adjustment request
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AdjustmentRequestDto>> Create([FromBody] CreateAdjustmentRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var adjustment = await _adjustmentService.CreateAdjustmentAsync(request, userId);
            
            return CreatedAtAction(nameof(GetById), new { id = adjustment.Id }, adjustment);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Failed to create adjustment request", error = ex.Message });
        }
    }

    /// <summary>
    /// Approve an adjustment request
    /// </summary>
    [HttpPost("{id}/approve")]
    public async Task<ActionResult<AdjustmentRequestDto>> Approve(Guid id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var adjustment = await _adjustmentService.ApproveAsync(id, userId);
            
            return Ok(adjustment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    /// <summary>
    /// Reject an adjustment request
    /// </summary>
    [HttpPost("{id}/reject")]
    public async Task<ActionResult<AdjustmentRequestDto>> Reject(Guid id, [FromBody] RejectAdjustmentRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var adjustment = await _adjustmentService.RejectAsync(id, userId, request.RejectionReason);
            
            return Ok(adjustment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            throw new UnauthorizedAccessException("User ID not found in token");
        }
        return userId;
    }
}
