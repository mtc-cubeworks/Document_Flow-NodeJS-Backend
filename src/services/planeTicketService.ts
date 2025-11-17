import api from '../lib/api';
import { PlaneTicketRequest, TripType } from '../types';

export interface CreatePlaneTicketRequestData {
  first_name: string;
  middle_name?: string;
  family_name: string;
  contact_number: string;
  charge_to: string;
  trip_type: TripType;
  departure_date: string;
  departure_location: string;
  return_date?: string;
  return_location?: string;
  baggage?: string;
  purpose_of_travel: string;
  notes?: string;
}

export interface UpdatePlaneTicketRequestData {
  first_name?: string;
  middle_name?: string;
  family_name?: string;
  contact_number?: string;
  charge_to?: string;
  trip_type?: TripType;
  departure_date?: string;
  departure_location?: string;
  return_date?: string;
  return_location?: string;
  baggage?: string;
  purpose_of_travel?: string;
  notes?: string;
}

export interface BookPlaneTicketData {
  booking_reference: string;
  booking_date: string;
  airline?: string;
  flight_number?: string;
  ticket_cost?: number;
}

export const getAll = async (): Promise<PlaneTicketRequest[]> => {
  const response = await api.get('/PlaneTicketRequests');
  return response.data;
};

export const getById = async (id: string): Promise<PlaneTicketRequest> => {
  const response = await api.get(`/PlaneTicketRequests/${id}`);
  return response.data;
};

export const getPendingApproval = async (): Promise<PlaneTicketRequest[]> => {
  const response = await api.get('/PlaneTicketRequests/pending-approval');
  return response.data;
};

export const getByPreparedBy = async (preparedById: string): Promise<PlaneTicketRequest[]> => {
  const response = await api.get(`/PlaneTicketRequests/prepared-by/${preparedById}`);
  return response.data;
};

export const create = async (data: CreatePlaneTicketRequestData): Promise<PlaneTicketRequest> => {
  const response = await api.post('/PlaneTicketRequests', data);
  return response.data;
};

export const update = async (id: string, data: UpdatePlaneTicketRequestData): Promise<PlaneTicketRequest> => {
  const response = await api.put(`/PlaneTicketRequests/${id}`, data);
  return response.data;
};

export const remove = async (id: string): Promise<void> => {
  await api.delete(`/PlaneTicketRequests/${id}`);
};

export const submit = async (id: string): Promise<PlaneTicketRequest> => {
  const response = await api.post(`/PlaneTicketRequests/${id}/submit`);
  return response.data;
};

export const approve = async (id: string, comments?: string): Promise<PlaneTicketRequest> => {
  const response = await api.post(`/PlaneTicketRequests/${id}/approve`, { comments });
  return response.data;
};

export const reject = async (id: string, reason: string): Promise<PlaneTicketRequest> => {
  const response = await api.post(`/PlaneTicketRequests/${id}/reject`, { reason });
  return response.data;
};

export const markAsBooked = async (id: string, data: BookPlaneTicketData): Promise<PlaneTicketRequest> => {
  const response = await api.post(`/PlaneTicketRequests/${id}/book`, data);
  return response.data;
};

export const cancel = async (id: string, reason: string): Promise<PlaneTicketRequest> => {
  const response = await api.post(`/PlaneTicketRequests/${id}/cancel`, reason);
  return response.data;
};
