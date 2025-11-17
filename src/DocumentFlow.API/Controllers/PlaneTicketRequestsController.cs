using DocumentFlow.Application.DTOs.PlaneTickets;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlaneTicketRequestsController : ControllerBase
{
    private readonly IPlaneTicketRequestService _planeTicketRequestService;
    private readonly ILogger<PlaneTicketRequestsController> _logger;

    public PlaneTicketRequestsController(
        IPlaneTicketRequestService planeTicketRequestService,
        ILogger<PlaneTicketRequestsController> logger)
    {
        _planeTicketRequestService = planeTicketRequestService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlaneTicketRequestDto>>> GetAll()
    {
        try
        {
            var requests = await _planeTicketRequestService.GetAllAsync();
            return Ok(requests);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all plane ticket requests");
            return StatusCode(500, "An error occurred while retrieving plane ticket requests");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PlaneTicketRequestDto>> GetById(Guid id)
    {
        try
        {
            var request = await _planeTicketRequestService.GetByIdAsync(id);
            if (request == null)
                return NotFound($"Plane ticket request with ID {id} not found");

            return Ok(request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plane ticket request {Id}", id);
            return StatusCode(500, "An error occurred while retrieving the plane ticket request");
        }
    }

    [HttpGet("pending-approval")]
    public async Task<ActionResult<IEnumerable<PlaneTicketRequestDto>>> GetPendingApproval()
    {
        try
        {
            var requests = await _planeTicketRequestService.GetPendingApprovalAsync();
            return Ok(requests);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pending approval plane ticket requests");
            return StatusCode(500, "An error occurred while retrieving pending approvals");
        }
    }

    [HttpGet("prepared-by/{preparedById}")]
    public async Task<ActionResult<IEnumerable<PlaneTicketRequestDto>>> GetByPreparedBy(Guid preparedById)
    {
        try
        {
            var requests = await _planeTicketRequestService.GetByPreparedByAsync(preparedById);
            return Ok(requests);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plane ticket requests for user {PreparedById}", preparedById);
            return StatusCode(500, "An error occurred while retrieving plane ticket requests");
        }
    }

    [HttpPost]
    public async Task<ActionResult<PlaneTicketRequestDto>> Create([FromBody] CreatePlaneTicketRequestRequest request)
    {
        try
        {
            var created = await _planeTicketRequestService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized attempt to create plane ticket request");
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating plane ticket request");
            return StatusCode(500, "An error occurred while creating the plane ticket request");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PlaneTicketRequestDto>> Update(Guid id, [FromBody] UpdatePlaneTicketRequestRequest request)
    {
        try
        {
            var updated = await _planeTicketRequestService.UpdateAsync(id, request);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Plane ticket request {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized attempt to update plane ticket request {Id}", id);
            return Unauthorized(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on plane ticket request {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating plane ticket request {Id}", id);
            return StatusCode(500, "An error occurred while updating the plane ticket request");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            await _planeTicketRequestService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Plane ticket request {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized attempt to delete plane ticket request {Id}", id);
            return Unauthorized(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on plane ticket request {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting plane ticket request {Id}", id);
            return StatusCode(500, "An error occurred while deleting the plane ticket request");
        }
    }

    [HttpPost("{id}/submit")]
    public async Task<ActionResult<PlaneTicketRequestDto>> Submit(Guid id)
    {
        try
        {
            var submitted = await _planeTicketRequestService.SubmitAsync(id);
            return Ok(submitted);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Plane ticket request {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized attempt to submit plane ticket request {Id}", id);
            return Unauthorized(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on plane ticket request {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting plane ticket request {Id}", id);
            return StatusCode(500, "An error occurred while submitting the plane ticket request");
        }
    }

    [HttpPost("{id}/approve")]
    public async Task<ActionResult<PlaneTicketRequestDto>> Approve(Guid id, [FromBody] ApprovePlaneTicketRequestRequest request)
    {
        try
        {
            var approved = await _planeTicketRequestService.ApproveAsync(id, request);
            return Ok(approved);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Plane ticket request {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on plane ticket request {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving plane ticket request {Id}", id);
            return StatusCode(500, "An error occurred while approving the plane ticket request");
        }
    }

    [HttpPost("{id}/reject")]
    public async Task<ActionResult<PlaneTicketRequestDto>> Reject(Guid id, [FromBody] RejectPlaneTicketRequestRequest request)
    {
        try
        {
            var rejected = await _planeTicketRequestService.RejectAsync(id, request);
            return Ok(rejected);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Plane ticket request {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on plane ticket request {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting plane ticket request {Id}", id);
            return StatusCode(500, "An error occurred while rejecting the plane ticket request");
        }
    }

    [HttpPost("{id}/book")]
    public async Task<ActionResult<PlaneTicketRequestDto>> MarkAsBooked(Guid id, [FromBody] BookPlaneTicketRequest request)
    {
        try
        {
            var booked = await _planeTicketRequestService.MarkAsBookedAsync(id, request);
            return Ok(booked);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Plane ticket request {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on plane ticket request {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error booking plane ticket request {Id}", id);
            return StatusCode(500, "An error occurred while marking the ticket as booked");
        }
    }

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<PlaneTicketRequestDto>> Cancel(Guid id, [FromBody] string reason)
    {
        try
        {
            var cancelled = await _planeTicketRequestService.CancelAsync(id, reason);
            return Ok(cancelled);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Plane ticket request {Id} not found", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation on plane ticket request {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling plane ticket request {Id}", id);
            return StatusCode(500, "An error occurred while cancelling the plane ticket request");
        }
    }
}
