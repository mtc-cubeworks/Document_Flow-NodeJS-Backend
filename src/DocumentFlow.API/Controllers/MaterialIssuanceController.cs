using DocumentFlow.Application.DTOs.MaterialIssuance;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MaterialIssuanceController : ControllerBase
{
    private readonly IMaterialIssuanceService _service;
    private readonly ILogger<MaterialIssuanceController> _logger;

    public MaterialIssuanceController(
        IMaterialIssuanceService service,
        ILogger<MaterialIssuanceController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialIssuanceSlipDto>>> GetAll()
    {
        try
        {
            var slips = await _service.GetAllAsync();
            return Ok(slips);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving material issuance slips");
            return StatusCode(500, "An error occurred while retrieving material issuance slips");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MaterialIssuanceSlipDto>> GetById(Guid id)
    {
        try
        {
            var slip = await _service.GetByIdAsync(id);
            if (slip == null)
            {
                return NotFound($"Material issuance slip with ID {id} not found");
            }
            return Ok(slip);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving material issuance slip {Id}", id);
            return StatusCode(500, "An error occurred while retrieving the material issuance slip");
        }
    }

    [HttpGet("department/{departmentId}")]
    public async Task<ActionResult<IEnumerable<MaterialIssuanceSlipDto>>> GetByDepartment(Guid departmentId)
    {
        try
        {
            var slips = await _service.GetByDepartmentAsync(departmentId);
            return Ok(slips);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving material issuance slips for department {DepartmentId}", departmentId);
            return StatusCode(500, "An error occurred while retrieving material issuance slips");
        }
    }

    [HttpGet("pending")]
    public async Task<ActionResult<IEnumerable<MaterialIssuanceSlipDto>>> GetPending()
    {
        try
        {
            var slips = await _service.GetPendingAsync();
            return Ok(slips);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending material issuance slips");
            return StatusCode(500, "An error occurred while retrieving pending material issuance slips");
        }
    }

    [HttpPost]
    public async Task<ActionResult<MaterialIssuanceSlipDto>> Create([FromBody] CreateMaterialIssuanceRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var slip = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = slip.Id }, slip);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized attempt to create material issuance slip");
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating material issuance slip");
            return StatusCode(500, "An error occurred while creating the material issuance slip");
        }
    }

    [HttpPost("{id}/approve")]
    public async Task<ActionResult<MaterialIssuanceSlipDto>> Approve(
        Guid id,
        [FromBody] ApproveMaterialIssuanceRequest request)
    {
        try
        {
            var slip = await _service.ApproveAsync(id, request);
            return Ok(slip);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Material issuance slip {Id} not found for approval", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid approval attempt for material issuance slip {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized approval attempt for material issuance slip {Id}", id);
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving material issuance slip {Id}", id);
            return StatusCode(500, "An error occurred while approving the material issuance slip");
        }
    }

    [HttpPost("{id}/reject")]
    public async Task<ActionResult<MaterialIssuanceSlipDto>> Reject(
        Guid id,
        [FromBody] RejectMaterialIssuanceRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Reason))
            {
                return BadRequest("Rejection reason is required");
            }

            var slip = await _service.RejectAsync(id, request);
            return Ok(slip);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Material issuance slip {Id} not found for rejection", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid rejection attempt for material issuance slip {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting material issuance slip {Id}", id);
            return StatusCode(500, "An error occurred while rejecting the material issuance slip");
        }
    }

    [HttpPost("{id}/issue")]
    public async Task<ActionResult<MaterialIssuanceSlipDto>> Issue(
        Guid id,
        [FromBody] IssueMaterialRequest request)
    {
        try
        {
            var slip = await _service.IssueAsync(id, request);
            return Ok(slip);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Material issuance slip {Id} not found for issuance", id);
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid issuance attempt for material issuance slip {Id}", id);
            return BadRequest(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized issuance attempt for material issuance slip {Id}", id);
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error issuing material for slip {Id}", id);
            return StatusCode(500, "An error occurred while issuing the materials");
        }
    }
}
