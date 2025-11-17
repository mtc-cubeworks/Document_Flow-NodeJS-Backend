import { useState } from 'react';
import { ArrowLeft } from 'lucide-react';
import * as planeTicketService from '../../services/planeTicketService';

interface CreatePlaneTicketRequestProps {
  onBack: () => void;
  onSuccess: () => void;
}

export default function CreatePlaneTicketRequest({ onBack, onSuccess }: CreatePlaneTicketRequestProps) {
  const [loading, setLoading] = useState(false);
  const [formData, setFormData] = useState({
    first_name: '',
    middle_name: '',
    family_name: '',
    contact_number: '',
    charge_to: '',
    trip_type: 'ONE_WAY' as 'ONE_WAY' | 'ROUND_TRIP',
    departure_date: '',
    departure_location: '',
    return_date: '',
    return_location: '',
    baggage: '',
    purpose_of_travel: '',
    notes: '',
  });

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!formData.first_name || !formData.family_name || !formData.contact_number ||
        !formData.departure_date || !formData.departure_location || !formData.purpose_of_travel) {
      alert('Please fill in all required fields');
      return;
    }

    try {
      setLoading(true);
      await planeTicketService.create({
        first_name: formData.first_name,
        middle_name: formData.middle_name || undefined,
        family_name: formData.family_name,
        contact_number: formData.contact_number,
        charge_to: formData.charge_to,
        trip_type: formData.trip_type,
        departure_date: formData.departure_date,
        departure_location: formData.departure_location,
        return_date: formData.return_date || undefined,
        return_location: formData.return_location || undefined,
        baggage: formData.baggage || undefined,
        purpose_of_travel: formData.purpose_of_travel,
        notes: formData.notes || undefined,
      });
      onSuccess();
    } catch (error) {
      console.error('Error creating plane ticket request:', error);
      alert('Failed to create ticket request. Please try again.');
    } finally {
      setLoading(false);
    }
  };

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
        <h1 className="text-2xl font-bold text-slate-900">New Plane Ticket Request</h1>
        <p className="text-slate-600 mt-1">Submit a request for employee travel</p>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        {/* Passenger Information */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4">Passenger Information</h2>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                First Name <span className="text-red-500">*</span>
              </label>
              <input
                type="text"
                value={formData.first_name}
                onChange={e => setFormData({ ...formData, first_name: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">Middle Name</label>
              <input
                type="text"
                value={formData.middle_name}
                onChange={e => setFormData({ ...formData, middle_name: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Family Name <span className="text-red-500">*</span>
              </label>
              <input
                type="text"
                value={formData.family_name}
                onChange={e => setFormData({ ...formData, family_name: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                required
              />
            </div>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mt-6">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Contact Number <span className="text-red-500">*</span>
              </label>
              <input
                type="tel"
                value={formData.contact_number}
                onChange={e => setFormData({ ...formData, contact_number: e.target.value })}
                placeholder="+63 XXX XXX XXXX"
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Charge To <span className="text-red-500">*</span>
              </label>
              <input
                type="text"
                value={formData.charge_to}
                onChange={e => setFormData({ ...formData, charge_to: e.target.value })}
                placeholder="Department or Project"
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                required
              />
            </div>
          </div>
        </div>

        {/* Travel Details */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4">Travel Details</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Trip Type <span className="text-red-500">*</span>
              </label>
              <select
                value={formData.trip_type}
                onChange={e => setFormData({ ...formData, trip_type: e.target.value as 'ONE_WAY' | 'ROUND_TRIP' })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              >
                <option value="ONE_WAY">One Way</option>
                <option value="ROUND_TRIP">Round Trip</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">Baggage</label>
              <input
                type="text"
                value={formData.baggage}
                onChange={e => setFormData({ ...formData, baggage: e.target.value })}
                placeholder="e.g., 20kg checked, 7kg carry-on"
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              />
            </div>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mt-6">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Departure Date <span className="text-red-500">*</span>
              </label>
              <input
                type="datetime-local"
                value={formData.departure_date}
                onChange={e => setFormData({ ...formData, departure_date: e.target.value })}
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Departure Location <span className="text-red-500">*</span>
              </label>
              <input
                type="text"
                value={formData.departure_location}
                onChange={e => setFormData({ ...formData, departure_location: e.target.value })}
                placeholder="e.g., Manila (MNL)"
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                required
              />
            </div>
          </div>
          {formData.trip_type === 'ROUND_TRIP' && (
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mt-6">
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Return Date</label>
                <input
                  type="datetime-local"
                  value={formData.return_date}
                  onChange={e => setFormData({ ...formData, return_date: e.target.value })}
                  className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Return Location</label>
                <input
                  type="text"
                  value={formData.return_location}
                  onChange={e => setFormData({ ...formData, return_location: e.target.value })}
                  placeholder="e.g., Cebu (CEB)"
                  className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
            </div>
          )}
        </div>

        {/* Purpose and Notes */}
        <div className="bg-white rounded-lg border border-slate-200 p-6">
          <h2 className="text-lg font-semibold text-slate-900 mb-4">Purpose and Notes</h2>
          <div className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">
                Purpose of Travel <span className="text-red-500">*</span>
              </label>
              <textarea
                value={formData.purpose_of_travel}
                onChange={e => setFormData({ ...formData, purpose_of_travel: e.target.value })}
                rows={3}
                placeholder="Describe the purpose of this travel..."
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-slate-700 mb-2">Additional Notes</label>
              <textarea
                value={formData.notes}
                onChange={e => setFormData({ ...formData, notes: e.target.value })}
                rows={3}
                placeholder="Any additional information..."
                className="w-full px-3 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
              />
            </div>
          </div>
        </div>

        {/* Actions */}
        <div className="flex gap-3 justify-end">
          <button
            type="button"
            onClick={onBack}
            className="px-6 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50 transition-colors"
            disabled={loading}
          >
            Cancel
          </button>
          <button
            type="submit"
            className="px-6 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors disabled:opacity-50"
            disabled={loading}
          >
            {loading ? 'Creating...' : 'Create Ticket Request'}
          </button>
        </div>
      </form>
    </div>
  );
}
