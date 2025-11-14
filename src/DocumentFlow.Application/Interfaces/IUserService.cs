using DocumentFlow.Application.DTOs.Users;
using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Application.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync(UserRole? role = null, bool? isActive = null);
    Task<UserDto?> GetUserByIdAsync(Guid id);
    Task<UserDto> CreateUserAsync(CreateUserRequest request);
    Task<UserDto> UpdateUserAsync(Guid id, UpdateUserRequest request);
    Task<bool> DeactivateUserAsync(Guid id);
    Task<UserDto> ReactivateUserAsync(Guid id);
    Task<bool> ChangePasswordAsync(Guid id, ChangePasswordRequest request);
    Task<ResetPasswordResponse> ResetPasswordAsync(Guid id);
}
