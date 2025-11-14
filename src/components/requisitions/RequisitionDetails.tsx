import { useEffect, useState } from 'react';
import { ArrowLeft, CheckCircle, XCircle, Send } from 'lucide-react';
import { RequisitionSlip, ApprovalRecord } from '../../types';
import {
  getRequisitionSlip,
  submitRequisitionSlip,
  approveRequisition,
  rejectRequisition,
  getApprovalHistory,
} from '../../services/requisitionService';
import { useAuth } from '../../contexts/AuthContext';

interface RequisitionDetailsProps {
  requisitionId: string;
  onBack: () => void;
}

export default function RequisitionDetails({
  requisitionId,
  onBack,
}: RequisitionDetailsProps) {
  const { profile } = useAuth();
  const [requisition, setRequisition] = useState<RequisitionSlip | null>(null);
  const [approvalHistory, setApprovalHistory] = useState<ApprovalRecord[]>([]);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(false);
  const [comments, setComments] = useState('');

  useEffect(() => {
    loadRequisition();
    loadApprovalHistory();
  }, [requisitionId]);

  const loadRequisition = async () => {
    try {
      const data = await getRequisitionSlip(requisitionId);
      setRequisition(data);
    } catch (error) {
      console.error('Error loading requisition:', error);
    } finally {
      setLoading(false);
    }
  };

  const loadApprovalHistory = async () => {
    try {
      const history = await getApprovalHistory('REQUISITION_SLIP', requisitionId);
      setApprovalHistory(history);
    } catch (error) {
      console.error('Error loading approval history:', error);
    }
  };

  const handleSubmit = async () => {
    setActionLoading(true);
    try {
      await submitRequisitionSlip(requisitionId);
      loadRequisition();
      loadApprovalHistory();
    } catch (error: any) {
      alert(error.message || 'Failed to submit requisition');
    } finally {
      setActionLoading(false);
    }
  };

  const handleApprove = async () => {
    setActionLoading(true);
    try {
      await approveRequisition(requisitionId, comments);
      loadRequisition();
      loadApprovalHistory();
      setComments('');
    } catch (error: any) {
      alert(error.message || 'Failed to approve requisition');
    } finally {
      setActionLoading(false);
    }
  };

  const handleReject = async () => {
    if (!comments.trim()) {
      alert('Please provide comments for rejection');
      return;
    }
    setActionLoading(true);
    try {
      await rejectRequisition(requisitionId, comments);
      loadRequisition();
      loadApprovalHistory();
      setComments('');
    } catch (error: any) {
      alert(error.message || 'Failed to reject requisition');
    } finally {
      setActionLoading(false);
    }
  };

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      DRAFT: 'bg-slate-100 text-slate-700',
      SUBMITTED: 'bg-blue-100 text-blue-700',
      PENDING_APPROVAL: 'bg-yellow-100 text-yellow-700',
      APPROVED: 'bg-green-100 text-green-700',
      REJECTED: 'bg-red-100 text-red-700',
      CANCELLED: 'bg-gray-100 text-gray-700',
      COMPLETED: 'bg-emerald-100 text-emerald-700',
    };
    return colors[status] || 'bg-slate-100 text-slate-700';
  };

  const canApprove =
    requisition &&
    (requisition.status === 'SUBMITTED' || requisition.status === 'PENDING_APPROVAL') &&
    profile?.role &&
    ['APPROVER', 'DEPARTMENT_HEAD', 'ADMIN'].includes(profile.role);

  const canSubmit =
    requisition &&
    requisition.status === 'DRAFT' &&
    requisition.requester_id === profile?.id;

  if (loading) {
    return <div className="text-center py-12">Loading requisition details...</div>;
  }

  if (!requisition) {
    return <div className="text-center py-12">Requisition not found</div>;
  }

  const totalCost = requisition.items?.reduce(
    (sum, item) => sum + item.estimated_cost * item.quantity,
    0
  );

  return (
    <div>
      <button
        onClick={onBack}
        className="inline-flex items-center gap-2 text-slate-600 hover:text-slate-900 mb-6"
      >
        <ArrowLeft size={20} />
        Back to List
      </button>

      <div className="bg-white rounded-xl border border-slate-200 p-6 mb-6">
        <div className="flex items-start justify-between mb-6">
          <div>
            <h2 className="text-2xl font-bold text-slate-900 mb-2">
              {requisition.requisition_number}
            </h2>
            <p className="text-slate-600">
              Requested by {requisition.requester?.first_name}{' '}
              {requisition.requester?.last_name} on{' '}
              {new Date(requisition.request_date).toLocaleDateString()}
            </p>
          </div>
          <span
            className={`px-4 py-2 rounded-full text-sm font-medium ${getStatusColor(
              requisition.status
            )}`}
          >
            {requisition.status.replace('_', ' ')}
          </span>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mb-6">
          <div>
            <p className="text-sm text-slate-600 mb-1">Department</p>
            <p className="font-medium text-slate-900">
              {requisition.department?.department_name || 'N/A'}
            </p>
          </div>
          <div>
            <p className="text-sm text-slate-600 mb-1">Purpose</p>
            <p className="font-medium text-slate-900">{requisition.purpose}</p>
          </div>
        </div>

        <div className="mb-6">
          <h3 className="text-lg font-bold text-slate-900 mb-4">Request Items</h3>
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead className="bg-slate-50 border-b border-slate-200">
                <tr>
                  <th className="px-4 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Description
                  </th>
                  <th className="px-4 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Quantity
                  </th>
                  <th className="px-4 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Unit
                  </th>
                  <th className="px-4 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Unit Cost
                  </th>
                  <th className="px-4 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Total
                  </th>
                  <th className="px-4 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Specification
                  </th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-200">
                {requisition.items?.map((item) => (
                  <tr key={item.id}>
                    <td className="px-4 py-3 text-slate-900">{item.description}</td>
                    <td className="px-4 py-3 text-slate-600">{item.quantity}</td>
                    <td className="px-4 py-3 text-slate-600">{item.unit}</td>
                    <td className="px-4 py-3 text-slate-600">
                      ${item.estimated_cost.toFixed(2)}
                    </td>
                    <td className="px-4 py-3 font-medium text-slate-900">
                      ${(item.quantity * item.estimated_cost).toFixed(2)}
                    </td>
                    <td className="px-4 py-3 text-slate-600">{item.specification || '-'}</td>
                  </tr>
                ))}
              </tbody>
              <tfoot className="bg-slate-50 border-t-2 border-slate-300">
                <tr>
                  <td colSpan={4} className="px-4 py-3 text-right font-bold text-slate-900">
                    Total Estimated Cost:
                  </td>
                  <td colSpan={2} className="px-4 py-3 font-bold text-slate-900">
                    ${totalCost?.toFixed(2) || '0.00'}
                  </td>
                </tr>
              </tfoot>
            </table>
          </div>
        </div>

        {canSubmit && (
          <div className="border-t border-slate-200 pt-6">
            <button
              onClick={handleSubmit}
              disabled={actionLoading}
              className="inline-flex items-center gap-2 px-6 py-3 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors disabled:opacity-50"
            >
              <Send size={20} />
              Submit for Approval
            </button>
          </div>
        )}

        {canApprove && (
          <div className="border-t border-slate-200 pt-6">
            <label className="block text-sm font-medium text-slate-700 mb-2">Comments</label>
            <textarea
              value={comments}
              onChange={(e) => setComments(e.target.value)}
              rows={3}
              className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent mb-4"
              placeholder="Add your comments here..."
            />
            <div className="flex gap-4">
              <button
                onClick={handleApprove}
                disabled={actionLoading}
                className="inline-flex items-center gap-2 px-6 py-3 bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors disabled:opacity-50"
              >
                <CheckCircle size={20} />
                Approve
              </button>
              <button
                onClick={handleReject}
                disabled={actionLoading}
                className="inline-flex items-center gap-2 px-6 py-3 bg-red-600 text-white rounded-lg hover:bg-red-700 transition-colors disabled:opacity-50"
              >
                <XCircle size={20} />
                Reject
              </button>
            </div>
          </div>
        )}
      </div>

      {approvalHistory.length > 0 && (
        <div className="bg-white rounded-xl border border-slate-200 p-6">
          <h3 className="text-lg font-bold text-slate-900 mb-4">Approval History</h3>
          <div className="space-y-4">
            {approvalHistory.map((record) => (
              <div key={record.id} className="border-l-4 border-slate-300 pl-4">
                <div className="flex items-start justify-between mb-1">
                  <p className="font-medium text-slate-900">
                    {record.approver?.first_name} {record.approver?.last_name}
                  </p>
                  <span className="text-sm text-slate-600">
                    {new Date(record.timestamp).toLocaleString()}
                  </span>
                </div>
                <p className="text-sm text-slate-600 mb-1">
                  Action: <span className="font-medium">{record.action}</span> (Level{' '}
                  {record.level})
                </p>
                {record.comments && (
                  <p className="text-sm text-slate-700 italic">{record.comments}</p>
                )}
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}
