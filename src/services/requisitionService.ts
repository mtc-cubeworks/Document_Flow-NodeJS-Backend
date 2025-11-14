import api from '../lib/api';
import { RequisitionSlip, RequestItem } from '../types';

export async function createRequisitionSlip(data: {
  purpose: string;
  departmentId: string;
  items: Array<{
    description: string;
    quantity: number;
    unit: string;
    estimatedCost: number;
    specification: string;
  }>;
}) {
  const response = await api.post('/requisitions', data);
  return response.data as RequisitionSlip;
}

export async function getRequisitionSlips() {
  const response = await api.get('/requisitions');
  return response.data as RequisitionSlip[];
}

export async function getRequisitionSlip(id: string) {
  const response = await api.get(`/requisitions/${id}`);
  return response.data as RequisitionSlip;
}

export async function updateRequisitionSlip(
  id: string,
  data: {
    purpose: string;
    departmentId: string;
    items: Array<{
      description: string;
      quantity: number;
      unit: string;
      estimatedCost: number;
      specification: string;
    }>;
  }
) {
  const response = await api.put(`/requisitions/${id}`, data);
  return response.data as RequisitionSlip;
}

export async function submitRequisitionSlip(id: string) {
  const response = await api.post(`/requisitions/${id}/submit`);
  return response.data as RequisitionSlip;
}

export async function approveRequisition(id: string, comments: string = '') {
  const response = await api.post(`/requisitions/${id}/approve`, { comments });
  return response.data as RequisitionSlip;
}

export async function rejectRequisition(id: string, comments: string) {
  const response = await api.post(`/requisitions/${id}/reject`, { comments });
  return response.data as RequisitionSlip;
}

export async function deleteRequisitionSlip(id: string) {
  await api.delete(`/requisitions/${id}`);
}

// Placeholder for approval history - would need backend endpoint
export async function getApprovalHistory(
  entityType: 'REQUISITION_SLIP' | 'REQUISITION_FOR_PAYMENT' | 'OTHER_REQUEST',
  entityId: string
) {
  // TODO: Create backend endpoint for approval history
  console.warn('getApprovalHistory not yet implemented - needs backend endpoint');
  return Promise.resolve([]);
}
