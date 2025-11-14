import { useState } from 'react';
import { Shield, ChevronDown, ChevronUp } from 'lucide-react';

interface RolePermissionManagementProps {
  onBack: () => void;
}

interface RoleInfo {
  name: string;
  displayName: string;
  description: string;
  permissions: string[];
  inheritsFrom?: string[];
}

const ROLES: Record<string, RoleInfo> = {
  REQUESTER: {
    name: 'REQUESTER',
    displayName: 'Requester',
    description: 'Can create requisitions and payment requests',
    permissions: [
      'requisitions:create',
      'requisitions:read:own',
      'requisitions:update:own:draft',
      'payments:create',
      'payments:read:own',
      'payments:update:own:draft',
      'documents:upload',
      'documents:read:own',
      'documents:download',
      'users:read:own',
      'users:update:own',
    ],
  },
  APPROVER: {
    name: 'APPROVER',
    displayName: 'Approver',
    description: 'Can approve requisitions and payment requests based on approval limit',
    inheritsFrom: ['REQUESTER'],
    permissions: [
      'requisitions:read:all',
      'requisitions:approve',
      'requisitions:reject',
      'payments:read:all',
      'payments:approve',
      'payments:reject',
      'approvals:create',
      'approvals:read:all',
    ],
  },
  FINANCE_STAFF: {
    name: 'FINANCE_STAFF',
    displayName: 'Finance Staff',
    description: 'Can verify payments, generate check vouchers and checks',
    inheritsFrom: ['APPROVER', 'REQUESTER'],
    permissions: [
      'vouchers:create',
      'vouchers:read:all',
      'vouchers:update',
      'vouchers:verify',
      'checks:create',
      'checks:read:all',
      'checks:update',
      'checks:issue',
      'checks:disburse',
      'bank-accounts:read:all',
      'documents:read:all',
    ],
  },
  ACCOUNTING_HEAD: {
    name: 'ACCOUNTING_HEAD',
    displayName: 'Accounting Head',
    description: 'Can approve check vouchers and all payments',
    inheritsFrom: ['FINANCE_STAFF', 'APPROVER', 'REQUESTER'],
    permissions: [
      'vouchers:approve',
      'checks:approve',
      'payments:approve:all',
      'reports:financial:read',
      'reports:financial:generate',
    ],
  },
  DEPARTMENT_HEAD: {
    name: 'DEPARTMENT_HEAD',
    displayName: 'Department Head',
    description: 'Can approve department requisitions and payments',
    inheritsFrom: ['APPROVER', 'REQUESTER'],
    permissions: [
      'requisitions:read:department',
      'payments:read:department',
      'payments:approve:department',
      'users:read:department',
      'reports:department:read',
    ],
  },
  ADMIN: {
    name: 'ADMIN',
    displayName: 'Admin',
    description: 'Full system access except system configuration',
    inheritsFrom: ['ACCOUNTING_HEAD', 'FINANCE_STAFF', 'APPROVER', 'REQUESTER'],
    permissions: [
      'users:create',
      'users:read:all',
      'users:update',
      'users:deactivate',
      'users:reactivate',
      'users:reset-password',
      'departments:create',
      'departments:read:all',
      'departments:update',
      'departments:delete',
      'bank-accounts:create',
      'bank-accounts:update',
      'bank-accounts:deactivate',
      'reports:system:read',
      'audit:read:all',
    ],
  },
  SYSTEM_ADMIN: {
    name: 'SYSTEM_ADMIN',
    displayName: 'System Admin',
    description: 'Complete system access including system configuration',
    inheritsFrom: ['ADMIN', 'ACCOUNTING_HEAD', 'FINANCE_STAFF', 'APPROVER', 'REQUESTER'],
    permissions: [
      'system:configure',
      'system:backup',
      'system:restore',
      'users:delete',
      'audit:export',
      'logs:read:all',
      'requisitions:delete',
      'checks:void',
    ],
  },
};

const PERMISSION_CATEGORIES = {
  requisitions: 'Requisition Slips',
  payments: 'Payment Requests',
  vouchers: 'Check Vouchers',
  checks: 'Checks',
  users: 'User Management',
  departments: 'Department Management',
  'bank-accounts': 'Bank Accounts',
  documents: 'Documents',
  reports: 'Reports',
  system: 'System',
  approvals: 'Approvals',
  audit: 'Audit',
  logs: 'System Logs',
};

