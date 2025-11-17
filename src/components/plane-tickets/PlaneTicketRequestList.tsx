import { useState, useEffect } from 'react';
import { Plane, Plus, Calendar, MapPin } from 'lucide-react';
import { PlaneTicketRequest, PlaneTicketStatus } from '../../types';
import * as planeTicketService from '../../services/planeTicketService';

interface PlaneTicketRequestListProps {
  onCreateNew: () => void;
  onViewDetails: (id: string) => void;
}

export default function PlaneTicketRequestList({ onCreateNew, onViewDetails }: PlaneTicketRequestListProps) {
  const [requests, setRequests] = useState<PlaneTicketRequest[]>([]);
  const [loading, setLoading] = useState(true);
  const [statusFilter, setStatusFilter] = useState<PlaneTicketStatus | 'ALL'>('ALL');

  useEffect(() => {
    loadRequests();
  }, []);

  const loadRequests = async () => {
    try {
      setLoading(true);
      const data = await planeTicketService.getAll();
      setRequests(data);
    } catch (error) {
      console.error('Error loading plane ticket requests:', error);
    } finally {
      setLoading(false);
    }
  };

  const filteredRequests = statusFilter === 'ALL'
    ? requests
    : requests.filter(req => req.status === statusFilter);

  const getStatusColor = (status: PlaneTicketStatus) => {
    const colors = {
      DRAFT: 'bg-slate-50 text-slate-700 border-slate-200',
      SUBMITTED: 'bg-blue-50 text-blue-700 border-blue-200',
      APPROVED: 'bg-green-50 text-green-700 border-green-200',
      REJECTED: 'bg-red-50 text-red-700 border-red-200',
      BOOKED: 'bg-emerald-50 text-emerald-700 border-emerald-200',
      CANCELLED: 'bg-gray-50 text-gray-700 border-gray-200',
    };
    return colors[status] || 'bg-gray-50 text-gray-700 border-gray-200';
  };

  const getTripTypeLabel = (tripType: string) => {
    return tripType === 'ONE_WAY' ? 'One Way' : 'Round Trip';
  };

  const stats = {
    pending: requests.filter(r => r.status === 'SUBMITTED').length,
    approved: requests.filter(r => r.status === 'APPROVED').length,
    booked: requests.filter(r => r.status === 'BOOKED').length,
    total: requests.length,
  };

  const statusTabs: Array<{ label: string; value: PlaneTicketStatus | 'ALL' }> = [
    { label: 'All', value: 'ALL' },
    { label: 'Draft', value: 'DRAFT' },
    { label: 'Submitted', value: 'SUBMITTED' },
    { label: 'Approved', value: 'APPROVED' },
    { label: 'Booked', value: 'BOOKED' },
    { label: 'Rejected', value: 'REJECTED' },
    { label: 'Cancelled', value: 'CANCELLED' },
  ];

  if (loading) {
    return <div className="flex items-center justify-center h-64">Loading...</div>;
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">Plane Ticket Requests</h1>
          <p className="text-slate-600 mt-1">Manage employee travel bookings</p>
        </div>
        <button
          onClick={onCreateNew}
          className="flex items-center gap-2 bg-slate-900 text-white px-4 py-2 rounded-lg hover:bg-slate-800 transition-colors"
        >
          <Plus className="w-4 h-4" />
          New Ticket Request
        </button>
      </div>

      {/* Statistics */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
        <div className="bg-blue-50 rounded-lg p-4 border border-blue-200">
          <div className="text-blue-600 text-sm font-medium">Pending Approval</div>
          <div className="text-2xl font-bold text-blue-900 mt-1">{stats.pending}</div>
        </div>
        <div className="bg-green-50 rounded-lg p-4 border border-green-200">
          <div className="text-green-600 text-sm font-medium">Approved</div>
          <div className="text-2xl font-bold text-green-900 mt-1">{stats.approved}</div>
        </div>
        <div className="bg-emerald-50 rounded-lg p-4 border border-emerald-200">
          <div className="text-emerald-600 text-sm font-medium">Booked</div>
          <div className="text-2xl font-bold text-emerald-900 mt-1">{stats.booked}</div>
        </div>
        <div className="bg-slate-50 rounded-lg p-4 border border-slate-200">
          <div className="text-slate-600 text-sm font-medium">Total Requests</div>
          <div className="text-2xl font-bold text-slate-900 mt-1">{stats.total}</div>
        </div>
      </div>

      {/* Status Filter Tabs */}
      <div className="border-b border-slate-200">
        <div className="flex gap-4 overflow-x-auto">
          {statusTabs.map(tab => (
            <button
              key={tab.value}
              onClick={() => setStatusFilter(tab.value)}
              className={`px-4 py-2 font-medium transition-colors whitespace-nowrap border-b-2 ${
                statusFilter === tab.value
                  ? 'border-slate-900 text-slate-900'
                  : 'border-transparent text-slate-500 hover:text-slate-700'
              }`}
            >
              {tab.label}
            </button>
          ))}
        </div>
      </div>

      {/* Requests List */}
      {filteredRequests.length === 0 ? (
        <div className="text-center py-12">
          <Plane className="w-12 h-12 text-slate-400 mx-auto mb-3" />
          <h3 className="text-lg font-medium text-slate-900 mb-1">No ticket requests found</h3>
          <p className="text-slate-600 mb-4">Get started by creating a new ticket request</p>
          <button
            onClick={onCreateNew}
            className="inline-flex items-center gap-2 bg-slate-900 text-white px-4 py-2 rounded-lg hover:bg-slate-800 transition-colors"
          >
            <Plus className="w-4 h-4" />
            Create Ticket Request
          </button>
        </div>
      ) : (
        <div className="grid gap-4">
          {filteredRequests.map(request => (
            <div
              key={request.id}
              onClick={() => onViewDetails(request.id)}
              className="bg-white border border-slate-200 rounded-lg p-6 hover:border-slate-300 hover:shadow-md transition-all cursor-pointer"
            >
              <div className="flex items-start justify-between mb-4">
                <div className="flex items-start gap-3">
                  <div className="bg-blue-50 p-2 rounded-lg">
                    <Plane className="w-5 h-5 text-blue-600" />
                  </div>
                  <div>
                    <h3 className="font-semibold text-slate-900">
                      {request.first_name} {request.middle_name ? request.middle_name + ' ' : ''}{request.family_name}
                    </h3>
                    <p className="text-sm text-slate-600">{request.request_number}</p>
                  </div>
                </div>
                <span className={`px-3 py-1 rounded-full text-xs font-medium border ${getStatusColor(request.status)}`}>
                  {request.status.replace('_', ' ')}
                </span>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div className="flex items-start gap-2">
                  <Calendar className="w-4 h-4 text-slate-400 mt-0.5" />
                  <div>
                    <p className="text-xs text-slate-500">Departure</p>
                    <p className="text-sm font-medium text-slate-900">
                      {new Date(request.departure_date).toLocaleDateString()}
                    </p>
                  </div>
                </div>
                <div className="flex items-start gap-2">
                  <MapPin className="w-4 h-4 text-slate-400 mt-0.5" />
                  <div>
                    <p className="text-xs text-slate-500">Route</p>
                    <p className="text-sm font-medium text-slate-900">
                      {request.departure_location} → {request.return_location || 'One Way'}
                    </p>
                  </div>
                </div>
                <div>
                  <p className="text-xs text-slate-500">Trip Type</p>
                  <p className="text-sm font-medium text-slate-900">{getTripTypeLabel(request.trip_type)}</p>
                </div>
              </div>

              {request.purpose_of_travel && (
                <div className="mt-4 pt-4 border-t border-slate-100">
                  <p className="text-xs text-slate-500 mb-1">Purpose</p>
                  <p className="text-sm text-slate-700 line-clamp-2">{request.purpose_of_travel}</p>
                </div>
              )}

              {request.booking_reference && (
                <div className="mt-3">
                  <span className="inline-flex items-center gap-1 text-xs bg-emerald-50 text-emerald-700 px-2 py-1 rounded">
                    Booking: {request.booking_reference}
                  </span>
                </div>
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
