import { useState, useEffect } from 'react';
import { Building2, Plus, Edit2, Trash2 } from 'lucide-react';
import { getDepartments } from '../../services/departmentService';
import { Department } from '../../types';

interface DepartmentManagementProps {
  onBack: () => void;
}

export default function DepartmentManagement({ onBack }: DepartmentManagementProps) {
  const [departments, setDepartments] = useState<Department[]>([]);
  const [loading, setLoading] = useState(true);
  const [showCreateModal, setShowCreateModal] = useState(false);

  useEffect(() => {
    loadDepartments();
  }, []);

  const loadDepartments = async () => {
    try {
      const data = await getDepartments();
      setDepartments(data);
    } catch (error) {
      console.error('Error loading departments:', error);
    } finally {
      setLoading(false);
    }
  };

  const getDepartmentTypeLabel = (type: string) => {
    const labels: Record<string, string> = {
      WS: 'Workshop/Warehouse',
      ENGINEERING: 'Engineering',
      OPERATIONS: 'Operations',
      HR_ADMIN_FINANCE: 'HR/Admin/Finance',
      MATERIALS: 'Materials',
      SALES: 'Sales',
    };
    return labels[type] || type;
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h2 className="text-2xl font-bold text-slate-900">Department Management</h2>
          <p className="text-slate-600 mt-1">Manage departments and their budgets</p>
        </div>
        <button
          onClick={() => setShowCreateModal(true)}
          className="inline-flex items-center gap-2 px-4 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
        >
          <Plus size={20} />
          Add Department
        </button>
      </div>

      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        {loading ? (
          <div className="p-8 text-center text-slate-600">Loading departments...</div>
        ) : departments.length === 0 ? (
          <div className="p-8 text-center text-slate-600">No departments found</div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 p-6">
            {departments.map((dept) => (
              <div
                key={dept.id}
                className="border border-slate-200 rounded-lg p-6 hover:shadow-md transition-shadow"
              >
                <div className="flex items-start justify-between mb-4">
                  <div className="h-12 w-12 rounded-lg bg-slate-100 flex items-center justify-center">
                    <Building2 size={24} className="text-slate-600" />
                  </div>
                  <div className="flex gap-2">
                    <button className="text-blue-600 hover:text-blue-900">
                      <Edit2 size={16} />
                    </button>
                    <button className="text-red-600 hover:text-red-900">
                      <Trash2 size={16} />
                    </button>
                  </div>
                </div>

                <h3 className="text-lg font-semibold text-slate-900 mb-1">
                  {dept.department_name}
                </h3>
                <p className="text-sm text-slate-600 mb-4">
                  Code: {dept.department_code}
                </p>

                <div className="space-y-2 text-sm">
                  <div className="flex justify-between">
                    <span className="text-slate-600">Type:</span>
                    <span className="font-medium text-slate-900">
                      {getDepartmentTypeLabel(dept.department_type)}
                    </span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-slate-600">Cost Center:</span>
                    <span className="font-medium text-slate-900">
                      {dept.cost_center || '-'}
                    </span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-slate-600">Budget:</span>
                    <span className="font-medium text-slate-900">
                      ₱{dept.budget_limit?.toLocaleString() || '0'}
                    </span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
