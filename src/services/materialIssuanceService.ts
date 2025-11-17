import api from '../lib/api';
import { MaterialIssuanceSlip } from '../types';

export interface CreateMaterialItemRequest {
  description: string;
  uom: string;
  requiredQuantity: number;
  remarks?: string;
}

export interface CreateMaterialIssuanceRequest {
  chargedTo: string;
  projectNumber: string;
  date: string;
  departmentId: string;
  remarks?: string;
  items: CreateMaterialItemRequest[];
}

export interface ApproveMaterialIssuanceRequest {
  comments?: string;
}

export interface RejectMaterialIssuanceRequest {
  reason: string;
}

export interface IssueMaterialItemRequest {
  itemId: string;
  issuedQuantity: number;
}

export interface IssueMaterialRequest {
  items: IssueMaterialItemRequest[];
}

export const materialIssuanceService = {
  // Get all material issuance slips
  async getAll(): Promise<MaterialIssuanceSlip[]> {
    const response = await api.get('/materialIssuance');
    return response.data;
  },

  // Get material issuance slip by ID
  async getById(id: string): Promise<MaterialIssuanceSlip> {
    const response = await api.get(`/materialIssuance/${id}`);
    return response.data;
  },

  // Get material issuance slips by department
  async getByDepartment(departmentId: string): Promise<MaterialIssuanceSlip[]> {
    const response = await api.get(`/materialIssuance/department/${departmentId}`);
    return response.data;
  },

  // Get pending material issuance slips
  async getPending(): Promise<MaterialIssuanceSlip[]> {
    const response = await api.get('/materialIssuance/pending');
    return response.data;
  },

  // Create new material issuance slip
  async create(data: CreateMaterialIssuanceRequest): Promise<MaterialIssuanceSlip> {
    const response = await api.post('/materialIssuance', data);
    return response.data;
  },

  // Approve material issuance slip
  async approve(id: string, data: ApproveMaterialIssuanceRequest): Promise<MaterialIssuanceSlip> {
    const response = await api.post(`/materialIssuance/${id}/approve`, data);
    return response.data;
  },

  // Reject material issuance slip
  async reject(id: string, data: RejectMaterialIssuanceRequest): Promise<MaterialIssuanceSlip> {
    const response = await api.post(`/materialIssuance/${id}/reject`, data);
    return response.data;
  },

  // Issue materials
  async issue(id: string, data: IssueMaterialRequest): Promise<MaterialIssuanceSlip> {
    const response = await api.post(`/materialIssuance/${id}/issue`, data);
    return response.data;
  },
};
