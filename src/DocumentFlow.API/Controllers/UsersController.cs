using DocumentFlow.API.Authorization;
using DocumentFlow.Application.DTOs.Users;
using DocumentFlow.Application.Interfaces;
using DocumentFlow.Domain.Constants;
using DocumentFlow.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Get all users with optional filtering
    /// </summary>
    [HttpGet]
    [RequirePermission(Permissions.UsersReadAll)]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers(
        [FromQuery] UserRole? role = null,
        [FromQuery] bool? isActive = null)
    {
        try
        {
            var users = await _userService.GetAllUsersAsync(role, isActive);
            return Ok(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users");
            return StatusCode(500, "An error occurred while retrieving users");
        }
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id}")]
    [RequirePermission(Permissions.UsersReadAll)]
    public async Task<ActionResult<UserDto>> GetUserById(Guid id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found");
            }

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user {UserId}", id);
            return StatusCode(500, "An error occurred while retrieving the user");
        }
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    [HttpPost]
    [RequirePermission(Permissions.UsersCreate)]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserRequest request)
    {
        try
        {
            var user = await _userService.CreateUserAsync(request);
            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return StatusCode(500, "An error occurred while creating the user");
        }
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    [HttpPut("{id}")]
    [RequirePermission(Permissions.UsersUpdate)]
    public async Task<ActionResult<UserDto>> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
    {
        try
        {
            var user = await _userService.UpdateUserAsync(id, request);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", id);
            return StatusCode(500, "An error occurred while updating the user");
        }
    }

    /// <summary>
    /// Deactivate a user (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [RequirePermission(Permissions.UsersDeactivate)]
    public async Task<ActionResult<bool>> DeactivateUser(Guid id)
    {
        try
        {
            var result = await _userService.DeactivateUserAsync(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating user {UserId}", id);
            return StatusCode(500, "An error occurred while deactivating the user");
        }
    }

    /// <summary>
    /// Reactivate a deactivated user
    /// </summary>
    [HttpPut("{id}/reactivate")]
    [RequirePermission(Permissions.UsersReactivate)]
    public async Task<ActionResult<UserDto>> ReactivateUser(Guid id)
    {
        try
        {
            var user = await _userService.ReactivateUserAsync(id);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reactivating user {UserId}", id);
            return StatusCode(500, "An error occurred while reactivating the user");
        }
    }

    /// <summary>
    /// Change user password (admin function)
    /// </summary>
    [HttpPut("{id}/change-password")]
    [RequirePermission(Permissions.UsersUpdate)]
    public async Task<ActionResult<bool>> ChangePassword(Guid id, [FromBody] ChangePasswordRequest request)
    {
        try
        {
            var result = await _userService.ChangePasswordAsync(id, request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password for user {UserId}", id);
            return StatusCode(500, "An error occurred while changing the password");
        }
    }

    /// <summary>
    /// Reset user password and generate temporary password
    /// </summary>
    [HttpPost("{id}/reset-password")]
    [RequirePermission(Permissions.UsersResetPassword)]
    public async Task<ActionResult<ResetPasswordResponse>> ResetPassword(Guid id)
    {
        try
        {
            var response = await _userService.ResetPasswordAsync(id);
            return Ok(response);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for user {UserId}", id);
            return StatusCode(500, "An error occurred while resetting the password");
        }
    }

    /// <summary>
    /// Get current user's permissions
    /// </summary>
    [HttpGet("me/permissions")]
    public ActionResult<IEnumerable<string>> GetMyPermissions()
    {
        try
        {
            var roleClaim = User.FindFirst(System.Security.Claims.ClaimTypes.Role);
            if (roleClaim == null)
            {
                return BadRequest("User role not found in token");
            }

            if (!Enum.TryParse<UserRole>(roleClaim.Value, out var userRole))
            {
                return BadRequest("Invalid user role");
            }

            var permissions = RolePermissions.GetAllPermissions(userRole);
            return Ok(permissions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user permissions");
            return StatusCode(500, "An error occurred while retrieving permissions");
        }
    }
}
