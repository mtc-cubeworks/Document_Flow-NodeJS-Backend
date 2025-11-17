import { useEffect, useState } from 'react';
import { Users, Plus, Briefcase } from 'lucide-react';
import { PersonnelRequest } from '../../types';
import { personnelRequestService } from '../../services/personnelRequestService';

interface PersonnelRequestListProps {
  onCreateNew: () => void;
  onViewDetails: (id: string) => void;
}

type StatusFilter = 'all' | 'DRAFT' | 'HR_REVIEW' | 'PENDING_APPROVAL' | 'APPROVED' | 'RECRUITING' | 'FILLED' | 'REJECTED';

export default function PersonnelRequestList({ onCreateNew, onViewDetails }: PersonnelRequestListProps) {
  const [requests, setRequests] = useState<PersonnelRequest[]>([]);
  const [loading, setLoading] = useState(true);
  const [statusFilter, setStatusFilter] = useState<StatusFilter>('all');

  useEffect(() => {
    loadRequests();
  }, []);

  const loadRequests = async () => {
    try {
      const data = await personnelRequestService.getAll();
      setRequests(data);
    } catch (error) {
      console.error('Error loading personnel requests:', error);
    } finally {
      setLoading(false);
    }
  };

  const filteredRequests = requests.filter((request) => {
    if (statusFilter === 'all') return true;
    return request.status === statusFilter;
  });

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      DRAFT: 'bg-slate-100 text-slate-700 border-slate-200',
      SUBMITTED: 'bg-blue-100 text-blue-700 border-blue-200',
      HR_REVIEW: 'bg-purple-100 text-purple-700 border-purple-200',
      PENDING_APPROVAL: 'bg-yellow-100 text-yellow-700 border-yellow-200',
      APPROVED: 'bg-green-100 text-green-700 border-green-200',
      REJECTED: 'bg-red-100 text-red-700 border-red-200',
      RECRUITING: 'bg-indigo-100 text-indigo-700 border-indigo-200',
      FILLED: 'bg-emerald-100 text-emerald-700 border-emerald-200',
      CANCELLED: 'bg-gray-100 text-gray-700 border-gray-200',
    };
    return colors[status] || 'bg-slate-100 text-slate-700 border-slate-200';
  };

  const getUrgencyColor = (urgency: string) => {
    const colors: Record<string, string> = {
      LOW: 'text-slate-600',
      MEDIUM: 'text-blue-600',
      HIGH: 'text-orange-600',
      IMMEDIATE: 'text-red-600 font-semibold',
    };
    return colors[urgency] || 'text-slate-600';
  };

  const stats = {
    draft: requests.filter((r) => r.status === 'DRAFT').length,
    hrReview: requests.filter((r) => r.status === 'HR_REVIEW').length,
    pendingApproval: requests.filter((r) => r.status === 'PENDING_APPROVAL').length,
    recruiting: requests.filter((r) => r.status === 'RECRUITING').length,
    filled: requests.filter((r) => r.status === 'FILLED').length,
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-slate-600">Loading personnel requests...</div>
      </div>
    );
  }

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h2 className="text-2xl font-bold text-slate-900">Personnel Requests</h2>
          <p className="text-slate-600 mt-1">Manage staffing and hiring requests</p>
        </div>
        <button
          onClick={onCreateNew}
          className="inline-flex items-center gap-2 px-6 py-3 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
        >
          <Plus size={20} />
          Create New Request
        </button>
      </div>

      {/* Status Filter Tabs */}
      <div className="flex gap-2 mb-6 overflow-x-auto pb-2">
        {[
          { value: 'all' as StatusFilter, label: 'All', count: requests.length },
          { value: 'DRAFT' as StatusFilter, label: 'Draft', count: stats.draft },
          { value: 'HR_REVIEW' as StatusFilter, label: 'HR Review', count: stats.hrReview },
          { value: 'PENDING_APPROVAL' as StatusFilter, label: 'Pending Approval', count: stats.pendingApproval },
          { value: 'APPROVED' as StatusFilter, label: 'Approved', count: requests.filter((r) => r.status === 'APPROVED').length },
          { value: 'RECRUITING' as StatusFilter, label: 'Recruiting', count: stats.recruiting },
          { value: 'FILLED' as StatusFilter, label: 'Filled', count: stats.filled },
          { value: 'REJECTED' as StatusFilter, label: 'Rejected', count: requests.filter((r) => r.status === 'REJECTED').length },
        ].map((filter) => (
          <button
            key={filter.value}
            onClick={() => setStatusFilter(filter.value)}
            className={`px-4 py-2 rounded-lg font-medium whitespace-nowrap transition-colors ${
              statusFilter === filter.value
                ? 'bg-slate-900 text-white'
                : 'bg-white border border-slate-200 text-slate-700 hover:bg-slate-50'
            }`}
          >
            {filter.label} ({filter.count})
          </button>
        ))}
      </div>

      {/* Personnel Requests List */}
      {filteredRequests.length === 0 ? (
        <div className="bg-white rounded-xl border border-slate-200 p-12 text-center">
          <Briefcase size={48} className="mx-auto text-slate-400 mb-4" />
          <p className="text-slate-600 mb-2">No personnel requests found</p>
          <p className="text-sm text-slate-500 mb-6">Get started by creating your first staffing request</p>
          <button
            onClick={onCreateNew}
            className="inline-flex items-center gap-2 px-6 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
          >
            <Plus size={20} />
            Create Personnel Request
          </button>
        </div>
      ) : (
        <div className="space-y-4">
          {filteredRequests.map((request) => (
            <div
              key={request.id}
              onClick={() => onViewDetails(request.id)}
              className="bg-white rounded-xl border border-slate-200 p-6 hover:shadow-md transition-shadow cursor-pointer"
            >
              <div className="flex items-start justify-between mb-4">
                <div className="flex-1">
                  <div className="flex items-center gap-3 mb-2">
                    <div className="w-10 h-10 bg-slate-100 rounded-lg flex items-center justify-center">
                      <Users size={20} className="text-slate-600" />
                    </div>
                    <div>
                      <h3 className="font-semibold text-slate-900">{request.request_number}</h3>
                      <p className="text-sm text-slate-600">{request.position_title}</p>
                    </div>
                  </div>
                </div>
                <span
                  className={`px-3 py-1 rounded-lg text-sm font-medium border ${getStatusColor(
                    request.status
                  )}`}
                >
                  {request.status.replace('_', ' ')}
                </span>
              </div>

              <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-4">
                <div>
                  <p className="text-xs text-slate-500 mb-1">Department</p>
                  <p className="text-sm font-medium text-slate-900">
                    {request.department?.department_name || 'N/A'}
                  </p>
                </div>
                <div>
                  <p className="text-xs text-slate-500 mb-1">Employment Type</p>
                  <p className="text-sm font-medium text-slate-900">{request.employment_type}</p>
                </div>
                <div>
                  <p className="text-xs text-slate-500 mb-1">Positions</p>
                  <p className="text-sm font-medium text-slate-900">{request.number_of_positions}</p>
                </div>
                <div>
                  <p className="text-xs text-slate-500 mb-1">Urgency</p>
                  <p className={`text-sm font-medium ${getUrgencyColor(request.urgency)}`}>
                    {request.urgency}
                  </p>
                </div>
              </div>

              <div className="flex items-center justify-between text-sm text-slate-600">
                <div>
                  Requested by {request.requested_by?.firstName} {request.requested_by?.lastName}
                </div>
                <div>{new Date(request.request_date).toLocaleDateString()}</div>
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Stats Summary */}
      <div className="mt-6 grid grid-cols-2 md:grid-cols-5 gap-4">
        <div className="bg-slate-50 rounded-lg p-4 border border-slate-200">
          <p className="text-sm text-slate-600 mb-1">HR Review</p>
          <p className="text-2xl font-bold text-slate-900">{stats.hrReview}</p>
        </div>
        <div className="bg-yellow-50 rounded-lg p-4 border border-yellow-200">
          <p className="text-sm text-yellow-700 mb-1">Pending Approval</p>
          <p className="text-2xl font-bold text-yellow-900">{stats.pendingApproval}</p>
        </div>
        <div className="bg-indigo-50 rounded-lg p-4 border border-indigo-200">
          <p className="text-sm text-indigo-700 mb-1">Recruiting</p>
          <p className="text-2xl font-bold text-indigo-900">{stats.recruiting}</p>
        </div>
        <div className="bg-emerald-50 rounded-lg p-4 border border-emerald-200">
          <p className="text-sm text-emerald-700 mb-1">Filled</p>
          <p className="text-2xl font-bold text-emerald-900">{stats.filled}</p>
        </div>
        <div className="bg-slate-50 rounded-lg p-4 border border-slate-200">
          <p className="text-sm text-slate-600 mb-1">Total</p>
          <p className="text-2xl font-bold text-slate-900">{requests.length}</p>
        </div>
      </div>
    </div>
  );
}
