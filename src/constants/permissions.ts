/**
 * Permission constants for RBAC
 * Must match backend DocumentFlow.Domain.Constants.Permissions
 */

// Requisition permissions
export const REQUISITIONS_CREATE = 'requisitions:create';
export const REQUISITIONS_READ_OWN = 'requisitions:read:own';
export const REQUISITIONS_READ_DEPARTMENT = 'requisitions:read:department';
export const REQUISITIONS_READ_ALL = 'requisitions:read:all';
export const REQUISITIONS_UPDATE_OWN_DRAFT = 'requisitions:update:own:draft';
export const REQUISITIONS_UPDATE = 'requisitions:update';
export const REQUISITIONS_APPROVE = 'requisitions:approve';
export const REQUISITIONS_REJECT = 'requisitions:reject';
export const REQUISITIONS_DELETE = 'requisitions:delete';
export const REQUISITIONS_CANCEL = 'requisitions:cancel';

// Payment permissions
export const PAYMENTS_CREATE = 'payments:create';
export const PAYMENTS_READ_OWN = 'payments:read:own';
export const PAYMENTS_READ_DEPARTMENT = 'payments:read:department';
export const PAYMENTS_READ_ALL = 'payments:read:all';
export const PAYMENTS_UPDATE_OWN_DRAFT = 'payments:update:own:draft';
export const PAYMENTS_APPROVE = 'payments:approve';
export const PAYMENTS_APPROVE_DEPARTMENT = 'payments:approve:department';
export const PAYMENTS_APPROVE_ALL = 'payments:approve:all';
export const PAYMENTS_REJECT = 'payments:reject';
export const PAYMENTS_VERIFY = 'payments:verify';
export const PAYMENTS_CANCEL = 'payments:cancel';

// Voucher permissions
export const VOUCHERS_CREATE = 'vouchers:create';
export const VOUCHERS_READ_ALL = 'vouchers:read:all';
export const VOUCHERS_UPDATE = 'vouchers:update';
export const VOUCHERS_APPROVE = 'vouchers:approve';
export const VOUCHERS_VERIFY = 'vouchers:verify';
export const VOUCHERS_CANCEL = 'vouchers:cancel';

// Check permissions
export const CHECKS_CREATE = 'checks:create';
export const CHECKS_READ_ALL = 'checks:read:all';
export const CHECKS_UPDATE = 'checks:update';
export const CHECKS_APPROVE = 'checks:approve';
export const CHECKS_ISSUE = 'checks:issue';
export const CHECKS_DISBURSE = 'checks:disburse';
export const CHECKS_VOID = 'checks:void';

// User permissions
export const USERS_CREATE = 'users:create';
export const USERS_READ_OWN = 'users:read:own';
export const USERS_READ_DEPARTMENT = 'users:read:department';
export const USERS_READ_ALL = 'users:read:all';
export const USERS_UPDATE_OWN = 'users:update:own';
export const USERS_UPDATE = 'users:update';
export const USERS_DEACTIVATE = 'users:deactivate';
export const USERS_REACTIVATE = 'users:reactivate';
export const USERS_DELETE = 'users:delete';
export const USERS_RESET_PASSWORD = 'users:reset-password';
export const USERS_CHANGE_ROLE = 'users:change-role';

// Department permissions
export const DEPARTMENTS_CREATE = 'departments:create';
export const DEPARTMENTS_READ_ALL = 'departments:read:all';
export const DEPARTMENTS_UPDATE = 'departments:update';
export const DEPARTMENTS_DELETE = 'departments:delete';

// Bank account permissions
export const BANK_ACCOUNTS_CREATE = 'bank-accounts:create';
export const BANK_ACCOUNTS_READ_ALL = 'bank-accounts:read:all';
export const BANK_ACCOUNTS_UPDATE = 'bank-accounts:update';
export const BANK_ACCOUNTS_DEACTIVATE = 'bank-accounts:deactivate';

// Document permissions
export const DOCUMENTS_UPLOAD = 'documents:upload';
export const DOCUMENTS_READ_OWN = 'documents:read:own';
export const DOCUMENTS_READ_ALL = 'documents:read:all';
export const DOCUMENTS_DOWNLOAD = 'documents:download';
export const DOCUMENTS_DELETE = 'documents:delete';

// Report permissions
export const REPORTS_FINANCIAL_READ = 'reports:financial:read';
export const REPORTS_FINANCIAL_GENERATE = 'reports:financial:generate';
export const REPORTS_DEPARTMENT_READ = 'reports:department:read';
export const REPORTS_SYSTEM_READ = 'reports:system:read';
export const REPORTS_EXPORT = 'reports:export';

// System permissions
export const SYSTEM_CONFIGURE = 'system:configure';
export const SYSTEM_BACKUP = 'system:backup';
export const SYSTEM_RESTORE = 'system:restore';

// Approval permissions
export const APPROVALS_CREATE = 'approvals:create';
export const APPROVALS_READ_ALL = 'approvals:read:all';

// Audit permissions
export const AUDIT_READ_ALL = 'audit:read:all';
export const AUDIT_EXPORT = 'audit:export';
export const LOGS_READ_ALL = 'logs:read:all';