export default function RolePermissionManagement({ onBack }: RolePermissionManagementProps) {
  const [expandedRole, setExpandedRole] = useState<string | null>(null);

  const toggleRole = (roleName: string) => {
    setExpandedRole(expandedRole === roleName ? null : roleName);
  };

  const getPermissionCategory = (permission: string): string => {
    const category = permission.split(':')[0];
    return PERMISSION_CATEGORIES[category as keyof typeof PERMISSION_CATEGORIES] || category;
  };

  const groupPermissionsByCategory = (permissions: string[]) => {
    const grouped: Record<string, string[]> = {};
    permissions.forEach((perm) => {
      const category = getPermissionCategory(perm);
      if (!grouped[category]) {
        grouped[category] = [];
      }
      grouped[category].push(perm);
    });
    return grouped;
  };

  const getAllPermissions = (role: RoleInfo): string[] => {
    const allPerms = new Set<string>(role.permissions);
    
    if (role.inheritsFrom) {
      role.inheritsFrom.forEach((parentRoleName) => {
        const parentRole = ROLES[parentRoleName];
        if (parentRole) {
          getAllPermissions(parentRole).forEach((perm) => allPerms.add(perm));
        }
      });
    }
    
    return Array.from(allPerms).sort();
  };

  const getRoleBadgeColor = (roleName: string): string => {
    const colors: Record<string, string> = {
      SYSTEM_ADMIN: 'bg-purple-100 text-purple-700',
      ADMIN: 'bg-red-100 text-red-700',
      ACCOUNTING_HEAD: 'bg-blue-100 text-blue-700',
      FINANCE_STAFF: 'bg-green-100 text-green-700',
      DEPARTMENT_HEAD: 'bg-orange-100 text-orange-700',
      APPROVER: 'bg-yellow-100 text-yellow-700',
      REQUESTER: 'bg-slate-100 text-slate-700',
    };
    return colors[roleName] || 'bg-slate-100 text-slate-700';
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h2 className="text-2xl font-bold text-slate-900">Role & Permission Management</h2>
          <p className="text-slate-600 mt-1">View role hierarchies and permissions</p>
        </div>
        <button
          onClick={onBack}
          className="px-4 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50"
        >
          Back
        </button>
      </div>

      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        <div className="p-6 border-b border-slate-200 bg-slate-50">
          <div className="flex items-center gap-2 text-slate-700">
            <Shield size={20} />
            <h3 className="font-semibold">System Roles</h3>
          </div>
          <p className="text-sm text-slate-600 mt-1">
            7 roles with permission inheritance hierarchy
          </p>
        </div>

        <div className="divide-y divide-slate-200">
          {Object.values(ROLES).map((role) => {
            const allPermissions = getAllPermissions(role);
            const groupedPermissions = groupPermissionsByCategory(allPermissions);
            const isExpanded = expandedRole === role.name;

            return (
              <div key={role.name} className="p-6">
                <div
                  className="flex items-center justify-between cursor-pointer"
                  onClick={() => toggleRole(role.name)}
                >
                  <div className="flex-1">
                    <div className="flex items-center gap-3 mb-2">
                      <span
                        className={`px-3 py-1 text-sm font-medium rounded-full ${getRoleBadgeColor(
                          role.name
                        )}`}
                      >
                        {role.displayName}
                      </span>
                      <span className="text-sm text-slate-500">
                        {allPermissions.length} permissions
                      </span>
                    </div>
                    <p className="text-slate-700">{role.description}</p>
                    {role.inheritsFrom && role.inheritsFrom.length > 0 && (
                      <p className="text-sm text-slate-500 mt-1">
                        Inherits from: {role.inheritsFrom.map(r => ROLES[r]?.displayName).join(', ')}
                      </p>
                    )}
                  </div>
                  <button className="text-slate-400 hover:text-slate-600 ml-4">
                    {isExpanded ? <ChevronUp size={20} /> : <ChevronDown size={20} />}
                  </button>
                </div>

                {isExpanded && (
                  <div className="mt-4 pt-4 border-t border-slate-200">
                    <div className="space-y-4">
                      {Object.entries(groupedPermissions).map(([category, perms]) => (
                        <div key={category}>
                          <h4 className="text-sm font-semibold text-slate-900 mb-2">
                            {category}
                          </h4>
                          <div className="grid grid-cols-1 md:grid-cols-2 gap-2">
                            {perms.map((perm) => {
                              const isDirectPermission = role.permissions.includes(perm);
                              return (
                                <div
                                  key={perm}
                                  className={`text-sm px-3 py-2 rounded-lg ${
                                    isDirectPermission
                                      ? 'bg-blue-50 text-blue-700 font-medium'
                                      : 'bg-slate-50 text-slate-600'
                                  }`}
                                >
                                  <code className="text-xs">{perm}</code>
                                  {!isDirectPermission && (
                                    <span className="ml-2 text-xs text-slate-400">(inherited)</span>
                                  )}
                                </div>
                              );
                            })}
                          </div>
                        </div>
                      ))}
                    </div>
                  </div>
                )}
              </div>
            );
          })}
        </div>
      </div>

      <div className="mt-6 bg-blue-50 border border-blue-200 rounded-lg p-4">
        <h3 className="text-sm font-semibold text-blue-900 mb-2">About Permission Inheritance</h3>
        <p className="text-sm text-blue-700">
          Roles inherit all permissions from their parent roles. For example, ADMIN has all
          permissions from ACCOUNTING_HEAD, FINANCE_STAFF, APPROVER, and REQUESTER. Direct
          permissions are highlighted in blue, while inherited permissions are shown in gray.
        </p>
      </div>
    </div>
  );
}
