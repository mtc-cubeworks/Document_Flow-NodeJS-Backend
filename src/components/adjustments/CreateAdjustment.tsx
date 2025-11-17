import { useState, useEffect } from 'react';
import { ArrowLeft } from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { adjustmentService } from '../../services/adjustmentService';
import { userService } from '../../services/userService';
import { User } from '../../types';

interface CreateAdjustmentProps {
  onBack: () => void;
  onSuccess: () => void;
}

export default function CreateAdjustment({ onBack, onSuccess }: CreateAdjustmentProps) {
  const { profile } = useAuth();
  const [loading, setLoading] = useState(false);
  const [businessManagers, setBusinessManagers] = useState<User[]>([]);
  
  const [purpose, setPurpose] = useState('');
  const [details, setDetails] = useState('');
  const [amountAdjusted, setAmountAdjusted] = useState('');
  const [businessManagerId, setBusinessManagerId] = useState('');

  useEffect(() => {
    loadBusinessManagers();
  }, []);

  const loadBusinessManagers = async () => {
    try {
      const users = await userService.getUsers();
      // Filter for business managers or approvers
      const managers = users.filter(
        (u: User) => u.role === 'APPROVER' || u.position?.toLowerCase().includes('manager')
      );
      setBusinessManagers(managers);
    } catch (error) {
      console.error('Error loading business managers:', error);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);

    try {
      const amount = parseFloat(amountAdjusted);
      if (isNaN(amount) || amount <= 0) {
        alert('Please enter a valid amount');
        setLoading(false);
        return;
      }

      await adjustmentService.create({
        purpose,
        details,
        amountAdjusted: amount,
        businessManagerId: businessManagerId || undefined,
      });

      // Show success message
      if (amount < 1000) {
        alert('Adjustment request created and auto-approved (amount < $1,000)');
      } else {
        alert('Adjustment request created successfully and pending approval');
      }

      onSuccess();
    } catch (error: any) {
      alert(error.message || 'Failed to create adjustment request');
    } finally {
      setLoading(false);
    }
  };

  const amount = parseFloat(amountAdjusted) || 0;
  const willAutoApprove = amount > 0 && amount < 1000;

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
        <h2 className="text-2xl font-bold text-slate-900 mb-2">Create Adjustment Request</h2>
        <p className="text-slate-600 mb-6">
          Request for Adjustment (RFA) - Submit payment adjustment requests
        </p>

        {willAutoApprove && (
          <div className="mb-6 p-4 bg-blue-50 border border-blue-200 rounded-lg">
            <p className="text-sm text-blue-800">
              <strong>Auto-Approval:</strong> This adjustment will be automatically approved because
              the amount is less than $1,000.
            </p>
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-6">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div className="md:col-span-2">
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Purpose <span className="text-red-500">*</span>
              </label>
              <input
                type="text"
                required
                value={purpose}
                onChange={(e) => setPurpose(e.target.value)}
                placeholder="Brief summary of the adjustment purpose"
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              />
            </div>

            <div className="md:col-span-2">
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Details <span className="text-red-500">*</span>
              </label>
              <textarea
                required
                value={details}
                onChange={(e) => setDetails(e.target.value)}
                placeholder="Detailed explanation of why this adjustment is needed..."
                rows={4}
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent resize-none"
              />
            </div>

            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Adjustment Amount <span className="text-red-500">*</span>
              </label>
              <div className="relative">
                <span className="absolute left-4 top-1/2 -translate-y-1/2 text-slate-500">$</span>
                <input
                  type="number"
                  required
                  step="0.01"
                  min="0.01"
                  value={amountAdjusted}
                  onChange={(e) => setAmountAdjusted(e.target.value)}
                  placeholder="0.00"
                  className="w-full pl-8 pr-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
              <p className="mt-1 text-xs text-slate-500">
                Amounts under $1,000 will be automatically approved
              </p>
            </div>

            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Business Manager
              </label>
              <select
                value={businessManagerId}
                onChange={(e) => setBusinessManagerId(e.target.value)}
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              >
                <option value="">Select Business Manager (Optional)</option>
                {businessManagers.map((manager) => (
                  <option key={manager.id} value={manager.id}>
                    {manager.firstName} {manager.lastName} - {manager.position}
                  </option>
                ))}
              </select>
              <p className="mt-1 text-xs text-slate-500">
                Select a business manager to route for approval if needed
              </p>
            </div>
          </div>

          <div className="bg-slate-50 rounded-lg p-4">
            <h3 className="font-medium text-slate-900 mb-2">Summary</h3>
            <div className="space-y-1 text-sm text-slate-600">
              <div className="flex justify-between">
                <span>Requested by:</span>
                <span className="font-medium text-slate-900">
                  {profile?.firstName} {profile?.lastName}
                </span>
              </div>
              <div className="flex justify-between">
                <span>Adjustment Amount:</span>
                <span className="font-medium text-slate-900">
                  ${amount.toLocaleString('en-US', {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2,
                  })}
                </span>
              </div>
              <div className="flex justify-between">
                <span>Status:</span>
                <span
                  className={`font-medium ${
                    willAutoApprove ? 'text-green-600' : 'text-yellow-600'
                  }`}
                >
                  {willAutoApprove ? 'Will be Auto-Approved' : 'Will Require Approval'}
                </span>
              </div>
            </div>
          </div>

          <div className="flex gap-4 pt-4">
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
              className="flex-1 px-6 py-2.5 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
            >
              {loading ? 'Creating...' : 'Create Adjustment Request'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
