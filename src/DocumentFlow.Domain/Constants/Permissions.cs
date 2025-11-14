namespace DocumentFlow.Domain.Constants;

/// <summary>
/// Granular permissions for role-based access control
/// </summary>
public static class Permissions
{
    // Requisition permissions
    public const string RequisitionsCreate = "requisitions:create";
    public const string RequisitionsReadOwn = "requisitions:read:own";
    public const string RequisitionsReadDepartment = "requisitions:read:department";
    public const string RequisitionsReadAll = "requisitions:read:all";
    public const string RequisitionsUpdateOwnDraft = "requisitions:update:own:draft";
    public const string RequisitionsUpdate = "requisitions:update";
    public const string RequisitionsApprove = "requisitions:approve";
    public const string RequisitionsReject = "requisitions:reject";
    public const string RequisitionsCancel = "requisitions:cancel";
    public const string RequisitionsDelete = "requisitions:delete";

    // Payment permissions
    public const string PaymentsCreate = "payments:create";
    public const string PaymentsReadOwn = "payments:read:own";
    public const string PaymentsReadDepartment = "payments:read:department";
    public const string PaymentsReadAll = "payments:read:all";
    public const string PaymentsUpdateOwnDraft = "payments:update:own:draft";
    public const string PaymentsUpdate = "payments:update";
    public const string PaymentsApprove = "payments:approve";
    public const string PaymentsApproveDepartment = "payments:approve:department";
    public const string PaymentsApproveAll = "payments:approve:all";
    public const string PaymentsReject = "payments:reject";
    public const string PaymentsCancel = "payments:cancel";

    // Voucher permissions
    public const string VouchersCreate = "vouchers:create";
    public const string VouchersReadAll = "vouchers:read:all";
    public const string VouchersUpdate = "vouchers:update";
    public const string VouchersVerify = "vouchers:verify";
    public const string VouchersApprove = "vouchers:approve";
    public const string VouchersReject = "vouchers:reject";

    // Check permissions
    public const string ChecksCreate = "checks:create";
    public const string ChecksReadAll = "checks:read:all";
    public const string ChecksUpdate = "checks:update";
    public const string ChecksIssue = "checks:issue";
    public const string ChecksApprove = "checks:approve";
    public const string ChecksDisburse = "checks:disburse";
    public const string ChecksVoid = "checks:void";

    // User permissions
    public const string UsersCreate = "users:create";
    public const string UsersReadOwn = "users:read:own";
    public const string UsersReadDepartment = "users:read:department";
    public const string UsersReadAll = "users:read:all";
    public const string UsersUpdate = "users:update";
    public const string UsersUpdateOwn = "users:update:own";
    public const string UsersDeactivate = "users:deactivate";
    public const string UsersReactivate = "users:reactivate";
    public const string UsersDelete = "users:delete";
    public const string UsersResetPassword = "users:reset_password";
    public const string UsersChangePassword = "users:change_password";

    // Department permissions
    public const string DepartmentsCreate = "departments:create";
    public const string DepartmentsReadAll = "departments:read:all";
    public const string DepartmentsUpdate = "departments:update";
    public const string DepartmentsDelete = "departments:delete";

    // Bank account permissions
    public const string BankAccountsCreate = "bank_accounts:create";
    public const string BankAccountsReadAll = "bank_accounts:read:all";
    public const string BankAccountsUpdate = "bank_accounts:update";
    public const string BankAccountsDeactivate = "bank_accounts:deactivate";

    // Document permissions
    public const string DocumentsUpload = "documents:upload";
    public const string DocumentsReadOwn = "documents:read:own";
    public const string DocumentsReadAll = "documents:read:all";
    public const string DocumentsDownload = "documents:download";
    public const string DocumentsDelete = "documents:delete";

    // Report permissions
    public const string ReportsDepartmentRead = "reports:department:read";
    public const string ReportsFinancialRead = "reports:financial:read";
    public const string ReportsFinancialGenerate = "reports:financial:generate";
    public const string ReportsSystemRead = "reports:system:read";
    public const string ReportsAuditRead = "reports:audit:read";

    // System permissions
    public const string SystemConfigure = "system:configure";
    public const string SystemBackup = "system:backup";
    public const string SystemRestore = "system:restore";

    // Approval permissions
    public const string ApprovalsCreate = "approvals:create";
    public const string ApprovalsReadAll = "approvals:read:all";

    // Audit permissions
    public const string AuditReadAll = "audit:read:all";
    public const string AuditExport = "audit:export";
    public const string LogsReadAll = "logs:read:all";
}
