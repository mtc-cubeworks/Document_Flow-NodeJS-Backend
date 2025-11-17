import api from '../lib/api';
import { CashAdvanceAgreement } from '../types';

export interface CreateCashAdvanceAgreementData {
  employee_id: string;
  employee_name: string;
  cash_advance_amount: number;
  repayment_amount: number;
  repayment_terms?: string;
  signed_date: string;
  purpose?: string;
  notes?: string;
}

export interface UpdateCashAdvanceAgreementData {
  employee_name?: string;
  cash_advance_amount?: number;
  repayment_amount?: number;
  repayment_terms?: string;
  signed_date?: string;
  purpose?: string;
  notes?: string;
}

export interface DisburseCashAdvanceData {
  disbursement_date: string;
  disbursement_method: string;
  disbursement_reference?: string;
}

export interface UpdateRepaymentData {
  amount_repaid: number;
}

export const getAll = async (): Promise<CashAdvanceAgreement[]> => {
  const response = await api.get('/CashAdvanceAgreements');
  return response.data;
};

export const getById = async (id: string): Promise<CashAdvanceAgreement> => {
  const response = await api.get(`/CashAdvanceAgreements/${id}`);
  return response.data;
};

export const getByEmployee = async (employeeId: string): Promise<CashAdvanceAgreement[]> => {
  const response = await api.get(`/CashAdvanceAgreements/employee/${employeeId}`);
  return response.data;
};

export const getPendingApproval = async (): Promise<CashAdvanceAgreement[]> => {
  const response = await api.get('/CashAdvanceAgreements/pending-approval');
  return response.data;
};

export const getActive = async (): Promise<CashAdvanceAgreement[]> => {
  const response = await api.get('/CashAdvanceAgreements/active');
  return response.data;
};

export const create = async (data: CreateCashAdvanceAgreementData): Promise<CashAdvanceAgreement> => {
  const response = await api.post('/CashAdvanceAgreements', data);
  return response.data;
};

export const update = async (id: string, data: UpdateCashAdvanceAgreementData): Promise<CashAdvanceAgreement> => {
  const response = await api.put(`/CashAdvanceAgreements/${id}`, data);
  return response.data;
};

export const remove = async (id: string): Promise<void> => {
  await api.delete(`/CashAdvanceAgreements/${id}`);
};

export const submit = async (id: string): Promise<CashAdvanceAgreement> => {
  const response = await api.post(`/CashAdvanceAgreements/${id}/submit`);
  return response.data;
};

export const approve = async (id: string, comments?: string): Promise<CashAdvanceAgreement> => {
  const response = await api.post(`/CashAdvanceAgreements/${id}/approve`, { comments });
  return response.data;
};

export const reject = async (id: string, reason: string): Promise<CashAdvanceAgreement> => {
  const response = await api.post(`/CashAdvanceAgreements/${id}/reject`, { reason });
  return response.data;
};

export const disburse = async (id: string, data: DisburseCashAdvanceData): Promise<CashAdvanceAgreement> => {
  const response = await api.post(`/CashAdvanceAgreements/${id}/disburse`, data);
  return response.data;
};

export const updateRepayment = async (id: string, data: UpdateRepaymentData): Promise<CashAdvanceAgreement> => {
  const response = await api.post(`/CashAdvanceAgreements/${id}/repayment`, data);
  return response.data;
};

export const complete = async (id: string): Promise<CashAdvanceAgreement> => {
  const response = await api.post(`/CashAdvanceAgreements/${id}/complete`);
  return response.data;
};

export const cancel = async (id: string, reason: string): Promise<CashAdvanceAgreement> => {
  const response = await api.post(`/CashAdvanceAgreements/${id}/cancel`, reason);
  return response.data;
};
