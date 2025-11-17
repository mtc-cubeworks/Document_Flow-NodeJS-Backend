import { useState, useEffect } from 'react';
import { ArrowLeft, Calendar, MapPin, User, Phone, CreditCard, Plane } from 'lucide-react';
import { PlaneTicketRequest } from '../../types';
import * as planeTicketService from '../../services/planeTicketService';
import { useAuth } from '../../contexts/AuthContext';

interface PlaneTicketRequestDetailsProps {
  requestId: string;
  onBack: () => void;
}

export default function PlaneTicketRequestDetails({ requestId, onBack }: PlaneTicketRequestDetailsProps) {
  const { profile } = useAuth();
  const [request, setRequest] = useState<PlaneTicketRequest | null>(null);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(false);
  const [showRejectDialog, setShowRejectDialog] = useState(false);
  const [showBookDialog, setShowBookDialog] = useState(false);
  const [rejectionReason, setRejectionReason] = useState('');
  const [bookingData, setBookingData] = useState({
    booking_reference: '',
    booking_date: new Date().toISOString().split('T')[0],
    airline: '',
    flight_number: '',
    ticket_cost: '',
  });

  useEffect(() => {
    loadRequest();
  }, [requestId]);

  const loadRequest = async () => {
    try {
      setLoading(true);
      const data = await planeTicketService.getById(requestId);
      setRequest(data);
    } catch (error) {
      console.error('Error loading plane ticket request:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async () => {
    if (!window.confirm('Submit this ticket request for approval?')) return;
    
    try {
      setActionLoading(true);
      await planeTicketService.submit(requestId);
      await loadRequest();
    } catch (error) {
      console.error('Error submitting request:', error);
      alert('Failed to submit request');
    } finally {
      setActionLoading(false);
    }
  };

  const handleApprove = async () => {
    if (!window.confirm('Approve this ticket request?')) return;
    
    try {
      setActionLoading(true);
      await planeTicketService.approve(requestId);
      await loadRequest();
    } catch (error) {
      console.error('Error approving request:', error);
      alert('Failed to approve request');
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
      await planeTicketService.reject(requestId, rejectionReason);
      setShowRejectDialog(false);
      await loadRequest();
    } catch (error) {
      console.error('Error rejecting request:', error);
      alert('Failed to reject request');
    } finally {
      setActionLoading(false);
    }
  };

  const handleBook = async () => {
    if (!bookingData.booking_reference.trim()) {
      alert('Please provide a booking reference');
      return;
    }
    
    try {
      setActionLoading(true);
      await planeTicketService.markAsBooked(requestId, {
        booking_reference: bookingData.booking_reference,
        booking_date: new Date(bookingData.booking_date).toISOString(),
        airline: bookingData.airline || undefined,
        flight_number: bookingData.flight_number || undefined,
        ticket_cost: bookingData.ticket_cost ? parseFloat(bookingData.ticket_cost) : undefined,
      });
      setShowBookDialog(false);
      await loadRequest();
    } catch (error) {
      console.error('Error booking ticket:', error);
      alert('Failed to mark as booked');
    } finally {
      setActionLoading(false);
    }
  };

  const canSubmit = request?.status === 'DRAFT' && request?.prepared_by_id === profile?.id;
  const canApprove = request?.status === 'SUBMITTED' && (profile?.role === 'APPROVER' || profile?.role === 'ADMIN' || profile?.role === 'SYSTEM_ADMIN');
  const canBook = request?.status === 'APPROVED' && (profile?.role === 'ADMIN' || profile?.role === 'SYSTEM_ADMIN');

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      DRAFT: 'bg-slate-50 text-slate-700 border-slate-200',
      SUBMITTED: 'bg-blue-50 text-blue-700 border-blue-200',
      APPROVED: 'bg-green-50 text-green-700 border-green-200',
      REJECTED: 'bg-red-50 text-red-700 border-red-200',
      BOOKED: 'bg-emerald-50 text-emerald-700 border-emerald-200',
      CANCELLED: 'bg-gray-50 text-gray-700 border-gray-200',
    };
    return colors[status] || 'bg-gray-50 text-gray-700 border-gray-200';
  };

  if (loading) {
    return <div className="flex items-center justify-center h-64">Loading...</div>;
  }

  if (!request) {
    return <div className="text-center py-12">Ticket request not found</div>;
  }

  return (
    <div className="max-w-4xl mx-auto">
      <div className="mb-6">
        <button
          onClick={onBack}
          className="flex items-center gap-2 text-slate-600 hover:text-slate-900 mb-4"
        >
          <ArrowLeft className="w-4 h-4" />
          Back to Ticket Requests
        </button>
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-2xl font-bold text-slate-900">{request.request_number}</h1>
            <p className="text-slate-600 mt-1">Plane Ticket Request Details</p>
          </div>
          <span className={`px-4 py-2 rounded-full text-sm font-medium border ${getStatusColor(request.status)}`}>
            {request.status.replace('_', ' ')}
          </span>
        </div>
      </div>

      <div className="space-y-6">
        {/* Passenger Information */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4 flex items-center gap-2">
            <User className="w-5 h-5" />
            Passenger Information
          </h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <p className="text-sm text-slate-500">Full Name</p>
              <p className="font-medium text-slate-900">
                {request.first_name} {request.middle_name ? request.middle_name + ' ' : ''}{request.family_name}
              </p>
            </div>
            <div>
              <p className="text-sm text-slate-500">Contact Number</p>
              <p className="font-medium text-slate-900 flex items-center gap-2">
                <Phone className="w-4 h-4 text-slate-400" />
                {request.contact_number}
              </p>
            </div>
            <div>
              <p className="text-sm text-slate-500">Charge To</p>
              <p className="font-medium text-slate-900">{request.charge_to}</p>
            </div>
          </div>
        </div>

        {/* Travel Details */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4 flex items-center gap-2">
            <Plane className="w-5 h-5" />
            Travel Details
          </h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <p className="text-sm text-slate-500">Trip Type</p>
              <p className="font-medium text-slate-900">
                {request.trip_type === 'ONE_WAY' ? 'One Way' : 'Round Trip'}
              </p>
            </div>
            {request.baggage && (
              <div>
                <p className="text-sm text-slate-500">Baggage</p>
                <p className="font-medium text-slate-900">{request.baggage}</p>
              </div>
            )}
            <div>
              <p className="text-sm text-slate-500">Departure</p>
              <p className="font-medium text-slate-900 flex items-center gap-2">
                <Calendar className="w-4 h-4 text-slate-400" />
                {new Date(request.departure_date).toLocaleString()}
              </p>
              <p className="text-sm text-slate-600 flex items-center gap-2 mt-1">
                <MapPin className="w-4 h-4 text-slate-400" />
                {request.departure_location}
              </p>
            </div>
            {request.return_date && (
              <div>
                <p className="text-sm text-slate-500">Return</p>
                <p className="font-medium text-slate-900 flex items-center gap-2">
                  <Calendar className="w-4 h-4 text-slate-400" />
                  {new Date(request.return_date).toLocaleString()}
                </p>
                {request.return_location && (
                  <p className="text-sm text-slate-600 flex items-center gap-2 mt-1">
                    <MapPin className="w-4 h-4 text-slate-400" />
                    {request.return_location}
                  </p>
                )}
              </div>
            )}
          </div>
        </div>

        {/* Purpose */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4">Purpose of Travel</h2>
          <p className="text-slate-700 whitespace-pre-wrap">{request.purpose_of_travel}</p>
        </div>

        {/* Booking Information */}
        {request.booking_reference && (
          <div className="bg-emerald-50 rounded-lg border border-emerald-200 p-6">
            <h2 className="text-lg font-semibold text-emerald-900 mb-4 flex items-center gap-2">
              <CreditCard className="w-5 h-5" />
              Booking Information
            </h2>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <p className="text-sm text-emerald-600">Booking Reference</p>
                <p className="font-medium text-emerald-900">{request.booking_reference}</p>
              </div>
              {request.booking_date && (
                <div>
                  <p className="text-sm text-emerald-600">Booking Date</p>
                  <p className="font-medium text-emerald-900">
                    {new Date(request.booking_date).toLocaleDateString()}
                  </p>
                </div>
              )}
              {request.airline && (
                <div>
                  <p className="text-sm text-emerald-600">Airline</p>
                  <p className="font-medium text-emerald-900">{request.airline}</p>
                </div>
              )}
              {request.flight_number && (
                <div>
                  <p className="text-sm text-emerald-600">Flight Number</p>
                  <p className="font-medium text-emerald-900">{request.flight_number}</p>
                </div>
              )}
              {request.ticket_cost && (
                <div>
                  <p className="text-sm text-emerald-600">Ticket Cost</p>
                  <p className="font-medium text-emerald-900">₱{request.ticket_cost.toLocaleString()}</p>
                </div>
              )}
            </div>
          </div>
        )}

        {/* Rejection Reason */}
        {request.rejection_reason && (
          <div className="bg-red-50 rounded-lg border border-red-200 p-6">
            <h2 className="text-lg font-semibold text-red-900 mb-2">Rejection Reason</h2>
            <p className="text-red-700">{request.rejection_reason}</p>
          </div>
        )}

        {/* Notes */}
        {request.notes && (
          <div className="bg-white rounded-lg border border-slate-200 p-6">
            <h2 className="text-lg font-semibold text-slate-900 mb-4">Additional Notes</h2>
            <p className="text-slate-700 whitespace-pre-wrap">{request.notes}</p>
          </div>
        )}

        {/* Actions */}
        <div className="flex gap-3 justify-end">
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
          {canBook && (
            <button
              onClick={() => setShowBookDialog(true)}
              disabled={actionLoading}
              className="px-6 py-2 bg-emerald-600 text-white rounded-lg hover:bg-emerald-700 transition-colors disabled:opacity-50"
            >
              Mark as Booked
            </button>
          )}
        </div>
      </div>

      {/* Reject Dialog */}
      {showRejectDialog && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 z-50">
          <div className="bg-white rounded-lg max-w-md w-full p-6">
            <h3 className="text-lg font-semibold text-slate-900 mb-4">Reject Ticket Request</h3>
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

      {/* Book Dialog */}
      {showBookDialog && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 z-50">
          <div className="bg-white rounded-lg max-w-md w-full p-6">
            <h3 className="text-lg font-semibold text-slate-900 mb-4">Mark as Booked</h3>
            <div className="space-y-4">
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Booking Reference <span className="text-red-500">*</span>
                </label>
                <input
                  type="text"
                  value={bookingData.booking_reference}
                  onChange={e => setBookingData({ ...bookingData, booking_reference: e.target.value })}
                  className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Booking Date</label>
                <input
                  type="date"
                  value={bookingData.booking_date}
                  onChange={e => setBookingData({ ...bookingData, booking_date: e.target.value })}
                  className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Airline</label>
                <input
                  type="text"
                  value={bookingData.airline}
                  onChange={e => setBookingData({ ...bookingData, airline: e.target.value })}
                  className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Flight Number</label>
                <input
                  type="text"
                  value={bookingData.flight_number}
                  onChange={e => setBookingData({ ...bookingData, flight_number: e.target.value })}
                  className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Ticket Cost</label>
                <input
                  type="number"
                  step="0.01"
                  value={bookingData.ticket_cost}
                  onChange={e => setBookingData({ ...bookingData, ticket_cost: e.target.value })}
                  className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
            </div>
            <div className="flex gap-3 justify-end mt-6">
              <button
                onClick={() => setShowBookDialog(false)}
                className="px-4 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50"
              >
                Cancel
              </button>
              <button
                onClick={handleBook}
                disabled={actionLoading}
                className="px-4 py-2 bg-emerald-600 text-white rounded-lg hover:bg-emerald-700 disabled:opacity-50"
              >
                Confirm Booking
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
