import api from '../lib/api';

export interface DashboardStats {
  requisitions: number;
  payments: number;
  checks: number;
  pending: number;
}

export async function getDashboardStats(): Promise<DashboardStats> {
  const response = await api.get('/dashboard/stats');
  return response.data;
}
