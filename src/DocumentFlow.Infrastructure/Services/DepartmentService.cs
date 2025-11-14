using DocumentFlow.Application.DTOs.Departments;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocumentFlow.Infrastructure.Services;

public class DepartmentService : IDepartmentService
{
    private readonly DocumentFlowDbContext _context;

    public DepartmentService(DocumentFlowDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync()
    {
        var departments = await _context.Departments
            .OrderBy(d => d.DepartmentName)
            .ToListAsync();

        return departments.Select(MapToDto);
    }

    public async Task<DepartmentDto?> GetDepartmentByIdAsync(Guid id)
    {
        var department = await _context.Departments.FindAsync(id);
        return department != null ? MapToDto(department) : null;
    }

    public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentRequest request)
    {
        var department = new Department
        {
            DepartmentCode = request.DepartmentCode,
            DepartmentName = request.DepartmentName,
            DepartmentType = request.DepartmentType,
            CostCenter = request.CostCenter ?? string.Empty,
            BudgetLimit = request.BudgetLimit ?? 0,
            HeadOfDepartmentId = request.HeadOfDepartmentId
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        return MapToDto(department);
    }

    public async Task<DepartmentDto> UpdateDepartmentAsync(Guid id, UpdateDepartmentRequest request)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            throw new KeyNotFoundException("Department not found");
        }

        if (!string.IsNullOrEmpty(request.DepartmentCode))
            department.DepartmentCode = request.DepartmentCode;
        
        if (!string.IsNullOrEmpty(request.DepartmentName))
            department.DepartmentName = request.DepartmentName;
        
        if (request.DepartmentType.HasValue)
            department.DepartmentType = request.DepartmentType.Value;
        
        if (request.CostCenter != null)
            department.CostCenter = request.CostCenter;
        
        if (request.BudgetLimit.HasValue)
            department.BudgetLimit = request.BudgetLimit.Value;
        
        if (request.HeadOfDepartmentId.HasValue)
            department.HeadOfDepartmentId = request.HeadOfDepartmentId;

        await _context.SaveChangesAsync();

        return MapToDto(department);
    }

    public async Task<bool> DeleteDepartmentAsync(Guid id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return false;
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return true;
    }

    private DepartmentDto MapToDto(Department department)
    {
        return new DepartmentDto
        {
            Id = department.Id,
            DepartmentCode = department.DepartmentCode,
            DepartmentName = department.DepartmentName,
            DepartmentType = department.DepartmentType,
            CostCenter = department.CostCenter,
            BudgetLimit = department.BudgetLimit,
            HeadOfDepartmentId = department.HeadOfDepartmentId,
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt
        };
    }
}
