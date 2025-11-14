using BCrypt.Net;
using DocumentFlow.Application.DTOs.Auth;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using DocumentFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocumentFlow.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly DocumentFlowDbContext _context;
    private readonly ITokenService _tokenService;

    public AuthService(DocumentFlowDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("User account is inactive");
        }

        var token = _tokenService.GenerateToken(user.Id, user.Email, user.Role.ToString());

        return new LoginResponse
        {
            Token = token,
            User = MapToUserDto(user)
        };
    }

    public async Task<UserDto> RegisterAsync(RegisterRequest request)
    {
        // Check if email already exists
        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            throw new InvalidOperationException("Email already exists");
        }

        // Check if employee ID already exists
        if (await _context.Users.AnyAsync(u => u.EmployeeId == request.EmployeeId))
        {
            throw new InvalidOperationException("Employee ID already exists");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            EmployeeId = request.EmployeeId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            DepartmentId = request.DepartmentId,
            Position = request.Position,
            Role = Enum.Parse<UserRole>(request.Role),
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Load department for response
        if (user.DepartmentId.HasValue)
        {
            user.Department = await _context.Departments.FindAsync(user.DepartmentId.Value);
        }

        return MapToUserDto(user);
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid userId)
    {
        var user = await _context.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Id == userId);

        return user == null ? null : MapToUserDto(user);
    }

    private static UserDto MapToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            EmployeeId = user.EmployeeId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            DepartmentId = user.DepartmentId,
            Position = user.Position,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            Department = user.Department == null ? null : new DepartmentDto
            {
                Id = user.Department.Id,
                DepartmentCode = user.Department.DepartmentCode,
                DepartmentName = user.Department.DepartmentName,
                HeadOfDepartmentId = user.Department.HeadOfDepartmentId,
                CostCenter = user.Department.CostCenter,
                BudgetLimit = user.Department.BudgetLimit
            }
        };
    }
}
