import api from '../lib/api';

export interface BankAccount {
  id: string;
  account_number: string;
  account_name: string;
  bank_name: string;
  branch?: string;
  is_active: boolean;
  created_at: string;
  updated_at: string;
}

export async function getBankAccounts(): Promise<BankAccount[]> {
  const response = await api.get('/bank-accounts');
  return response.data;
}

export async function getBankAccountById(id: string): Promise<BankAccount> {
  const response = await api.get(`/bank-accounts/${id}`);
  return response.data;
}
