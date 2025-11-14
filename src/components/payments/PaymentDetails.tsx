import { useEffect, useState } from 'react';
import { ArrowLeft, CheckCircle, XCircle, Send, FileText } from 'lucide-react';
import { RequisitionForPayment, ApprovalRecord } from '../../types';
import {
  getRequisitionForPayment,
  submitRequisitionForPayment,
  approvePaymentRequest,
  rejectPaymentRequest,
  createCheckVoucher,
  issueCheck,
} from '../../services/paymentService';
import { getApprovalHistory } from '../../services/requisitionService';
import { getBankAccounts, BankAccount } from '../../services/bankAccountService';
import { useAuth } from '../../contexts/AuthContext';

interface PaymentDetailsProps {
  paymentId: string;
  onBack: () => void;
}

export default function PaymentDetails({ paymentId, onBack }: PaymentDetailsProps) {
  const { profile } = useAuth();
  const [payment, setPayment] = useState<RequisitionForPayment | null>(null);
  const [approvalHistory, setApprovalHistory] = useState<ApprovalRecord[]>([]);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(false);
  const [comments, setComments] = useState('');
  const [bankAccounts, setBankAccounts] = useState<BankAccount[]>([]);
  const [selectedBankId, setSelectedBankId] = useState('');

  useEffect(() => {
    loadPayment();
    loadApprovalHistory();
    loadBankAccounts();
  }, [paymentId]);

  const loadPayment = async () => {
    try {
      const data = await getRequisitionForPayment(paymentId);
      setPayment(data);
    } catch (error) {
      console.error('Error loading payment:', error);
    } finally {
      setLoading(false);
    }
  };

  const loadApprovalHistory = async () => {
    try {
      const history = await getApprovalHistory('REQUISITION_FOR_PAYMENT', paymentId);
      setApprovalHistory(history);
    } catch (error) {
      console.error('Error loading approval history:', error);
    }
  };

  const loadBankAccounts = async () => {
    try {
      const data = await getBankAccounts();
      setBankAccounts(data);
    } catch (error) {
      console.error('Error loading bank accounts:', error);
    }
  };

  const handleSubmit = async () => {
    setActionLoading(true);
    try {
      await submitRequisitionForPayment(paymentId);
      loadPayment();
      loadApprovalHistory();
    } catch (error: any) {
      alert(error.message || 'Failed to submit payment request');
    } finally {
      setActionLoading(false);
    }
  };

  const handleApprove = async () => {
    setActionLoading(true);
    try {
      await approvePaymentRequest(paymentId, comments);
      loadPayment();
      loadApprovalHistory();
      setComments('');
    } catch (error: any) {
      alert(error.message || 'Failed to approve payment request');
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
      await rejectPaymentRequest(paymentId, comments);
      loadPayment();
      loadApprovalHistory();
      setComments('');
    } catch (error: any) {
      alert(error.message || 'Failed to reject payment request');
    } finally {
      setActionLoading(false);
    }
  };

  const handleGenerateCV = async () => {
    setActionLoading(true);
    try {
      await createCheckVoucher(paymentId);
      loadPayment();
      alert('Check voucher generated successfully');
    } catch (error: any) {
      alert(error.message || 'Failed to generate check voucher');
    } finally {
      setActionLoading(false);
    }
  };

  const handleIssueCheck = async () => {
    if (!selectedBankId) {
      alert('Please select a bank account');
      return;
    }
    setActionLoading(true);
    try {
      const cvId = payment?.check_voucher?.id;
      if (!cvId) {
        alert('No check voucher found');
        return;
      }
      await issueCheck(cvId, selectedBankId);
      loadPayment();
      alert('Check issued successfully');
    } catch (error: any) {
      alert(error.message || 'Failed to issue check');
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
      CV_GENERATED: 'bg-purple-100 text-purple-700',
      CHECK_ISSUED: 'bg-indigo-100 text-indigo-700',
      DISBURSED: 'bg-emerald-100 text-emerald-700',
      CANCELLED: 'bg-gray-100 text-gray-700',
    };
    return colors[status] || 'bg-slate-100 text-slate-700';
  };

  const canApprove =
    payment &&
    (payment.status === 'SUBMITTED' || payment.status === 'PENDING_APPROVAL') &&
    profile?.role &&
    ['APPROVER', 'ACCOUNTING_HEAD', 'ADMIN'].includes(profile.role);

  const canSubmit =
    payment && payment.status === 'DRAFT' && payment.requester_id === profile?.id;

  const canGenerateCV =
    payment &&
    payment.status === 'APPROVED' &&
    profile?.role &&
    ['FINANCE_STAFF', 'ACCOUNTING_HEAD', 'ADMIN'].includes(profile.role);

  if (loading) {
    return <div className="text-center py-12">Loading payment details...</div>;
  }

  if (!payment) {
    return <div className="text-center py-12">Payment request not found</div>;
  }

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
            <h2 className="text-2xl font-bold text-slate-900 mb-2">{payment.rfp_number}</h2>
            <p className="text-slate-600">
              Requested by {payment.requester?.first_name} {payment.requester?.last_name} on{' '}
              {new Date(payment.request_date).toLocaleDateString()}
            </p>
          </div>
          <span
            className={`px-4 py-2 rounded-full text-sm font-medium ${getStatusColor(
              payment.status
            )}`}
          >
            {payment.status.replace('_', ' ')}
          </span>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mb-6">
          <div>
            <p className="text-sm text-slate-600 mb-1">Department</p>
            <p className="font-medium text-slate-900">
              {payment.department?.department_name || 'N/A'}
            </p>
          </div>
          <div>
            <p className="text-sm text-slate-600 mb-1">Category</p>
            <p className="font-medium text-slate-900">
              {payment.category.replace('_', ' ')}
            </p>
          </div>
          <div>
            <p className="text-sm text-slate-600 mb-1">Payee Name</p>
            <p className="font-medium text-slate-900">{payment.payee_name}</p>
          </div>
          <div>
            <p className="text-sm text-slate-600 mb-1">Amount</p>
            <p className="text-2xl font-bold text-slate-900">${payment.amount.toFixed(2)}</p>
          </div>
        </div>

        {payment.payee_details && (
          <div className="mb-6">
            <p className="text-sm text-slate-600 mb-1">Payee Details</p>
            <p className="text-slate-900">{payment.payee_details}</p>
          </div>
        )}

        <div className="mb-6">
          <p className="text-sm text-slate-600 mb-1">Purpose</p>
          <p className="text-slate-900">{payment.purpose}</p>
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

        {canGenerateCV && (
          <div className="border-t border-slate-200 pt-6">
            <button
              onClick={handleGenerateCV}
              disabled={actionLoading}
              className="inline-flex items-center gap-2 px-6 py-3 bg-purple-600 text-white rounded-lg hover:bg-purple-700 transition-colors disabled:opacity-50"
            >
              <FileText size={20} />
              Generate Check Voucher
            </button>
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
