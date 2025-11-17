import { useState, useEffect } from 'react';
import { ArrowLeft } from 'lucide-react';
import { User } from '../../types';
import * as cashAdvanceService from '../../services/cashAdvanceService';
import { userService } from '../../services/userService';

interface CreateCashAdvanceProps {
  onBack: () => void;
  onSuccess: () => void;
}

export default function CreateCashAdvance({ onBack, onSuccess }: CreateCashAdvanceProps) {
  const [loading, setLoading] = useState(false);
  const [users, setUsers] = useState<User[]>([]);
  const [formData, setFormData] = useState({
    employee_id: '',
    employee_name: '',
    cash_advance_amount: '',
    repayment_amount: '',
    repayment_terms: '',
    signed_date: new Date().toISOString().split('T')[0],
    purpose: '',
    notes: '',
  });

  useEffect(() => {
    loadUsers();
  }, []);

  const loadUsers = async () => {
    try {
      const data = await userService.getUsers();
      setUsers(data);
    } catch (error) {
      console.error('Error loading users:', error);
    }
  };

  const handleEmployeeChange = (employeeId: string) => {
    const user = users.find(u => u.id === employeeId);
    setFormData({
      ...formData,
      employee_id: employeeId,
      employee_name: user ? `${user.firstName} ${user.lastName}` : '',
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!formData.employee_id) {
      alert('Please select an employee');
      return;
    }
    if (!formData.employee_name.trim()) {
      alert('Please provide employee name');
      return;
    }
    if (!formData.cash_advance_amount || parseFloat(formData.cash_advance_amount) <= 0) {
      alert('Please provide a valid cash advance amount');
      return;
    }
    if (!formData.repayment_amount || parseFloat(formData.repayment_amount) <= 0) {
      alert('Please provide a valid repayment amount');
      return;
    }
    if (!formData.signed_date) {
      alert('Please provide signed date');
      return;
    }

    try {
      setLoading(true);
      await cashAdvanceService.create({
        employee_id: formData.employee_id,
        employee_name: formData.employee_name,
        cash_advance_amount: parseFloat(formData.cash_advance_amount),
        repayment_amount: parseFloat(formData.repayment_amount),
        repayment_terms: formData.repayment_terms || undefined,
        signed_date: new Date(formData.signed_date).toISOString(),
        purpose: formData.purpose || undefined,
        notes: formData.notes || undefined,
      });
      onSuccess();
    } catch (error) {
      console.error('Error creating cash advance:', error);
      alert('Failed to create cash advance agreement');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="max-w-3xl mx-auto">
      <div className="mb-6">
        <button
          onClick={onBack}
          className="flex items-center gap-2 text-slate-600 hover:text-slate-900 mb-4"
        >
          <ArrowLeft className="w-4 h-4" />
          Back to Cash Advances
        </button>
        <h1 className="text-2xl font-bold text-slate-900">New Cash Advance Agreement</h1>
        <p className="text-slate-600 mt-1">Create a new cash advance agreement for an employee</p>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        {/* Employee Selection */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4">Employee Information</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Select Employee <span className="text-red-500">*</span>
              </label>
              <select
                value={formData.employee_id}
                onChange={e => handleEmployeeChange(e.target.value)}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                required
              >
                <option value="">Select an employee...</option>
                {users.map(user => (
                  <option key={user.id} value={user.id}>
                    {user.firstName} {user.lastName} ({user.email})
                  </option>
                ))}
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Employee Name <span className="text-red-500">*</span>
              </label>
              <input
                type="text"
                value={formData.employee_name}
                onChange={e => setFormData({ ...formData, employee_name: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                placeholder="Enter employee full name"
                required
              />
            </div>
          </div>
        </div>

        {/* Agreement Details */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4">Agreement Details</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Cash Advance Amount <span className="text-red-500">*</span>
              </label>
              <input
                type="number"
                step="0.01"
                min="0.01"
                value={formData.cash_advance_amount}
                onChange={e => setFormData({ ...formData, cash_advance_amount: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                placeholder="0.00"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Repayment Amount <span className="text-red-500">*</span>
              </label>
              <input
                type="number"
                step="0.01"
                min="0.01"
                value={formData.repayment_amount}
                onChange={e => setFormData({ ...formData, repayment_amount: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                placeholder="0.00"
                required
              />
            </div>
            <div className="md:col-span-2">
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Repayment Terms
              </label>
              <textarea
                value={formData.repayment_terms}
                onChange={e => setFormData({ ...formData, repayment_terms: e.target.value })}
                rows={3}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                placeholder="e.g., Deduct ₱5,000 per month for 6 months"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Signed Date <span className="text-red-500">*</span>
              </label>
              <input
                type="date"
                value={formData.signed_date}
                onChange={e => setFormData({ ...formData, signed_date: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                required
              />
            </div>
          </div>
        </div>

        {/* Additional Information */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4">Additional Information</h2>
          <div className="space-y-6">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Purpose
              </label>
              <textarea
                value={formData.purpose}
                onChange={e => setFormData({ ...formData, purpose: e.target.value })}
                rows={3}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                placeholder="Describe the purpose of this cash advance..."
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Additional Notes
              </label>
              <textarea
                value={formData.notes}
                onChange={e => setFormData({ ...formData, notes: e.target.value })}
                rows={3}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                placeholder="Any additional information..."
              />
            </div>
          </div>
        </div>

        {/* Actions */}
        <div className="flex gap-3 justify-end">
          <button
            type="button"
            onClick={onBack}
            className="px-6 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50 transition-colors"
          >
            Cancel
          </button>
          <button
            type="submit"
            disabled={loading}
            className="px-6 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors disabled:opacity-50"
          >
            {loading ? 'Creating...' : 'Create Cash Advance'}
          </button>
        </div>
      </form>
    </div>
  );
}
