import { useEffect, useState } from 'react';
import { ArrowLeft, Check, X, Users } from 'lucide-react';
import { PersonnelRequest } from '../../types';
import { personnelRequestService } from '../../services/personnelRequestService';
import { useAuth } from '../../contexts/AuthContext';

interface PersonnelRequestDetailsProps {
  requestId: string;
  onBack: () => void;
}

export default function PersonnelRequestDetails({ requestId, onBack }: PersonnelRequestDetailsProps) {
  const { profile } = useAuth();
  const [request, setRequest] = useState<PersonnelRequest | null>(null);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(false);
  const [showRejectDialog, setShowRejectDialog] = useState(false);
  const [rejectReason, setRejectReason] = useState('');

  useEffect(() => {
    loadRequest();
  }, [requestId]);

  const loadRequest = async () => {
    try {
      const data = await personnelRequestService.getById(requestId);
      setRequest(data);
    } catch (error) {
      console.error('Error loading personnel request:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async () => {
    if (!window.confirm('Submit this request for HR review?')) return;

    setActionLoading(true);
    try {
      await personnelRequestService.submit(requestId);
      alert('Request submitted successfully');
      await loadRequest();
    } catch (error: any) {
      alert(error.response?.data?.message || 'Failed to submit request');
    } finally {
      setActionLoading(false);
    }
  };

  const handleReview = async () => {
    if (!window.confirm('Move this request to pending approval?')) return;

    setActionLoading(true);
    try {
      await personnelRequestService.review(requestId, {});
      alert('Request reviewed successfully');
      await loadRequest();
    } catch (error: any) {
      alert(error.response?.data?.message || 'Failed to review request');
    } finally {
      setActionLoading(false);
    }
  };

  const handleApprove = async () => {
    if (!window.confirm('Approve this personnel request?')) return;

    setActionLoading(true);
    try {
      await personnelRequestService.approve(requestId, {});
      alert('Request approved successfully');
      await loadRequest();
    } catch (error: any) {
      alert(error.response?.data?.message || 'Failed to approve request');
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
      await personnelRequestService.reject(requestId, { reason: rejectReason });
      alert('Request rejected');
      setShowRejectDialog(false);
      await loadRequest();
    } catch (error: any) {
      alert(error.response?.data?.message || 'Failed to reject request');
    } finally {
      setActionLoading(false);
    }
  };

  const handleMarkAsRecruiting = async () => {
    if (!window.confirm('Mark this request as recruiting?')) return;

    setActionLoading(true);
    try {
      await personnelRequestService.markAsRecruiting(requestId);
      alert('Status updated to recruiting');
      await loadRequest();
    } catch (error: any) {
      alert(error.response?.data?.message || 'Failed to update status');
    } finally {
      setActionLoading(false);
    }
  };

  const handleMarkAsFilled = async () => {
    if (!window.confirm('Mark this position as filled?')) return;

    setActionLoading(true);
    try {
      await personnelRequestService.markAsFilled(requestId);
      alert('Position marked as filled');
      await loadRequest();
    } catch (error: any) {
      alert(error.response?.data?.message || 'Failed to update status');
    } finally {
      setActionLoading(false);
    }
  };

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      DRAFT: 'bg-slate-100 text-slate-700 border-slate-200',
      HR_REVIEW: 'bg-purple-100 text-purple-700 border-purple-200',
      PENDING_APPROVAL: 'bg-yellow-100 text-yellow-700 border-yellow-200',
      APPROVED: 'bg-green-100 text-green-700 border-green-200',
      REJECTED: 'bg-red-100 text-red-700 border-red-200',
      RECRUITING: 'bg-indigo-100 text-indigo-700 border-indigo-200',
      FILLED: 'bg-emerald-100 text-emerald-700 border-emerald-200',
    };
    return colors[status] || 'bg-slate-100 text-slate-700 border-slate-200';
  };

  if (loading) {
    return <div className="flex items-center justify-center h-64"><div className="text-slate-600">Loading...</div></div>;
  }

  if (!request) {
    return (
      <div className="text-center py-12">
        <p className="text-slate-600 mb-4">Personnel request not found</p>
        <button onClick={onBack} className="inline-flex items-center gap-2 px-6 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800">
          <ArrowLeft size={20} />
          Back to List
        </button>
      </div>
    );
  }

  const canSubmit = request.status === 'DRAFT' && request.requested_by_id === profile?.id;
  const canReview = request.status === 'HR_REVIEW' && (profile?.role === 'ADMIN' || profile?.role === 'SYSTEM_ADMIN');
  const canApprove = request.status === 'PENDING_APPROVAL' && (profile?.role === 'APPROVER' || profile?.role === 'ADMIN' || profile?.role === 'SYSTEM_ADMIN');
  const canMarkRecruiting = request.status === 'APPROVED' && (profile?.role === 'ADMIN' || profile?.role === 'SYSTEM_ADMIN');
  const canMarkFilled = request.status === 'RECRUITING' && (profile?.role === 'ADMIN' || profile?.role === 'SYSTEM_ADMIN');

  return (
    <div>
      <button onClick={onBack} className="inline-flex items-center gap-2 text-slate-600 hover:text-slate-900 mb-6">
        <ArrowLeft size={20} />
        Back to List
      </button>

      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        <div className="bg-slate-50 px-6 py-4 border-b border-slate-200">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-3">
              <div className="w-12 h-12 bg-slate-900 rounded-lg flex items-center justify-center">
                <Users size={24} className="text-white" />
              </div>
              <div>
                <h2 className="text-2xl font-bold text-slate-900">{request.request_number}</h2>
                <p className="text-slate-600 mt-1">{request.position_title}</p>
              </div>
            </div>
            <span className={`px-4 py-2 rounded-lg text-sm font-medium border ${getStatusColor(request.status)}`}>
              {request.status.replace('_', ' ')}
            </span>
          </div>
        </div>

        <div className="p-6 space-y-8">
          {/* Position Details */}
          <div>
            <h3 className="font-semibold text-slate-900 mb-4">Position Details</h3>
            <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
              <div>
                <p className="text-sm text-slate-500 mb-1">Employment Type</p>
                <p className="text-slate-900">{request.employment_type}</p>
              </div>
              <div>
                <p className="text-sm text-slate-500 mb-1">Positions</p>
                <p className="text-slate-900">{request.number_of_positions}</p>
              </div>
              <div>
                <p className="text-sm text-slate-500 mb-1">Salary Range</p>
                <p className="text-slate-900">{request.salary_range || 'N/A'}</p>
              </div>
              <div>
                <p className="text-sm text-slate-500 mb-1">Urgency</p>
                <p className="text-slate-900">{request.urgency}</p>
              </div>
            </div>
          </div>

          {/* Job Requirements */}
          <div>
            <h3 className="font-semibold text-slate-900 mb-4">Job Requirements</h3>
            <div className="space-y-4">
              <div>
                <p className="text-sm text-slate-500 mb-1">Educational Requirement</p>
                <p className="text-slate-900 whitespace-pre-wrap">{request.educational_requirement}</p>
              </div>
              <div>
                <p className="text-sm text-slate-500 mb-1">Experience Required</p>
                <p className="text-slate-900 whitespace-pre-wrap">{request.experience_required}</p>
              </div>
              <div>
                <p className="text-sm text-slate-500 mb-1">Required Skills</p>
                <ul className="list-disc list-inside text-slate-900">
                  {request.skills_required.map((skill, i) => <li key={i}>{skill}</li>)}
                </ul>
              </div>
            </div>
          </div>

          {/* Job Description */}
          <div>
            <h3 className="font-semibold text-slate-900 mb-4">Job Description</h3>
            <div className="space-y-4">
              <div>
                <p className="text-sm text-slate-500 mb-1">Job Purpose</p>
                <p className="text-slate-900 whitespace-pre-wrap">{request.job_purpose}</p>
              </div>
              <div>
                <p className="text-sm text-slate-500 mb-1">Key Responsibilities</p>
                <ul className="list-disc list-inside text-slate-900">
                  {request.key_responsibilities.map((resp, i) => <li key={i}>{resp}</li>)}
                </ul>
              </div>
              {request.reporting_to && (
                <div>
                  <p className="text-sm text-slate-500 mb-1">Reporting To</p>
                  <p className="text-slate-900">{request.reporting_to}</p>
                </div>
              )}
            </div>
          </div>

          {/* Justification */}
          <div>
            <h3 className="font-semibold text-slate-900 mb-4">Justification</h3>
            <p className="text-slate-900 whitespace-pre-wrap">{request.reason_for_request}</p>
          </div>

          {/* Budget */}
          {(request.budget_approved || request.annual_cost) && (
            <div>
              <h3 className="font-semibold text-slate-900 mb-4">Budget Information</h3>
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <p className="text-sm text-slate-500 mb-1">Budget Status</p>
                  <p className="text-slate-900">{request.budget_approved ? 'Approved' : 'Not Approved'}</p>
                </div>
                {request.annual_cost && (
                  <div>
                    <p className="text-sm text-slate-500 mb-1">Annual Cost</p>
                    <p className="text-slate-900">₱{request.annual_cost.toLocaleString()}</p>
                  </div>
                )}
              </div>
            </div>
          )}

          {/* Actions */}
          {canSubmit && (
            <div className="pt-6 border-t border-slate-200">
              <button onClick={handleSubmit} disabled={actionLoading} className="w-full px-6 py-3 bg-slate-900 text-white rounded-lg hover:bg-slate-800">
                {actionLoading ? 'Submitting...' : 'Submit for HR Review'}
              </button>
            </div>
          )}

          {canReview && (
            <div className="pt-6 border-t border-slate-200">
              <button onClick={handleReview} disabled={actionLoading} className="w-full px-6 py-3 bg-purple-600 text-white rounded-lg hover:bg-purple-700">
                {actionLoading ? 'Processing...' : 'Move to Pending Approval'}
              </button>
            </div>
          )}

          {canApprove && !showRejectDialog && (
            <div className="pt-6 border-t border-slate-200 flex gap-4">
              <button onClick={() => setShowRejectDialog(true)} disabled={actionLoading} className="flex-1 inline-flex items-center justify-center gap-2 px-6 py-3 bg-red-600 text-white rounded-lg hover:bg-red-700">
                <X size={20} />
                Reject
              </button>
              <button onClick={handleApprove} disabled={actionLoading} className="flex-1 inline-flex items-center justify-center gap-2 px-6 py-3 bg-green-600 text-white rounded-lg hover:bg-green-700">
                <Check size={20} />
                Approve
              </button>
            </div>
          )}

          {showRejectDialog && (
            <div className="pt-6 border-t border-slate-200">
              <h4 className="font-semibold text-slate-900 mb-3">Reject Personnel Request</h4>
              <textarea value={rejectReason} onChange={(e) => setRejectReason(e.target.value)} placeholder="Reason for rejection..." rows={4} className="w-full px-4 py-2.5 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 resize-none mb-4" />
              <div className="flex gap-4">
                <button onClick={() => { setShowRejectDialog(false); setRejectReason(''); }} className="px-6 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50">
                  Cancel
                </button>
                <button onClick={handleReject} disabled={actionLoading || !rejectReason.trim()} className="flex-1 px-6 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 disabled:opacity-50">
                  {actionLoading ? 'Rejecting...' : 'Confirm Rejection'}
                </button>
              </div>
            </div>
          )}

          {canMarkRecruiting && (
            <div className="pt-6 border-t border-slate-200">
              <button onClick={handleMarkAsRecruiting} disabled={actionLoading} className="w-full px-6 py-3 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700">
                {actionLoading ? 'Updating...' : 'Start Recruiting'}
              </button>
            </div>
          )}

          {canMarkFilled && (
            <div className="pt-6 border-t border-slate-200">
              <button onClick={handleMarkAsFilled} disabled={actionLoading} className="w-full px-6 py-3 bg-emerald-600 text-white rounded-lg hover:bg-emerald-700">
                {actionLoading ? 'Updating...' : 'Mark as Filled'}
              </button>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
