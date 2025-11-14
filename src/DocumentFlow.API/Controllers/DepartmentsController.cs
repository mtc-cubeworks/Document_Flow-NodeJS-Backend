using DocumentFlow.Application.DTOs.Departments;
using DocumentFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartments()
    {
        var departments = await _departmentService.GetAllDepartmentsAsync();
        return Ok(departments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DepartmentDto>> GetDepartment(Guid id)
    {
        var department = await _departmentService.GetDepartmentByIdAsync(id);
        if (department == null)
        {
            return NotFound(new { message = "Department not found" });
        }
        return Ok(department);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<DepartmentDto>> CreateDepartment(CreateDepartmentRequest request)
    {
        try
        {
            var department = await _departmentService.CreateDepartmentAsync(request);
            return CreatedAtAction(nameof(GetDepartment), new { id = department.Id }, department);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN,SYSTEM_ADMIN")]
    public async Task<ActionResult<DepartmentDto>> UpdateDepartment(Guid id, UpdateDepartmentRequest request)
    {
        try
        {
            var department = await _departmentService.UpdateDepartmentAsync(id, request);
            return Ok(department);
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
    public async Task<IActionResult> DeleteDepartment(Guid id)
    {
        var deleted = await _departmentService.DeleteDepartmentAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = "Department not found" });
        }
        return NoContent();
    }
}
