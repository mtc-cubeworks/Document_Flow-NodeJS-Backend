import { useEffect, useState } from 'react';
import { Plus, Eye, Package } from 'lucide-react';
import { MaterialIssuanceSlip } from '../../types';
import { materialIssuanceService } from '../../services/materialIssuanceService';

interface MaterialIssuanceListProps {
  onCreateNew: () => void;
  onViewDetails: (id: string) => void;
}

export default function MaterialIssuanceList({ onCreateNew, onViewDetails }: MaterialIssuanceListProps) {
  const [slips, setSlips] = useState<MaterialIssuanceSlip[]>([]);
  const [loading, setLoading] = useState(true);
  const [filter, setFilter] = useState<string>('all');

  useEffect(() => {
    loadSlips();
  }, []);

  const loadSlips = async () => {
    try {
      const data = await materialIssuanceService.getAll();
      setSlips(data);
    } catch (error) {
      console.error('Error loading material issuance slips:', error);
    } finally {
      setLoading(false);
    }
  };

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      PENDING: 'bg-yellow-100 text-yellow-700',
      APPROVED: 'bg-green-100 text-green-700',
      REJECTED: 'bg-red-100 text-red-700',
      ISSUED: 'bg-blue-100 text-blue-700',
    };
    return colors[status] || 'bg-slate-100 text-slate-700';
  };

  const filteredSlips = slips.filter((slip) => {
    if (filter === 'all') return true;
    return slip.status === filter;
  });

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-slate-600">Loading material issuance slips...</div>
      </div>
    );
  }

  return (
    <div>
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 mb-6">
        <div>
          <h1 className="text-3xl font-bold text-slate-900">Material Issuance Slips</h1>
          <p className="text-slate-600 mt-1">Track material requests and warehouse issuance</p>
        </div>
        <button
          onClick={onCreateNew}
          className="inline-flex items-center gap-2 px-6 py-3 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
        >
          <Plus size={20} />
          New Material Issuance
        </button>
      </div>

      <div className="bg-white rounded-xl border border-slate-200 mb-6">
        <div className="p-4 border-b border-slate-200">
          <div className="flex gap-2 overflow-x-auto">
            {['all', 'PENDING', 'APPROVED', 'ISSUED', 'REJECTED'].map((status) => (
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

        {filteredSlips.length === 0 ? (
          <div className="p-12 text-center">
            <Package className="mx-auto text-slate-300 mb-4" size={48} />
            <p className="text-slate-600 mb-4">No material issuance slips found</p>
            <button
              onClick={onCreateNew}
              className="inline-flex items-center gap-2 px-6 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
            >
              <Plus size={20} />
              Create Material Issuance
            </button>
          </div>
        ) : (
          <div className="divide-y divide-slate-200">
            {filteredSlips.map((slip) => (
              <div
                key={slip.id}
                className="p-6 hover:bg-slate-50 transition-colors"
              >
                <div className="flex items-start justify-between gap-4">
                  <div className="flex-1">
                    <div className="flex items-center gap-3 mb-2">
                      <span className="font-semibold text-slate-900">
                        {slip.mis_number}
                      </span>
                      <span
                        className={`px-3 py-1 rounded-full text-xs font-medium ${getStatusColor(
                          slip.status
                        )}`}
                      >
                        {slip.status}
                      </span>
                    </div>
                    <div className="flex flex-wrap gap-4 text-sm text-slate-600 mb-2">
                      <div>
                        <span className="font-medium">Project:</span>{' '}
                        <span className="text-slate-900">{slip.project_number}</span>
                      </div>
                      <div>
                        <span className="font-medium">Charged to:</span>{' '}
                        <span className="text-slate-900">{slip.charged_to}</span>
                      </div>
                      <div>
                        <span className="font-medium">Items:</span>{' '}
                        <span className="text-slate-900">{slip.items?.length || 0}</span>
                      </div>
                    </div>
                    <div className="flex flex-wrap gap-4 text-sm text-slate-600">
                      <div>
                        <span className="font-medium">Issued by:</span>{' '}
                        {slip.issued_by
                          ? `${slip.issued_by.firstName} ${slip.issued_by.lastName}`
                          : 'N/A'}
                      </div>
                      <div>
                        <span className="font-medium">Date:</span>{' '}
                        {new Date(slip.date).toLocaleDateString()}
                      </div>
                    </div>
                  </div>
                  <button
                    onClick={() => onViewDetails(slip.id)}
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
            Showing {filteredSlips.length} of {slips.length} material issuance slips
          </div>
          <div className="flex gap-6 text-sm">
            <div className="flex items-center gap-2">
              <div className="w-3 h-3 rounded-full bg-yellow-500"></div>
              <span className="text-slate-600">
                Pending: {slips.filter((s) => s.status === 'PENDING').length}
              </span>
            </div>
            <div className="flex items-center gap-2">
              <div className="w-3 h-3 rounded-full bg-green-500"></div>
              <span className="text-slate-600">
                Approved: {slips.filter((s) => s.status === 'APPROVED').length}
              </span>
            </div>
            <div className="flex items-center gap-2">
              <div className="w-3 h-3 rounded-full bg-blue-500"></div>
              <span className="text-slate-600">
                Issued: {slips.filter((s) => s.status === 'ISSUED').length}
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
