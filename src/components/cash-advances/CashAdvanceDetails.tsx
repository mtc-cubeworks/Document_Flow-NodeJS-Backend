import { useState, useEffect } from 'react';
import { ArrowLeft, Calendar, User, DollarSign, CreditCard } from 'lucide-react';
import { CashAdvanceAgreement } from '../../types';
import * as cashAdvanceService from '../../services/cashAdvanceService';
import { useAuth } from '../../contexts/AuthContext';

interface CashAdvanceDetailsProps {
  agreementId: string;
  onBack: () => void;
}

export default function CashAdvanceDetails({ agreementId, onBack }: CashAdvanceDetailsProps) {
  const { profile } = useAuth();
  const [agreement, setAgreement] = useState<CashAdvanceAgreement | null>(null);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(false);
  const [showRejectDialog, setShowRejectDialog] = useState(false);
  const [showDisburseDialog, setShowDisburseDialog] = useState(false);
  const [showRepaymentDialog, setShowRepaymentDialog] = useState(false);
  const [rejectionReason, setRejectionReason] = useState('');
  const [repaymentAmount, setRepaymentAmount] = useState('');
  const [disburseData, setDisburseData] = useState({
    disbursement_date: new Date().toISOString().split('T')[0],
    disbursement_method: '',
    disbursement_reference: '',
  });

  useEffect(() => {
    loadAgreement();
  }, [agreementId]);

  const loadAgreement = async () => {
    try {
      setLoading(true);
      const data = await cashAdvanceService.getById(agreementId);
      setAgreement(data);
    } catch (error) {
      console.error('Error loading cash advance:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async () => {
    if (!window.confirm('Submit this cash advance for approval?')) return;
    
    try {
      setActionLoading(true);
      await cashAdvanceService.submit(agreementId);
      await loadAgreement();
    } catch (error) {
      console.error('Error submitting agreement:', error);
      alert('Failed to submit agreement');
    } finally {
      setActionLoading(false);
    }
  };

  const handleApprove = async () => {
    if (!window.confirm('Approve this cash advance agreement?')) return;
    
    try {
      setActionLoading(true);
      await cashAdvanceService.approve(agreementId);
      await loadAgreement();
    } catch (error) {
      console.error('Error approving agreement:', error);
      alert('Failed to approve agreement');
    } finally {
      setActionLoading(false);
    }
  };

  const handleReject = async () => {
    if (!rejectionReason.trim()) {
      alert('Please provide a reason for rejection');
      return;
    }
    
    try {
      setActionLoading(true);
      await cashAdvanceService.reject(agreementId, rejectionReason);
      setShowRejectDialog(false);
      await loadAgreement();
    } catch (error) {
      console.error('Error rejecting agreement:', error);
      alert('Failed to reject agreement');
    } finally {
      setActionLoading(false);
    }
  };

  const handleDisburse = async () => {
    if (!disburseData.disbursement_method.trim()) {
      alert('Please provide disbursement method');
      return;
    }
    
    try {
      setActionLoading(true);
      await cashAdvanceService.disburse(agreementId, {
        disbursement_date: new Date(disburseData.disbursement_date).toISOString(),
        disbursement_method: disburseData.disbursement_method,
        disbursement_reference: disburseData.disbursement_reference || undefined,
      });
      setShowDisburseDialog(false);
      await loadAgreement();
    } catch (error) {
      console.error('Error disbursing funds:', error);
      alert('Failed to disburse funds');
    } finally {
      setActionLoading(false);
    }
  };

  const handleUpdateRepayment = async () => {
    const amount = parseFloat(repaymentAmount);
    if (!amount || amount <= 0) {
      alert('Please provide a valid repayment amount');
      return;
    }
    
    try {
      setActionLoading(true);
      await cashAdvanceService.updateRepayment(agreementId, { amount_repaid: amount });
      setShowRepaymentDialog(false);
      setRepaymentAmount('');
      await loadAgreement();
    } catch (error) {
      console.error('Error updating repayment:', error);
      alert('Failed to update repayment');
    } finally {
      setActionLoading(false);
    }
  };

  const canSubmit = agreement?.status === 'DRAFT';
  const canApprove = agreement?.status === 'SUBMITTED' && (profile?.role === 'APPROVER' || profile?.role === 'ADMIN' || profile?.role === 'SYSTEM_ADMIN');
  const canDisburse = agreement?.status === 'APPROVED' && (profile?.role === 'ADMIN' || profile?.role === 'SYSTEM_ADMIN');
  const canUpdateRepayment = (agreement?.status === 'DISBURSED' || agreement?.status === 'REPAYING') && (profile?.role === 'ADMIN' || profile?.role === 'SYSTEM_ADMIN');

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      DRAFT: 'bg-slate-50 text-slate-700 border-slate-200',
      SUBMITTED: 'bg-blue-50 text-blue-700 border-blue-200',
      APPROVED: 'bg-green-50 text-green-700 border-green-200',
      REJECTED: 'bg-red-50 text-red-700 border-red-200',
      DISBURSED: 'bg-purple-50 text-purple-700 border-purple-200',
      REPAYING: 'bg-amber-50 text-amber-700 border-amber-200',
      COMPLETED: 'bg-emerald-50 text-emerald-700 border-emerald-200',
      CANCELLED: 'bg-gray-50 text-gray-700 border-gray-200',
    };
    return colors[status] || 'bg-gray-50 text-gray-700 border-gray-200';
  };

  const calculateProgress = () => {
    if (!agreement || agreement.cash_advance_amount === 0) return 0;
    return Math.round(((agreement.amount_repaid || 0) / agreement.cash_advance_amount) * 100);
  };

  if (loading) {
    return <div className="flex items-center justify-center h-64">Loading...</div>;
  }

  if (!agreement) {
    return <div className="text-center py-12">Cash advance agreement not found</div>;
  }

  return (
    <div className="max-w-4xl mx-auto">
      <div className="mb-6">
        <button
          onClick={onBack}
          className="flex items-center gap-2 text-slate-600 hover:text-slate-900 mb-4"
        >
          <ArrowLeft className="w-4 h-4" />
          Back to Cash Advances
        </button>
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-2xl font-bold text-slate-900">{agreement.agreement_number}</h1>
            <p className="text-slate-600 mt-1">Cash Advance Agreement Details</p>
          </div>
          <span className={`px-4 py-2 rounded-full text-sm font-medium border ${getStatusColor(agreement.status)}`}>
            {agreement.status.replace('_', ' ')}
          </span>
        </div>
      </div>

      <div className="space-y-6">
        {/* Employee Information */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4 flex items-center gap-2">
            <User className="w-5 h-5" />
            Employee Information
          </h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <p className="text-sm text-slate-500">Employee Name</p>
              <p className="font-medium text-slate-900">{agreement.employee_name}</p>
            </div>
            {agreement.employee && (
              <div>
                <p className="text-sm text-slate-500">Email</p>
                <p className="font-medium text-slate-900">{agreement.employee.email}</p>
              </div>
            )}
          </div>
        </div>

        {/* Agreement Details */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4 flex items-center gap-2">
            <DollarSign className="w-5 h-5" />
            Agreement Details
          </h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <p className="text-sm text-slate-500">Cash Advance Amount</p>
              <p className="font-medium text-slate-900 text-xl">₱{agreement.cash_advance_amount.toLocaleString()}</p>
            </div>
            <div>
              <p className="text-sm text-slate-500">Repayment Amount</p>
              <p className="font-medium text-slate-900 text-xl">₱{agreement.repayment_amount.toLocaleString()}</p>
            </div>
            {agreement.repayment_terms && (
              <div className="md:col-span-2">
                <p className="text-sm text-slate-500">Repayment Terms</p>
                <p className="font-medium text-slate-900">{agreement.repayment_terms}</p>
              </div>
            )}
            <div>
              <p className="text-sm text-slate-500">Signed Date</p>
              <p className="font-medium text-slate-900 flex items-center gap-2">
                <Calendar className="w-4 h-4 text-slate-400" />
                {new Date(agreement.signed_date).toLocaleDateString()}
              </p>
            </div>
          </div>
        </div>

        {/* Repayment Tracking */}
        {(agreement.status === 'DISBURSED' || agreement.status === 'REPAYING' || agreement.status === 'COMPLETED') && (
          <div className="bg-emerald-50 rounded-lg border border-emerald-200 p-6">
            <h2 className="text-lg font-semibold text-emerald-900 mb-4">Repayment Tracking</h2>
            <div className="space-y-4">
              <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div>
                  <p className="text-sm text-emerald-600">Amount Repaid</p>
                  <p className="font-medium text-emerald-900 text-xl">₱{(agreement.amount_repaid || 0).toLocaleString()}</p>
                </div>
                <div>
                  <p className="text-sm text-emerald-600">Remaining Balance</p>
                  <p className="font-medium text-emerald-900 text-xl">₱{(agreement.remaining_balance || 0).toLocaleString()}</p>
                </div>
                <div>
                  <p className="text-sm text-emerald-600">Progress</p>
                  <p className="font-medium text-emerald-900 text-xl">{calculateProgress()}%</p>
                </div>
              </div>
              <div>
                <div className="w-full bg-emerald-200 rounded-full h-3">
                  <div
                    className="bg-emerald-600 h-3 rounded-full transition-all"
                    style={{ width: `${calculateProgress()}%` }}
                  />
                </div>
              </div>
            </div>
          </div>
        )}

        {/* Disbursement Information */}
        {agreement.disbursement_date && (
          <div className="bg-purple-50 rounded-lg border border-purple-200 p-6">
            <h2 className="text-lg font-semibold text-purple-900 mb-4 flex items-center gap-2">
              <CreditCard className="w-5 h-5" />
              Disbursement Information
            </h2>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <p className="text-sm text-purple-600">Disbursement Date</p>
                <p className="font-medium text-purple-900">
                  {new Date(agreement.disbursement_date).toLocaleDateString()}
                </p>
              </div>
              {agreement.disbursement_method && (
                <div>
                  <p className="text-sm text-purple-600">Method</p>
                  <p className="font-medium text-purple-900">{agreement.disbursement_method}</p>
                </div>
              )}
              {agreement.disbursement_reference && (
                <div>
                  <p className="text-sm text-purple-600">Reference</p>
                  <p className="font-medium text-purple-900">{agreement.disbursement_reference}</p>
                </div>
              )}
            </div>
          </div>
        )}

        {/* Purpose */}
        {agreement.purpose && (
          <div className="bg-white rounded-lg border border-slate-200 p-6">
            <h2 className="text-lg font-semibold text-slate-900 mb-4">Purpose</h2>
            <p className="text-slate-700 whitespace-pre-wrap">{agreement.purpose}</p>
          </div>
        )}

        {/* Rejection Reason */}
        {agreement.rejection_reason && (
          <div className="bg-red-50 rounded-lg border border-red-200 p-6">
            <h2 className="text-lg font-semibold text-red-900 mb-2">Rejection Reason</h2>
            <p className="text-red-700">{agreement.rejection_reason}</p>
          </div>
        )}

        {/* Notes */}
        {agreement.notes && (
          <div className="bg-white rounded-lg border border-slate-200 p-6">
            <h2 className="text-lg font-semibold text-slate-900 mb-4">Additional Notes</h2>
            <p className="text-slate-700 whitespace-pre-wrap">{agreement.notes}</p>
          </div>
        )}

        {/* Actions */}
        <div className="flex gap-3 justify-end flex-wrap">
          {canSubmit && (
            <button
              onClick={handleSubmit}
              disabled={actionLoading}
              className="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors disabled:opacity-50"
            >
              Submit for Approval
            </button>
          )}
          {canApprove && (
            <>
              <button
                onClick={() => setShowRejectDialog(true)}
                disabled={actionLoading}
                className="px-6 py-2 border border-red-300 text-red-700 rounded-lg hover:bg-red-50 transition-colors disabled:opacity-50"
              >
                Reject
              </button>
              <button
                onClick={handleApprove}
                disabled={actionLoading}
                className="px-6 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors disabled:opacity-50"
              >
                Approve
              </button>
            </>
          )}
          {canDisburse && (
            <button
              onClick={() => setShowDisburseDialog(true)}
              disabled={actionLoading}
              className="px-6 py-2 bg-purple-600 text-white rounded-lg hover:bg-purple-700 transition-colors disabled:opacity-50"
            >
              Disburse Funds
            </button>
          )}
          {canUpdateRepayment && (
            <button
              onClick={() => setShowRepaymentDialog(true)}
              disabled={actionLoading}
              className="px-6 py-2 bg-amber-600 text-white rounded-lg hover:bg-amber-700 transition-colors disabled:opacity-50"
            >
              Record Repayment
            </button>
          )}
        </div>
      </div>

      {/* Reject Dialog */}
      {showRejectDialog && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 z-50">
          <div className="bg-white rounded-lg max-w-md w-full p-6">
            <h3 className="text-lg font-semibold text-slate-900 mb-4">Reject Cash Advance</h3>
            <textarea
              value={rejectionReason}
              onChange={e => setRejectionReason(e.target.value)}
              placeholder="Provide a reason for rejection..."
              rows={4}
              className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent mb-4"
            />
            <div className="flex gap-3 justify-end">
              <button
                onClick={() => setShowRejectDialog(false)}
                className="px-4 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50"
              >
                Cancel
              </button>
              <button
                onClick={handleReject}
                disabled={actionLoading}
                className="px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 disabled:opacity-50"
              >
                Confirm Rejection
              </button>
            </div>
          </div>
        </div>
      )}

      {/* Disburse Dialog */}
      {showDisburseDialog && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 z-50">
          <div className="bg-white rounded-lg max-w-md w-full p-6">
            <h3 className="text-lg font-semibold text-slate-900 mb-4">Disburse Funds</h3>
            <div className="space-y-4">
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Disbursement Date</label>
                <input
                  type="date"
                  value={disburseData.disbursement_date}
                  onChange={e => setDisburseData({ ...disburseData, disbursement_date: e.target.value })}
                  className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Disbursement Method <span className="text-red-500">*</span>
                </label>
                <input
                  type="text"
                  value={disburseData.disbursement_method}
                  onChange={e => setDisburseData({ ...disburseData, disbursement_method: e.target.value })}
                  placeholder="e.g., Bank Transfer, Cash, Check"
                  className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Reference Number</label>
                <input
                  type="text"
                  value={disburseData.disbursement_reference}
                  onChange={e => setDisburseData({ ...disburseData, disbursement_reference: e.target.value })}
                  placeholder="e.g., Transaction ID, Check Number"
                  className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
            </div>
            <div className="flex gap-3 justify-end mt-6">
              <button
                onClick={() => setShowDisburseDialog(false)}
                className="px-4 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50"
              >
                Cancel
              </button>
              <button
                onClick={handleDisburse}
                disabled={actionLoading}
                className="px-4 py-2 bg-purple-600 text-white rounded-lg hover:bg-purple-700 disabled:opacity-50"
              >
                Confirm Disbursement
              </button>
            </div>
          </div>
        </div>
      )}

      {/* Repayment Dialog */}
      {showRepaymentDialog && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 z-50">
          <div className="bg-white rounded-lg max-w-md w-full p-6">
            <h3 className="text-lg font-semibold text-slate-900 mb-4">Record Repayment</h3>
            <div className="bg-slate-50 rounded-lg p-4 mb-4">
              <p className="text-sm text-slate-600">Remaining Balance</p>
              <p className="text-2xl font-bold text-slate-900">₱{(agreement.remaining_balance || 0).toLocaleString()}</p>
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Repayment Amount <span className="text-red-500">*</span>
              </label>
              <input
                type="number"
                step="0.01"
                min="0.01"
                max={agreement.remaining_balance || 0}
                value={repaymentAmount}
                onChange={e => setRepaymentAmount(e.target.value)}
                placeholder="0.00"
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              />
              <p className="text-xs text-slate-500 mt-1">
                Maximum: ₱{(agreement.remaining_balance || 0).toLocaleString()}
              </p>
            </div>
            <div className="flex gap-3 justify-end mt-6">
              <button
                onClick={() => {
                  setShowRepaymentDialog(false);
                  setRepaymentAmount('');
                }}
                className="px-4 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50"
              >
                Cancel
              </button>
              <button
                onClick={handleUpdateRepayment}
                disabled={actionLoading}
                className="px-4 py-2 bg-amber-600 text-white rounded-lg hover:bg-amber-700 disabled:opacity-50"
              >
                Confirm Repayment
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
