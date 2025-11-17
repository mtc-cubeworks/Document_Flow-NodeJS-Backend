import { useEffect, useState } from 'react';
import { ArrowLeft, Check, X, Package } from 'lucide-react';
import { MaterialIssuanceSlip } from '../../types';
import { materialIssuanceService, IssueMaterialItemRequest } from '../../services/materialIssuanceService';
import { useAuth } from '../../contexts/AuthContext';

interface MaterialIssuanceDetailsProps {
  slipId: string;
  onBack: () => void;
}

export default function MaterialIssuanceDetails({ slipId, onBack }: MaterialIssuanceDetailsProps) {
  const { profile } = useAuth();
  const [slip, setSlip] = useState<MaterialIssuanceSlip | null>(null);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(false);
  const [rejectReason, setRejectReason] = useState('');
  const [showRejectDialog, setShowRejectDialog] = useState(false);
  const [showIssueDialog, setShowIssueDialog] = useState(false);
  const [issuedQuantities, setIssuedQuantities] = useState<Record<string, number>>({});

  useEffect(() => {
    loadSlip();
  }, [slipId]);

  const loadSlip = async () => {
    try {
      const data = await materialIssuanceService.getById(slipId);
      setSlip(data);
      
      // Initialize issued quantities with required quantities
      const quantities: Record<string, number> = {};
      data.items?.forEach((item) => {
        quantities[item.id] = item.required_quantity;
      });
      setIssuedQuantities(quantities);
    } catch (error) {
      console.error('Error loading material issuance slip:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleApprove = async () => {
    if (!window.confirm('Are you sure you want to approve this material issuance slip?')) {
      return;
    }

    setActionLoading(true);
    try {
      await materialIssuanceService.approve(slipId, {});
      alert('Material issuance slip approved successfully');
      await loadSlip();
    } catch (error: any) {
      alert(error.message || 'Failed to approve material issuance slip');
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
      await materialIssuanceService.reject(slipId, { reason: rejectReason });
      alert('Material issuance slip rejected');
      setShowRejectDialog(false);
      await loadSlip();
    } catch (error: any) {
      alert(error.message || 'Failed to reject material issuance slip');
    } finally {
      setActionLoading(false);
    }
  };

  const handleIssue = async () => {
    const items: IssueMaterialItemRequest[] = Object.entries(issuedQuantities).map(([itemId, quantity]) => ({
      itemId,
      issuedQuantity: quantity,
    }));

    setActionLoading(true);
    try {
      await materialIssuanceService.issue(slipId, { items });
      alert('Materials issued successfully');
      setShowIssueDialog(false);
      await loadSlip();
    } catch (error: any) {
      alert(error.message || 'Failed to issue materials');
    } finally {
      setActionLoading(false);
    }
  };

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      PENDING: 'bg-yellow-100 text-yellow-700 border-yellow-200',
      APPROVED: 'bg-green-100 text-green-700 border-green-200',
      REJECTED: 'bg-red-100 text-red-700 border-red-200',
      ISSUED: 'bg-blue-100 text-blue-700 border-blue-200',
    };
    return colors[status] || 'bg-slate-100 text-slate-700 border-slate-200';
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-slate-600">Loading material issuance slip details...</div>
      </div>
    );
  }

  if (!slip) {
    return (
      <div className="text-center py-12">
        <p className="text-slate-600 mb-4">Material issuance slip not found</p>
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

  const canApprove = slip.status === 'PENDING' && profile?.role === 'APPROVER';
  const canIssue = slip.status === 'APPROVED';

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
              <h2 className="text-2xl font-bold text-slate-900">{slip.mis_number}</h2>
              <p className="text-slate-600 mt-1">Material Issuance Slip Details</p>
            </div>
            <span
              className={`px-4 py-2 rounded-lg text-sm font-medium border ${getStatusColor(
                slip.status
              )}`}
            >
              {slip.status}
            </span>
          </div>
        </div>

        <div className="p-6">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mb-6">
            <div>
              <label className="block text-sm font-medium text-slate-500 mb-1">Project Number</label>
              <p className="text-slate-900 font-semibold">{slip.project_number}</p>
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-500 mb-1">Charged To</label>
              <p className="text-slate-900">{slip.charged_to}</p>
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-500 mb-1">Date</label>
              <p className="text-slate-900">
                {new Date(slip.date).toLocaleDateString('en-US', {
                  year: 'numeric',
                  month: 'long',
                  day: 'numeric',
                })}
              </p>
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-500 mb-1">Department</label>
              <p className="text-slate-900">{slip.department?.department_name || 'N/A'}</p>
            </div>
          </div>

          {slip.remarks && (
            <div className="mb-6">
              <label className="block text-sm font-medium text-slate-500 mb-1">Remarks</label>
              <p className="text-slate-900 whitespace-pre-wrap">{slip.remarks}</p>
            </div>
          )}

          <div className="border-t border-slate-200 pt-6 mb-6">
            <h3 className="font-semibold text-slate-900 mb-4">Material Items</h3>
            <div className="space-y-3">
              {slip.items?.map((item, index) => (
                <div key={item.id} className="p-4 bg-slate-50 rounded-lg border border-slate-200">
                  <div className="flex items-start justify-between mb-2">
                    <div className="flex-1">
                      <div className="font-medium text-slate-900 mb-1">
                        {index + 1}. {item.description}
                      </div>
                      <div className="text-sm text-slate-600">
                        <span className="font-medium">UOM:</span> {item.uom} |{' '}
                        <span className="font-medium">Required:</span> {item.required_quantity} |{' '}
                        <span className="font-medium">Issued:</span> {item.issued_quantity}
                      </div>
                      {item.remarks && (
                        <div className="text-sm text-slate-600 mt-1">
                          <span className="font-medium">Remarks:</span> {item.remarks}
                        </div>
                      )}
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="border-t border-slate-200 pt-6 space-y-4">
            <h3 className="font-semibold text-slate-900 mb-4">Tracking Information</h3>
            
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block text-sm font-medium text-slate-500 mb-1">Issued By</label>
                <p className="text-slate-900">
                  {slip.issued_by
                    ? `${slip.issued_by.firstName} ${slip.issued_by.lastName}`
                    : 'N/A'}
                </p>
              </div>

              {slip.approved_by && (
                <>
                  <div>
                    <label className="block text-sm font-medium text-slate-500 mb-1">Approved By</label>
                    <p className="text-slate-900">
                      {slip.approved_by.firstName} {slip.approved_by.lastName}
                    </p>
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-slate-500 mb-1">Approval Date</label>
                    <p className="text-slate-900">
                      {slip.approved_date
                        ? new Date(slip.approved_date).toLocaleDateString('en-US', {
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

              {slip.received_by && (
                <div>
                  <label className="block text-sm font-medium text-slate-500 mb-1">Received By</label>
                  <p className="text-slate-900">
                    {slip.received_by.firstName} {slip.received_by.lastName}
                  </p>
                </div>
              )}

              {slip.issued_date && (
                <div>
                  <label className="block text-sm font-medium text-slate-500 mb-1">Issue Date</label>
                  <p className="text-slate-900">
                    {new Date(slip.issued_date).toLocaleDateString('en-US', {
                      year: 'numeric',
                      month: 'long',
                      day: 'numeric',
                      hour: '2-digit',
                      minute: '2-digit',
                    })}
                  </p>
                </div>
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
              <h4 className="font-semibold text-slate-900 mb-3">Reject Material Issuance Slip</h4>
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

          {canIssue && (
            <div className="mt-6 pt-6 border-t border-slate-200">
              <button
                onClick={() => setShowIssueDialog(true)}
                className="w-full inline-flex items-center justify-center gap-2 px-6 py-3 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors"
              >
                <Package size={20} />
                Issue Materials
              </button>
            </div>
          )}

          {showIssueDialog && (
            <div className="mt-6 pt-6 border-t border-slate-200">
              <h4 className="font-semibold text-slate-900 mb-3">Issue Materials</h4>
              <p className="text-sm text-slate-600 mb-4">
                Confirm the quantities to be issued for each item
              </p>
              <div className="space-y-3 mb-4">
                {slip.items?.map((item) => (
                  <div key={item.id} className="p-4 bg-slate-50 rounded-lg border border-slate-200">
                    <div className="mb-2">
                      <div className="font-medium text-slate-900">{item.description}</div>
                      <div className="text-sm text-slate-600">
                        Required: {item.required_quantity} {item.uom}
                      </div>
                    </div>
                    <div>
                      <label className="block text-sm font-medium text-slate-700 mb-1">
                        Issued Quantity
                      </label>
                      <input
                        type="number"
                        min="0"
                        step="0.01"
                        value={issuedQuantities[item.id] || 0}
                        onChange={(e) =>
                          setIssuedQuantities({
                            ...issuedQuantities,
                            [item.id]: parseFloat(e.target.value) || 0,
                          })
                        }
                        className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                      />
                    </div>
                  </div>
                ))}
              </div>
              <div className="flex gap-4">
                <button
                  onClick={() => setShowIssueDialog(false)}
                  className="px-6 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50 transition-colors"
                >
                  Cancel
                </button>
                <button
                  onClick={handleIssue}
                  disabled={actionLoading}
                  className="flex-1 px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  {actionLoading ? 'Issuing...' : 'Confirm Issue'}
                </button>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
