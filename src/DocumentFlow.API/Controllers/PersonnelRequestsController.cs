using DocumentFlow.Application.DTOs.PersonnelRequests;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PersonnelRequestsController : ControllerBase
{
    private readonly IPersonnelRequestService _personnelRequestService;

    public PersonnelRequestsController(IPersonnelRequestService personnelRequestService)
    {
        _personnelRequestService = personnelRequestService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PersonnelRequestDto>>> GetAll()
    {
        try
        {
            var requests = await _personnelRequestService.GetAllAsync();
            return Ok(requests);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving personnel requests", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PersonnelRequestDto>> GetById(Guid id)
    {
        try
        {
            var request = await _personnelRequestService.GetByIdAsync(id);
            if (request == null)
            {
                return NotFound(new { message = "Personnel request not found" });
            }
            return Ok(request);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving personnel request", error = ex.Message });
        }
    }

    [HttpGet("department/{departmentId}")]
    public async Task<ActionResult<IEnumerable<PersonnelRequestDto>>> GetByDepartment(Guid departmentId)
    {
        try
        {
            var requests = await _personnelRequestService.GetByDepartmentAsync(departmentId);
            return Ok(requests);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving personnel requests", error = ex.Message });
        }
    }

    [HttpGet("pending-approval")]
    public async Task<ActionResult<IEnumerable<PersonnelRequestDto>>> GetPendingApproval()
    {
        try
        {
            var requests = await _personnelRequestService.GetPendingApprovalAsync();
            return Ok(requests);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving pending personnel requests", error = ex.Message });
        }
    }

    [HttpGet("pending-hr-review")]
    public async Task<ActionResult<IEnumerable<PersonnelRequestDto>>> GetPendingHRReview()
    {
        try
        {
            var requests = await _personnelRequestService.GetPendingHRReviewAsync();
            return Ok(requests);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving pending HR review requests", error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<PersonnelRequestDto>> Create([FromBody] CreatePersonnelRequestRequest request)
    {
        try
        {
            var personnelRequest = await _personnelRequestService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = personnelRequest.Id }, personnelRequest);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error creating personnel request", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PersonnelRequestDto>> Update(Guid id, [FromBody] UpdatePersonnelRequestRequest request)
    {
        try
        {
            var personnelRequest = await _personnelRequestService.UpdateAsync(id, request);
            return Ok(personnelRequest);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error updating personnel request", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            var deleted = await _personnelRequestService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = "Personnel request not found" });
            }
            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error deleting personnel request", error = ex.Message });
        }
    }

    [HttpPost("{id}/submit")]
    public async Task<ActionResult<PersonnelRequestDto>> Submit(Guid id)
    {
        try
        {
            var personnelRequest = await _personnelRequestService.SubmitAsync(id);
            return Ok(personnelRequest);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error submitting personnel request", error = ex.Message });
        }
    }

    [HttpPost("{id}/review")]
    public async Task<ActionResult<PersonnelRequestDto>> Review(Guid id, [FromBody] ReviewPersonnelRequestRequest request)
    {
        try
        {
            var personnelRequest = await _personnelRequestService.ReviewAsync(id, request);
            return Ok(personnelRequest);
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
            return StatusCode(500, new { message = "Error reviewing personnel request", error = ex.Message });
        }
    }

    [HttpPost("{id}/approve")]
    public async Task<ActionResult<PersonnelRequestDto>> Approve(Guid id, [FromBody] ApprovePersonnelRequestRequest request)
    {
        try
        {
            var personnelRequest = await _personnelRequestService.ApproveAsync(id, request);
            return Ok(personnelRequest);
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
            return StatusCode(500, new { message = "Error approving personnel request", error = ex.Message });
        }
    }

    [HttpPost("{id}/reject")]
    public async Task<ActionResult<PersonnelRequestDto>> Reject(Guid id, [FromBody] RejectPersonnelRequestRequest request)
    {
        try
        {
            var personnelRequest = await _personnelRequestService.RejectAsync(id, request);
            return Ok(personnelRequest);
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
            return StatusCode(500, new { message = "Error rejecting personnel request", error = ex.Message });
        }
    }

    [HttpPost("{id}/recruiting")]
    public async Task<ActionResult<PersonnelRequestDto>> MarkAsRecruiting(Guid id)
    {
        try
        {
            var personnelRequest = await _personnelRequestService.MarkAsRecruitingAsync(id);
            return Ok(personnelRequest);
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
            return StatusCode(500, new { message = "Error updating personnel request status", error = ex.Message });
        }
    }

    [HttpPost("{id}/filled")]
    public async Task<ActionResult<PersonnelRequestDto>> MarkAsFilled(Guid id)
    {
        try
        {
            var personnelRequest = await _personnelRequestService.MarkAsFilledAsync(id);
            return Ok(personnelRequest);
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
            return StatusCode(500, new { message = "Error updating personnel request status", error = ex.Message });
        }
    }
}
