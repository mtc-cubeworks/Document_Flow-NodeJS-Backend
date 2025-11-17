import { useEffect, useState } from 'react';
import { Plus, Eye, DollarSign } from 'lucide-react';
import { AdjustmentRequest } from '../../types';
import { adjustmentService } from '../../services/adjustmentService';

interface AdjustmentListProps {
  onCreateNew: () => void;
  onViewDetails: (id: string) => void;
}

export default function AdjustmentList({ onCreateNew, onViewDetails }: AdjustmentListProps) {
  const [adjustments, setAdjustments] = useState<AdjustmentRequest[]>([]);
  const [loading, setLoading] = useState(true);
  const [filter, setFilter] = useState<string>('all');

  useEffect(() => {
    loadAdjustments();
  }, []);

  const loadAdjustments = async () => {
    try {
      const data = await adjustmentService.getAll();
      setAdjustments(data);
    } catch (error) {
      console.error('Error loading adjustments:', error);
    } finally {
      setLoading(false);
    }
  };

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      PENDING: 'bg-yellow-100 text-yellow-700',
      APPROVED: 'bg-green-100 text-green-700',
      REJECTED: 'bg-red-100 text-red-700',
    };
    return colors[status] || 'bg-slate-100 text-slate-700';
  };

  const filteredAdjustments = adjustments.filter((adj) => {
    if (filter === 'all') return true;
    return adj.status === filter;
  });

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-slate-600">Loading adjustment requests...</div>
      </div>
    );
  }

  return (
    <div>
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 mb-6">
        <div>
          <h1 className="text-3xl font-bold text-slate-900">Adjustment Requests</h1>
          <p className="text-slate-600 mt-1">Manage and track payment adjustment requests (RFA)</p>
        </div>
        <button
          onClick={onCreateNew}
          className="inline-flex items-center gap-2 px-6 py-3 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
        >
          <Plus size={20} />
          New Adjustment Request
        </button>
      </div>

      <div className="bg-white rounded-xl border border-slate-200 mb-6">
        <div className="p-4 border-b border-slate-200">
          <div className="flex gap-2 overflow-x-auto">
            {['all', 'PENDING', 'APPROVED', 'REJECTED'].map((status) => (
              <button
                key={status}
                onClick={() => setFilter(status)}
                className={`px-4 py-2 rounded-lg font-medium whitespace-nowrap transition-colors ${
                  filter === status
                    ? 'bg-slate-900 text-white'
                    : 'bg-slate-100 text-slate-700 hover:bg-slate-200'
                }`}
              >
                {status === 'all' ? 'All' : status}
              </button>
            ))}
          </div>
        </div>

        {filteredAdjustments.length === 0 ? (
          <div className="p-12 text-center">
            <DollarSign className="mx-auto text-slate-300 mb-4" size={48} />
            <p className="text-slate-600 mb-4">No adjustment requests found</p>
            <button
              onClick={onCreateNew}
              className="inline-flex items-center gap-2 px-6 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
            >
              <Plus size={20} />
              Create Adjustment Request
            </button>
          </div>
        ) : (
          <div className="divide-y divide-slate-200">
            {filteredAdjustments.map((adjustment) => (
              <div
                key={adjustment.id}
                className="p-6 hover:bg-slate-50 transition-colors"
              >
                <div className="flex items-start justify-between gap-4">
                  <div className="flex-1">
                    <div className="flex items-center gap-3 mb-2">
                      <span className="font-semibold text-slate-900">
                        {adjustment.rfa_number}
                      </span>
                      <span
                        className={`px-3 py-1 rounded-full text-xs font-medium ${getStatusColor(
                          adjustment.status
                        )}`}
                      >
                        {adjustment.status}
                      </span>
                      {adjustment.amount_adjusted < 1000 && adjustment.status === 'APPROVED' && (
                        <span className="px-3 py-1 rounded-full text-xs font-medium bg-blue-100 text-blue-700">
                          AUTO-APPROVED
                        </span>
                      )}
                    </div>
                    <p className="text-slate-700 mb-2">{adjustment.purpose}</p>
                    <div className="flex flex-wrap gap-4 text-sm text-slate-600">
                      <div>
                        <span className="font-medium">Amount:</span>{' '}
                        <span className="text-slate-900 font-semibold">
                          ${adjustment.amount_adjusted.toLocaleString('en-US', {
                            minimumFractionDigits: 2,
                            maximumFractionDigits: 2,
                          })}
                        </span>
                      </div>
                      <div>
                        <span className="font-medium">Requested by:</span>{' '}
                        {adjustment.requested_by
                          ? `${adjustment.requested_by.firstName} ${adjustment.requested_by.lastName}`
                          : 'N/A'}
                      </div>
                      <div>
                        <span className="font-medium">Date:</span>{' '}
                        {new Date(adjustment.request_date).toLocaleDateString()}
                      </div>
                    </div>
                  </div>
                  <button
                    onClick={() => onViewDetails(adjustment.id)}
                    className="flex items-center gap-2 px-4 py-2 bg-slate-100 text-slate-700 rounded-lg hover:bg-slate-200 transition-colors"
                  >
                    <Eye size={18} />
                    View
                  </button>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>

      <div className="bg-slate-50 rounded-xl border border-slate-200 p-6">
        <div className="flex items-center justify-between">
          <div className="text-sm text-slate-600">
            Showing {filteredAdjustments.length} of {adjustments.length} adjustment requests
          </div>
          <div className="flex gap-6 text-sm">
            <div className="flex items-center gap-2">
              <div className="w-3 h-3 rounded-full bg-yellow-500"></div>
              <span className="text-slate-600">
                Pending: {adjustments.filter((a) => a.status === 'PENDING').length}
              </span>
            </div>
            <div className="flex items-center gap-2">
              <div className="w-3 h-3 rounded-full bg-green-500"></div>
              <span className="text-slate-600">
                Approved: {adjustments.filter((a) => a.status === 'APPROVED').length}
              </span>
            </div>
            <div className="flex items-center gap-2">
              <div className="w-3 h-3 rounded-full bg-red-500"></div>
              <span className="text-slate-600">
                Rejected: {adjustments.filter((a) => a.status === 'REJECTED').length}
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
