using System.Security.Claims;
using DocumentFlow.Domain.Constants;
using DocumentFlow.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace DocumentFlow.API.Authorization;

/// <summary>
/// Authorization requirement for permission-based access control
/// </summary>
public class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }
}

/// <summary>
/// Authorization handler for permission-based access control
/// </summary>
public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly ILogger<PermissionAuthorizationHandler> _logger;

    public PermissionAuthorizationHandler(ILogger<PermissionAuthorizationHandler> logger)
    {
        _logger = logger;
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        // Check if user is authenticated
        if (context.User?.Identity?.IsAuthenticated != true)
        {
            _logger.LogWarning("User not authenticated for permission: {Permission}", requirement.Permission);
            return Task.CompletedTask;
        }

        // Get user role from claims
        var roleClaim = context.User.FindFirst(ClaimTypes.Role);
        if (roleClaim == null)
        {
            _logger.LogWarning("No role claim found for user: {UserId}", 
                context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Task.CompletedTask;
        }

        // Parse role enum
        if (!Enum.TryParse<UserRole>(roleClaim.Value, out var userRole))
        {
            _logger.LogWarning("Invalid role value: {Role}", roleClaim.Value);
            return Task.CompletedTask;
        }

        // Check if user has the required permission
        if (RolePermissions.HasPermission(userRole, requirement.Permission))
        {
            _logger.LogDebug("User {UserId} with role {Role} granted permission: {Permission}",
                context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                userRole,
                requirement.Permission);
            context.Succeed(requirement);
        }
        else
        {
            _logger.LogWarning("User {UserId} with role {Role} denied permission: {Permission}",
                context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                userRole,
                requirement.Permission);
        }

        return Task.CompletedTask;
    }
}
