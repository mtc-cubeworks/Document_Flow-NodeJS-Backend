import { useState, useEffect } from 'react';
import { ArrowLeft } from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { createRequisitionForPayment } from '../../services/paymentService';
import { getDepartments } from '../../services/departmentService';
import { Department, PaymentCategory } from '../../types';

interface CreatePaymentProps {
  onBack: () => void;
  onSuccess: () => void;
}

export default function CreatePayment({ onBack, onSuccess }: CreatePaymentProps) {
  const { profile } = useAuth();
  const [loading, setLoading] = useState(false);
  const [departments, setDepartments] = useState<Department[]>([]);
  const [formData, setFormData] = useState({
    series_code: 'S',
    date_needed: new Date().toISOString().split('T')[0],
    requesting_department: 'OPERATIONS',
    payee_name: '',
    payee_details: '',
    amount: 0,
    purpose: '',
    particulars: '',
    category: 'OTHER' as PaymentCategory,
    department_id: '',
  });

  useEffect(() => {
    loadDepartments();
    if (profile?.department_id) {
      setFormData((prev) => ({ ...prev, department_id: profile.department_id! }));
    }
  }, [profile]);

  const loadDepartments = async () => {
    try {
      const data = await getDepartments();
      setDepartments(data);
    } catch (error) {
      console.error('Error loading departments:', error);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);

    try {
      await createRequisitionForPayment(formData);
      onSuccess();
    } catch (error: any) {
      alert(error.message || 'Failed to create payment request');
    } finally {
      setLoading(false);
    }
  };

  const categories: PaymentCategory[] = [
    'SUPPLIER_PAYMENT',
    'UTILITY_PAYMENT',
    'SALARY_ALLOWANCE',
    'PETTY_CASH',
    'REIMBURSEMENT',
    'OTHER',
  ];

  return (
    <div>
      <button
        onClick={onBack}
        className="inline-flex items-center gap-2 text-slate-600 hover:text-slate-900 mb-6"
      >
        <ArrowLeft size={20} />
        Back to List
      </button>

      <div className="bg-white rounded-xl border border-slate-200 p-6">
        <h2 className="text-2xl font-bold text-slate-900 mb-6">
          Create New Payment Request
        </h2>

        <form onSubmit={handleSubmit} className="space-y-6">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Department <span className="text-red-500">*</span>
              </label>
              <select
                required
                value={formData.department_id}
                onChange={(e) =>
                  setFormData({ ...formData, department_id: e.target.value })
                }
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent bg-white text-slate-900"
              >
                <option value="" className="text-slate-500">Select Department</option>
                {departments.map((dept) => (
                  <option key={dept.id} value={dept.id} className="text-slate-900">
                    {dept.department_name}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Payment Category <span className="text-red-500">*</span>
              </label>
              <select
                required
                value={formData.category}
                onChange={(e) =>
                  setFormData({ ...formData, category: e.target.value as PaymentCategory })
                }
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent bg-white text-slate-900"
              >
                {categories.map((cat) => (
                  <option key={cat} value={cat} className="text-slate-900">
                    {cat.replace('_', ' ')}
                  </option>
                ))}
              </select>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Series Code <span className="text-red-500">*</span>
              </label>
              <select
                required
                value={formData.series_code}
                onChange={(e) => setFormData({ ...formData, series_code: e.target.value })}
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent bg-white text-slate-900"
              >
                <option value="S" className="text-slate-900">S - Standard</option>
                <option value="U" className="text-slate-900">U - Urgent</option>
                <option value="G" className="text-slate-900">G - General</option>
              </select>
            </div>

            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Date Needed <span className="text-red-500">*</span>
              </label>
              <input
                type="date"
                required
                value={formData.date_needed}
                onChange={(e) => setFormData({ ...formData, date_needed: e.target.value })}
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              />
            </div>

            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Requesting Department <span className="text-red-500">*</span>
              </label>
              <select
                required
                value={formData.requesting_department}
                onChange={(e) => setFormData({ ...formData, requesting_department: e.target.value })}
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent bg-white text-slate-900"
              >
                <option value="WS" className="text-slate-900">Workshop/Warehouse Supplies</option>
                <option value="ENGINEERING" className="text-slate-900">Engineering</option>
                <option value="OPERATIONS" className="text-slate-900">Operations</option>
                <option value="HR_ADMIN_FINANCE" className="text-slate-900">HR/Admin/Finance</option>
                <option value="MATERIALS" className="text-slate-900">Materials</option>
                <option value="SALES" className="text-slate-900">Sales</option>
              </select>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Payee Name <span className="text-red-500">*</span>
              </label>
              <input
                type="text"
                required
                value={formData.payee_name}
                onChange={(e) => setFormData({ ...formData, payee_name: e.target.value })}
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                placeholder="Enter payee name"
              />
            </div>

            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Amount <span className="text-red-500">*</span>
              </label>
              <input
                type="number"
                required
                min="0.01"
                step="0.01"
                value={formData.amount}
                onChange={(e) =>
                  setFormData({ ...formData, amount: parseFloat(e.target.value) })
                }
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                placeholder="0.00"
              />
            </div>
          </div>

          <div>
            <label className="block text-sm font-medium text-slate-700 mb-2">
              Payee Details
            </label>
            <textarea
              value={formData.payee_details}
              onChange={(e) => setFormData({ ...formData, payee_details: e.target.value })}
              rows={3}
              className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              placeholder="Contact details, address, account information, etc."
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-slate-700 mb-2">
              Particulars (Purpose of Payment) <span className="text-red-500">*</span>
            </label>
            <textarea
              required
              value={formData.particulars}
              onChange={(e) => setFormData({ ...formData, particulars: e.target.value })}
              rows={3}
              className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              placeholder="Specify the purpose of this payment (as it will appear on the form)"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-slate-700 mb-2">
              Additional Notes
            </label>
            <textarea
              value={formData.purpose}
              onChange={(e) => setFormData({ ...formData, purpose: e.target.value })}
              rows={3}
              className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              placeholder="Any additional notes or information"
            />
          </div>

          <div className="flex gap-4 pt-4 border-t border-slate-200">
            <button
              type="button"
              onClick={onBack}
              className="px-6 py-2.5 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50 transition-colors"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={loading}
              className="px-6 py-2.5 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors disabled:opacity-50"
            >
              {loading ? 'Creating...' : 'Create Payment Request'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
