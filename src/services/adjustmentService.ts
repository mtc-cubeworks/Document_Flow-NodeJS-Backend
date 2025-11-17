import api from '../lib/api';
import { AdjustmentRequest } from '../types';

export interface CreateAdjustmentRequest {
  purpose: string;
  details: string;
  amountAdjusted: number;
  businessManagerId?: string;
}

export interface ApproveAdjustmentRequest {
  comments?: string;
}

export interface RejectAdjustmentRequest {
  reason: string;
}

export const adjustmentService = {
  // Get all adjustment requests
  async getAll(): Promise<AdjustmentRequest[]> {
    const response = await api.get('/adjustments');
    return response.data;
  },

  // Get adjustment request by ID
  async getById(id: string): Promise<AdjustmentRequest> {
    const response = await api.get(`/adjustments/${id}`);
    return response.data;
  },

  // Get adjustment requests by requester
  async getByRequester(requesterId: string): Promise<AdjustmentRequest[]> {
    const response = await api.get(`/adjustments/requester/${requesterId}`);
    return response.data;
  },

  // Get pending adjustment requests
  async getPending(): Promise<AdjustmentRequest[]> {
    const response = await api.get('/adjustments/pending');
    return response.data;
  },

  // Create new adjustment request
  async create(data: CreateAdjustmentRequest): Promise<AdjustmentRequest> {
    const response = await api.post('/adjustments', data);
    return response.data;
  },

  // Approve adjustment request
  async approve(id: string, data: ApproveAdjustmentRequest): Promise<AdjustmentRequest> {
    const response = await api.post(`/adjustments/${id}/approve`, data);
    return response.data;
  },

  // Reject adjustment request
  async reject(id: string, data: RejectAdjustmentRequest): Promise<AdjustmentRequest> {
    const response = await api.post(`/adjustments/${id}/reject`, data);
    return response.data;
  },
};
