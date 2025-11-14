import api from '../lib/api';
import { Department } from '../types';

export async function getDepartments(): Promise<Department[]> {
  const response = await api.get('/departments');
  return response.data;
}

export async function getDepartmentById(id: string): Promise<Department> {
  const response = await api.get(`/departments/${id}`);
  return response.data;
}
