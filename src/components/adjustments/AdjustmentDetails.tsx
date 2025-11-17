import { useEffect, useState } from 'react';
import { ArrowLeft, Check, X, DollarSign } from 'lucide-react';
import { AdjustmentRequest } from '../../types';
import { adjustmentService } from '../../services/adjustmentService';
import { useAuth } from '../../contexts/AuthContext';

interface AdjustmentDetailsProps {
  adjustmentId: string;
  onBack: () => void;
}

export default function AdjustmentDetails({ adjustmentId, onBack }: AdjustmentDetailsProps) {
  const { profile } = useAuth();
  const [adjustment, setAdjustment] = useState<AdjustmentRequest | null>(null);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(false);
  const [rejectReason, setRejectReason] = useState('');
  const [showRejectDialog, setShowRejectDialog] = useState(false);

  useEffect(() => {
    loadAdjustment();
  }, [adjustmentId]);

  const loadAdjustment = async () => {
    try {
      const data = await adjustmentService.getById(adjustmentId);
      setAdjustment(data);
    } catch (error) {
      console.error('Error loading adjustment:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleApprove = async () => {
    if (!window.confirm('Are you sure you want to approve this adjustment request?')) {
      return;
    }

    setActionLoading(true);
    try {
      await adjustmentService.approve(adjustmentId, {});
      alert('Adjustment request approved successfully');
      await loadAdjustment();
    } catch (error: any) {
      alert(error.message || 'Failed to approve adjustment');
    } finally {
      setActionLoading(false);
    }
  };

  const handleReject = async () => {
    if (!rejectReason.trim()) {
      alert('Please provide a reason for rejection');
      return;
    }

    setActionLoading(true);
    try {
      await adjustmentService.reject(adjustmentId, { reason: rejectReason });
      alert('Adjustment request rejected');
      setShowRejectDialog(false);
      await loadAdjustment();
    } catch (error: any) {
      alert(error.message || 'Failed to reject adjustment');
    } finally {
      setActionLoading(false);
    }
  };

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      PENDING: 'bg-yellow-100 text-yellow-700 border-yellow-200',
      APPROVED: 'bg-green-100 text-green-700 border-green-200',
      REJECTED: 'bg-red-100 text-red-700 border-red-200',
    };
    return colors[status] || 'bg-slate-100 text-slate-700 border-slate-200';
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-slate-600">Loading adjustment details...</div>
      </div>
    );
  }

  if (!adjustment) {
    return (
      <div className="text-center py-12">
        <p className="text-slate-600 mb-4">Adjustment request not found</p>
        <button
          onClick={onBack}
          className="inline-flex items-center gap-2 px-6 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
        >
          <ArrowLeft size={20} />
          Back to List
        </button>
      </div>
    );
  }

  const canApprove = adjustment.status === 'PENDING' && profile?.role === 'APPROVER';

  return (
    <div>
      <button
        onClick={onBack}
        className="inline-flex items-center gap-2 text-slate-600 hover:text-slate-900 mb-6"
      >
        <ArrowLeft size={20} />
        Back to List
      </button>

      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        <div className="bg-slate-50 px-6 py-4 border-b border-slate-200">
          <div className="flex items-center justify-between">
            <div>
              <h2 className="text-2xl font-bold text-slate-900">{adjustment.rfa_number}</h2>
              <p className="text-slate-600 mt-1">Adjustment Request Details</p>
            </div>
            <div className="flex items-center gap-3">
              <span
                className={`px-4 py-2 rounded-lg text-sm font-medium border ${getStatusColor(
                  adjustment.status
                )}`}
              >
                {adjustment.status}
              </span>
              {adjustment.amount_adjusted < 1000 && adjustment.status === 'APPROVED' && (
                <span className="px-4 py-2 rounded-lg text-sm font-medium bg-blue-100 text-blue-700 border border-blue-200">
                  AUTO-APPROVED
                </span>
              )}
            </div>
          </div>
        </div>

        <div className="p-6">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mb-6">
            <div>
              <label className="block text-sm font-medium text-slate-500 mb-1">Request Date</label>
              <p className="text-slate-900">
                {new Date(adjustment.request_date).toLocaleDateString('en-US', {
                  year: 'numeric',
                  month: 'long',
                  day: 'numeric',
                })}
              </p>
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-500 mb-1">
                Adjustment Amount
              </label>
              <div className="flex items-center gap-2">
                <DollarSign size={20} className="text-slate-400" />
                <p className="text-2xl font-bold text-slate-900">
                  {adjustment.amount_adjusted.toLocaleString('en-US', {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2,
                  })}
                </p>
              </div>
            </div>
          </div>

          <div className="space-y-6 mb-6">
            <div>
              <label className="block text-sm font-medium text-slate-500 mb-1">Purpose</label>
              <p className="text-slate-900">{adjustment.purpose}</p>
            </div>

            <div>
              <label className="block text-sm font-medium text-slate-500 mb-1">Details</label>
              <p className="text-slate-900 whitespace-pre-wrap">{adjustment.details}</p>
            </div>
          </div>

          <div className="border-t border-slate-200 pt-6 space-y-4">
            <h3 className="font-semibold text-slate-900 mb-4">Request Information</h3>
            
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block text-sm font-medium text-slate-500 mb-1">
                  Requested By
                </label>
                <p className="text-slate-900">
                  {adjustment.requested_by
                    ? `${adjustment.requested_by.firstName} ${adjustment.requested_by.lastName}`
                    : 'N/A'}
                </p>
              </div>

              {adjustment.business_manager && (
                <div>
                  <label className="block text-sm font-medium text-slate-500 mb-1">
                    Business Manager
                  </label>
                  <p className="text-slate-900">
                    {adjustment.business_manager.firstName} {adjustment.business_manager.lastName}
                  </p>
                </div>
              )}

              {adjustment.approved_by && (
                <>
                  <div>
                    <label className="block text-sm font-medium text-slate-500 mb-1">
                      Approved By
                    </label>
                    <p className="text-slate-900">
                      {adjustment.approved_by.firstName} {adjustment.approved_by.lastName}
                    </p>
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-slate-500 mb-1">
                      Approval Date
                    </label>
                    <p className="text-slate-900">
                      {adjustment.approved_date
                        ? new Date(adjustment.approved_date).toLocaleDateString('en-US', {
                            year: 'numeric',
                            month: 'long',
                            day: 'numeric',
                            hour: '2-digit',
                            minute: '2-digit',
                          })
                        : 'N/A'}
                    </p>
                  </div>
                </>
              )}
            </div>
          </div>

          {canApprove && !showRejectDialog && (
            <div className="mt-6 pt-6 border-t border-slate-200 flex gap-4">
              <button
                onClick={() => setShowRejectDialog(true)}
                disabled={actionLoading}
                className="flex-1 inline-flex items-center justify-center gap-2 px-6 py-3 bg-red-600 text-white rounded-lg hover:bg-red-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
              >
                <X size={20} />
                Reject
              </button>
              <button
                onClick={handleApprove}
                disabled={actionLoading}
                className="flex-1 inline-flex items-center justify-center gap-2 px-6 py-3 bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
              >
                <Check size={20} />
                Approve
              </button>
            </div>
          )}

          {showRejectDialog && (
            <div className="mt-6 pt-6 border-t border-slate-200">
              <h4 className="font-semibold text-slate-900 mb-3">Reject Adjustment Request</h4>
              <textarea
                value={rejectReason}
                onChange={(e) => setRejectReason(e.target.value)}
                placeholder="Please provide a reason for rejection..."
                rows={4}
                className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent resize-none mb-4"
              />
              <div className="flex gap-4">
                <button
                  onClick={() => {
                    setShowRejectDialog(false);
                    setRejectReason('');
                  }}
                  className="px-6 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50 transition-colors"
                >
                  Cancel
                </button>
                <button
                  onClick={handleReject}
                  disabled={actionLoading || !rejectReason.trim()}
                  className="flex-1 px-6 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  {actionLoading ? 'Rejecting...' : 'Confirm Rejection'}
                </button>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
