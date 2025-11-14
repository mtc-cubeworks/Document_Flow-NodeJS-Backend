using DocumentFlow.Application.DTOs.Users;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Entities;
using DocumentFlow.Domain.Enums;
using DocumentFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocumentFlow.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly DocumentFlowDbContext _context;

    public UserService(DocumentFlowDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync(UserRole? role = null, bool? isActive = null)
    {
        var query = _context.Users
            .Include(u => u.Department)
            .AsQueryable();

        if (role.HasValue)
        {
            query = query.Where(u => u.Role == role.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(u => u.IsActive == isActive.Value);
        }

        var users = await query
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync();

        return users.Select(MapToDto);
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid id)
    {
        var user = await _context.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Id == id);

        return user == null ? null : MapToDto(user);
    }

    public async Task<UserDto> CreateUserAsync(CreateUserRequest request)
    {
        // Check if email already exists
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

        if (existingUser != null)
        {
            throw new InvalidOperationException($"User with email {request.Email} already exists");
        }

        // Generate default password if not provided
        var password = !string.IsNullOrEmpty(request.Password) 
            ? request.Password 
            : GenerateDefaultPassword();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            EmployeeId = request.EmployeeId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Position = request.Position,
            Role = request.Role,
            DepartmentId = request.DepartmentId,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Reload with department
        var createdUser = await _context.Users
            .Include(u => u.Department)
            .FirstAsync(u => u.Id == user.Id);

        return MapToDto(createdUser);
    }

    public async Task<UserDto> UpdateUserAsync(Guid id, UpdateUserRequest request)
    {
        var user = await _context.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }

        // Check email uniqueness if being changed
        if (!string.IsNullOrEmpty(request.Email) && 
            request.Email.ToLower() != user.Email.ToLower())
        {
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == request.Email.ToLower() && u.Id != id);

            if (emailExists)
            {
                throw new InvalidOperationException($"Email {request.Email} is already in use");
            }

            user.Email = request.Email;
        }

        if (!string.IsNullOrEmpty(request.EmployeeId))
        {
            user.EmployeeId = request.EmployeeId;
        }

        if (!string.IsNullOrEmpty(request.FirstName))
        {
            user.FirstName = request.FirstName;
        }

        if (!string.IsNullOrEmpty(request.LastName))
        {
            user.LastName = request.LastName;
        }

        if (!string.IsNullOrEmpty(request.Position))
        {
            user.Position = request.Position;
        }

        if (request.Role.HasValue)
        {
            user.Role = request.Role.Value;
        }

        if (request.DepartmentId.HasValue)
        {
            user.DepartmentId = request.DepartmentId.Value;
        }

        if (request.IsActive.HasValue)
        {
            user.IsActive = request.IsActive.Value;
        }

        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Reload to get updated department
        await _context.Entry(user).Reference(u => u.Department).LoadAsync();

        return MapToDto(user);
    }

    public async Task<bool> DeactivateUserAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }

        // Prevent deactivating the last active admin
        if (user.Role is UserRole.ADMIN or UserRole.SYSTEM_ADMIN)
        {
            var activeAdminCount = await _context.Users
                .CountAsync(u => u.IsActive && 
                    (u.Role == UserRole.ADMIN || u.Role == UserRole.SYSTEM_ADMIN) &&
                    u.Id != id);

            if (activeAdminCount == 0)
            {
                throw new InvalidOperationException("Cannot deactivate the last active administrator");
            }
        }

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<UserDto> ReactivateUserAsync(Guid id)
    {
        var user = await _context.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }

        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(user);
    }

    public async Task<bool> ChangePasswordAsync(Guid id, ChangePasswordRequest request)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<ResetPasswordResponse> ResetPasswordAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }

        var tempPassword = GenerateTemporaryPassword();

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword);
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new ResetPasswordResponse
        {
            TemporaryPassword = tempPassword,
            Message = $"Password reset successfully. Temporary password: {tempPassword}"
        };
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            EmployeeId = user.EmployeeId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Position = user.Position,
            Role = user.Role,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.DepartmentName,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }

    private static string GenerateDefaultPassword()
    {
        return "Welcome@123";  // Default password for new users
    }

    private static string GenerateTemporaryPassword()
    {
        // Generate 8-character random password with mix of upper, lower, digit
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
        var random = new Random();
        var password = new char[8];
        
        for (int i = 0; i < 8; i++)
        {
            password[i] = chars[random.Next(chars.Length)];
        }

        return $"{new string(password)}!";
    }
}
