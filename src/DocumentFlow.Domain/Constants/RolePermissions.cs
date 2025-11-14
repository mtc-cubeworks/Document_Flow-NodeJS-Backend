using DocumentFlow.Domain.Enums;

namespace DocumentFlow.Domain.Constants;

/// <summary>
/// Role-based permission mappings with inheritance
/// </summary>
public static class RolePermissions
{
    private static readonly Dictionary<UserRole, HashSet<string>> _rolePermissions = new()
    {
        [UserRole.REQUESTER] = new HashSet<string>
        {
            Permissions.RequisitionsCreate,
            Permissions.RequisitionsReadOwn,
            Permissions.RequisitionsUpdateOwnDraft,
            Permissions.PaymentsCreate,
            Permissions.PaymentsReadOwn,
            Permissions.PaymentsUpdateOwnDraft,
            Permissions.DocumentsUpload,
            Permissions.DocumentsReadOwn,
            Permissions.DocumentsDownload,
            Permissions.UsersReadOwn,
            Permissions.UsersUpdateOwn
        },

        [UserRole.APPROVER] = new HashSet<string>
        {
            // Inherits all REQUESTER permissions
            Permissions.RequisitionsReadAll,
            Permissions.RequisitionsApprove,
            Permissions.RequisitionsReject,
            Permissions.PaymentsReadAll,
            Permissions.PaymentsApprove,
            Permissions.PaymentsReject,
            Permissions.ApprovalsCreate,
            Permissions.ApprovalsReadAll
        },

        [UserRole.FINANCE_STAFF] = new HashSet<string>
        {
            // Inherits all APPROVER permissions
            Permissions.VouchersCreate,
            Permissions.VouchersReadAll,
            Permissions.VouchersUpdate,
            Permissions.VouchersVerify,
            Permissions.ChecksCreate,
            Permissions.ChecksReadAll,
            Permissions.ChecksUpdate,
            Permissions.ChecksIssue,
            Permissions.ChecksDisburse,
            Permissions.BankAccountsReadAll,
            Permissions.DocumentsReadAll
        },

        [UserRole.ACCOUNTING_HEAD] = new HashSet<string>
        {
            // Inherits all FINANCE_STAFF permissions
            Permissions.VouchersApprove,
            Permissions.ChecksApprove,
            Permissions.PaymentsApproveAll,
            Permissions.ReportsFinancialRead,
            Permissions.ReportsFinancialGenerate
        },

        [UserRole.DEPARTMENT_HEAD] = new HashSet<string>
        {
            // Inherits all APPROVER permissions
            Permissions.RequisitionsReadDepartment,
            Permissions.PaymentsReadDepartment,
            Permissions.PaymentsApproveDepartment,
            Permissions.UsersReadDepartment,
            Permissions.ReportsDepartmentRead
        },

        [UserRole.ADMIN] = new HashSet<string>
        {
            // Inherits all ACCOUNTING_HEAD permissions
            Permissions.UsersCreate,
            Permissions.UsersReadAll,
            Permissions.UsersUpdate,
            Permissions.UsersDeactivate,
            Permissions.UsersReactivate,
            Permissions.UsersResetPassword,
            Permissions.DepartmentsCreate,
            Permissions.DepartmentsReadAll,
            Permissions.DepartmentsUpdate,
            Permissions.DepartmentsDelete,
            Permissions.BankAccountsCreate,
            Permissions.BankAccountsUpdate,
            Permissions.BankAccountsDeactivate,
            Permissions.ReportsSystemRead,
            Permissions.AuditReadAll
        },

        [UserRole.SYSTEM_ADMIN] = new HashSet<string>
        {
            // Inherits all ADMIN permissions
            Permissions.SystemConfigure,
            Permissions.SystemBackup,
            Permissions.SystemRestore,
            Permissions.UsersDelete,
            Permissions.AuditExport,
            Permissions.LogsReadAll,
            Permissions.RequisitionsDelete,
            Permissions.ChecksVoid
        }
    };

    /// <summary>
    /// Role inheritance hierarchy
    /// </summary>
    private static readonly Dictionary<UserRole, UserRole[]> _roleInheritance = new()
    {
        [UserRole.REQUESTER] = Array.Empty<UserRole>(),
        [UserRole.APPROVER] = new[] { UserRole.REQUESTER },
        [UserRole.FINANCE_STAFF] = new[] { UserRole.APPROVER, UserRole.REQUESTER },
        [UserRole.ACCOUNTING_HEAD] = new[] { UserRole.FINANCE_STAFF, UserRole.APPROVER, UserRole.REQUESTER },
        [UserRole.DEPARTMENT_HEAD] = new[] { UserRole.APPROVER, UserRole.REQUESTER },
        [UserRole.ADMIN] = new[] { UserRole.ACCOUNTING_HEAD, UserRole.FINANCE_STAFF, UserRole.APPROVER, UserRole.REQUESTER },
        [UserRole.SYSTEM_ADMIN] = new[] { UserRole.ADMIN, UserRole.ACCOUNTING_HEAD, UserRole.FINANCE_STAFF, UserRole.APPROVER, UserRole.REQUESTER }
    };

    /// <summary>
    /// Get all permissions for a role including inherited permissions
    /// </summary>
    public static HashSet<string> GetPermissions(UserRole role)
    {
        var permissions = new HashSet<string>();

        // Add direct permissions
        if (_rolePermissions.TryGetValue(role, out var directPermissions))
        {
            permissions.UnionWith(directPermissions);
        }

        // Add inherited permissions
        if (_roleInheritance.TryGetValue(role, out var inheritedRoles))
        {
            foreach (var inheritedRole in inheritedRoles)
            {
                if (_rolePermissions.TryGetValue(inheritedRole, out var inheritedPermissions))
                {
                    permissions.UnionWith(inheritedPermissions);
                }
            }
        }

        return permissions;
    }

    /// <summary>
    /// Check if a role has a specific permission
    /// </summary>
    public static bool HasPermission(UserRole role, string permission)
    {
        var permissions = GetPermissions(role);
        return permissions.Contains(permission);
    }

    /// <summary>
    /// Check if a role has any of the specified permissions
    /// </summary>
    public static bool HasAnyPermission(UserRole role, params string[] permissions)
    {
        var rolePermissions = GetPermissions(role);
        return permissions.Any(p => rolePermissions.Contains(p));
    }

    /// <summary>
    /// Check if a role has all of the specified permissions
    /// </summary>
    public static bool HasAllPermissions(UserRole role, params string[] permissions)
    {
        var rolePermissions = GetPermissions(role);
        return permissions.All(p => rolePermissions.Contains(p));
    }

    /// <summary>
    /// Get all permissions as a flat list for display/debugging
    /// </summary>
    public static IEnumerable<string> GetAllPermissions(UserRole role)
    {
        return GetPermissions(role).OrderBy(p => p);
    }
}
