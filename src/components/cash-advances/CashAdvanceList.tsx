import { useState, useEffect } from 'react';
import { Plus, DollarSign, User, Calendar } from 'lucide-react';
import { CashAdvanceAgreement } from '../../types';
import * as cashAdvanceService from '../../services/cashAdvanceService';

type StatusFilter = 'ALL' | 'DRAFT' | 'SUBMITTED' | 'APPROVED' | 'DISBURSED' | 'REPAYING' | 'COMPLETED' | 'REJECTED' | 'CANCELLED';

interface CashAdvanceListProps {
  onCreateNew: () => void;
  onViewDetails: (id: string) => void;
}

export default function CashAdvanceList({ onCreateNew, onViewDetails }: CashAdvanceListProps) {
  const [agreements, setAgreements] = useState<CashAdvanceAgreement[]>([]);
  const [loading, setLoading] = useState(true);
  const [statusFilter, setStatusFilter] = useState<StatusFilter>('ALL');

  useEffect(() => {
    loadAgreements();
  }, []);

  const loadAgreements = async () => {
    try {
      setLoading(true);
      const data = await cashAdvanceService.getAll();
      setAgreements(data);
    } catch (error) {
      console.error('Error loading cash advance agreements:', error);
    } finally {
      setLoading(false);
    }
  };

  const filteredAgreements = statusFilter === 'ALL' 
    ? agreements 
    : agreements.filter(a => a.status === statusFilter);

  const stats = {
    pending: agreements.filter(a => a.status === 'SUBMITTED').length,
    approved: agreements.filter(a => a.status === 'APPROVED').length,
    active: agreements.filter(a => a.status === 'DISBURSED' || a.status === 'REPAYING').length,
    completed: agreements.filter(a => a.status === 'COMPLETED').length,
    total: agreements.length,
  };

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

  const calculateProgress = (agreement: CashAdvanceAgreement) => {
    if (agreement.cash_advance_amount === 0) return 0;
    return Math.round(((agreement.amount_repaid || 0) / agreement.cash_advance_amount) * 100);
  };

  if (loading) {
    return <div className="flex items-center justify-center h-64">Loading...</div>;
  }

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">Cash Advances</h1>
          <p className="text-slate-600 mt-1">Manage employee cash advance agreements</p>
        </div>
        <button
          onClick={onCreateNew}
          className="flex items-center gap-2 px-4 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
        >
          <Plus className="w-5 h-5" />
          New Cash Advance
        </button>
      </div>

      {/* Statistics */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
        <div className="bg-blue-50 border border-blue-200 rounded-lg p-4">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-blue-600 font-medium">Pending Approval</p>
              <p className="text-2xl font-bold text-blue-900 mt-1">{stats.pending}</p>
            </div>
            <DollarSign className="w-8 h-8 text-blue-400" />
          </div>
        </div>
        <div className="bg-green-50 border border-green-200 rounded-lg p-4">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-green-600 font-medium">Approved</p>
              <p className="text-2xl font-bold text-green-900 mt-1">{stats.approved}</p>
            </div>
            <DollarSign className="w-8 h-8 text-green-400" />
          </div>
        </div>
        <div className="bg-purple-50 border border-purple-200 rounded-lg p-4">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-purple-600 font-medium">Active</p>
              <p className="text-2xl font-bold text-purple-900 mt-1">{stats.active}</p>
            </div>
            <DollarSign className="w-8 h-8 text-purple-400" />
          </div>
        </div>
        <div className="bg-emerald-50 border border-emerald-200 rounded-lg p-4">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-emerald-600 font-medium">Completed</p>
              <p className="text-2xl font-bold text-emerald-900 mt-1">{stats.completed}</p>
            </div>
            <DollarSign className="w-8 h-8 text-emerald-400" />
          </div>
        </div>
        <div className="bg-slate-50 border border-slate-200 rounded-lg p-4">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-slate-600 font-medium">Total</p>
              <p className="text-2xl font-bold text-slate-900 mt-1">{stats.total}</p>
            </div>
            <DollarSign className="w-8 h-8 text-slate-400" />
          </div>
        </div>
      </div>

      {/* Status Filter */}
      <div className="flex flex-wrap gap-2">
        {(['ALL', 'DRAFT', 'SUBMITTED', 'APPROVED', 'DISBURSED', 'REPAYING', 'COMPLETED', 'REJECTED', 'CANCELLED'] as StatusFilter[]).map(status => (
          <button
            key={status}
            onClick={() => setStatusFilter(status)}
            className={`px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
              statusFilter === status
                ? 'bg-slate-900 text-white'
                : 'bg-white border border-slate-300 text-slate-700 hover:bg-slate-50'
            }`}
          >
            {status.replace('_', ' ')}
          </button>
        ))}
      </div>

      {/* Agreements List */}
      {filteredAgreements.length === 0 ? (
        <div className="text-center py-12 bg-white rounded-lg border border-slate-200">
          <DollarSign className="w-16 h-16 text-slate-400 mx-auto mb-4" />
          <h3 className="text-lg font-medium text-slate-900 mb-2">No cash advances found</h3>
          <p className="text-slate-600 mb-6">
            {statusFilter === 'ALL' 
              ? "Get started by creating your first cash advance agreement"
              : `No agreements with status: ${statusFilter.replace('_', ' ')}`
            }
          </p>
          {statusFilter === 'ALL' && (
            <button
              onClick={onCreateNew}
              className="inline-flex items-center gap-2 px-4 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
            >
              <Plus className="w-5 h-5" />
              New Cash Advance
            </button>
          )}
        </div>
      ) : (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
          {filteredAgreements.map(agreement => (
            <div
              key={agreement.id}
              onClick={() => onViewDetails(agreement.id)}
              className="bg-white rounded-lg border border-slate-200 p-6 hover:border-slate-300 hover:shadow-md transition-all cursor-pointer"
            >
              <div className="flex items-start justify-between mb-4">
                <div className="flex items-start gap-3">
                  <div className="w-10 h-10 rounded-full bg-slate-100 flex items-center justify-center flex-shrink-0">
                    <User className="w-5 h-5 text-slate-600" />
                  </div>
                  <div>
                    <h3 className="font-semibold text-slate-900">{agreement.employee_name}</h3>
                    <p className="text-sm text-slate-600">{agreement.agreement_number}</p>
                  </div>
                </div>
                <span className={`px-3 py-1 rounded-full text-xs font-medium border ${getStatusColor(agreement.status)}`}>
                  {agreement.status.replace('_', ' ')}
                </span>
              </div>

              <div className="space-y-3">
                <div className="flex justify-between items-center">
                  <span className="text-sm text-slate-600">Cash Advance</span>
                  <span className="font-semibold text-slate-900">₱{agreement.cash_advance_amount.toLocaleString()}</span>
                </div>
                <div className="flex justify-between items-center">
                  <span className="text-sm text-slate-600">Repayment Amount</span>
                  <span className="font-semibold text-slate-900">₱{agreement.repayment_amount.toLocaleString()}</span>
                </div>

                {/* Repayment Progress */}
                {(agreement.status === 'DISBURSED' || agreement.status === 'REPAYING' || agreement.status === 'COMPLETED') && (
                  <div>
                    <div className="flex justify-between items-center mb-2">
                      <span className="text-sm text-slate-600">Repayment Progress</span>
                      <span className="text-sm font-medium text-slate-900">{calculateProgress(agreement)}%</span>
                    </div>
                    <div className="w-full bg-slate-200 rounded-full h-2">
                      <div
                        className="bg-emerald-600 h-2 rounded-full transition-all"
                        style={{ width: `${calculateProgress(agreement)}%` }}
                      />
                    </div>
                    <div className="flex justify-between items-center mt-2">
                      <span className="text-xs text-slate-600">Repaid: ₱{(agreement.amount_repaid || 0).toLocaleString()}</span>
                      <span className="text-xs text-slate-600">Balance: ₱{(agreement.remaining_balance || 0).toLocaleString()}</span>
                    </div>
                  </div>
                )}

                {agreement.signed_date && (
                  <div className="flex items-center gap-2 text-sm text-slate-600 pt-2 border-t border-slate-100">
                    <Calendar className="w-4 h-4" />
                    <span>Signed: {new Date(agreement.signed_date).toLocaleDateString()}</span>
                  </div>
                )}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
