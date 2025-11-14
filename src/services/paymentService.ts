import api from '../lib/api';
import { RequisitionForPayment, CheckVoucher, Check } from '../types';

export async function createRequisitionForPayment(data: {
  payeeName: string;
  payeeDetails: string;
  amount: number;
  purpose: string;
  category: string;
  departmentId: string;
}) {
  const response = await api.post('/payments', data);
  return response.data as RequisitionForPayment;
}

export async function getRequisitionsForPayment() {
  const response = await api.get('/payments');
  return response.data as RequisitionForPayment[];
}

export async function getRequisitionForPayment(id: string) {
  const response = await api.get(`/payments/${id}`);
  return response.data as RequisitionForPayment;
}

export async function submitRequisitionForPayment(id: string) {
  const response = await api.post(`/payments/${id}/submit`);
  return response.data as RequisitionForPayment;
}

export async function approvePaymentRequest(id: string, comments: string = '') {
  const response = await api.post(`/payments/${id}/approve`, { comments });
  return response.data as RequisitionForPayment;
}

export async function rejectPaymentRequest(id: string, comments: string) {
  const response = await api.post(`/payments/${id}/reject`, { comments });
  return response.data as RequisitionForPayment;
}

export async function generateCheckVoucher(rfpId: string) {
  const response = await api.post(`/payments/${rfpId}/generate-cv`);
  return response.data as CheckVoucher;
}

export async function getCheckVouchers() {
  const response = await api.get('/vouchers');
  return response.data as CheckVoucher[];
}

export async function issueCheck(cvId: string, bankAccountId: string, checkNumber: string) {
  const response = await api.post(`/vouchers/${cvId}/issue-check`, {
    bankAccountId,
    checkNumber,
  });
  return response.data as Check;
}

export async function getChecks() {
  const response = await api.get('/checks');
  return response.data as Check[];
}

export async function disburseCheck(checkId: string, receivedBy: string) {
  const response = await api.post(`/checks/${checkId}/disburse`, { receivedBy });
  return response.data as Check;
}

// Alias for backward compatibility
export const createCheckVoucher = generateCheckVoucher;

// Placeholder functions for CV approval workflow (can be implemented if needed)
export async function verifyCheckVoucher(id: string) {
  // TODO: Implement verify endpoint on backend if needed
  console.warn('verifyCheckVoucher not yet implemented');
  return Promise.resolve({} as CheckVoucher);
}

export async function approveCheckVoucher(id: string) {
  // TODO: Implement approve CV endpoint on backend if needed
  console.warn('approveCheckVoucher not yet implemented');
  return Promise.resolve({} as CheckVoucher);
}
