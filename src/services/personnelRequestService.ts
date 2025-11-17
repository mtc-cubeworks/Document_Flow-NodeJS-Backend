import api from '../lib/api';
import { PersonnelRequest } from '../types';

export interface CreatePersonnelRequestRequest {
  positionTitle: string;
  numberOfPositions: number;
  employmentType: string;
  salaryRange?: string;
  educationalRequirement: string;
  experienceRequired: string;
  skillsRequired: string[];
  jobPurpose: string;
  keyResponsibilities: string[];
  reportingTo?: string;
  reasonForRequest: string;
  urgency: string;
  expectedStartDate?: string;
  budgetApproved: boolean;
  budgetCode?: string;
  annualCost?: number;
  departmentId: string;
}

export interface UpdatePersonnelRequestRequest {
  positionTitle?: string;
  numberOfPositions?: number;
  employmentType?: string;
  salaryRange?: string;
  educationalRequirement?: string;
  experienceRequired?: string;
  skillsRequired?: string[];
  jobPurpose?: string;
  keyResponsibilities?: string[];
  reportingTo?: string;
  reasonForRequest?: string;
  urgency?: string;
  expectedStartDate?: string;
  budgetApproved?: boolean;
  budgetCode?: string;
  annualCost?: number;
}

export interface ReviewPersonnelRequestRequest {
  comments?: string;
}

export interface ApprovePersonnelRequestRequest {
  comments?: string;
}

export interface RejectPersonnelRequestRequest {
  reason: string;
}

export const personnelRequestService = {
  getAll: async (): Promise<PersonnelRequest[]> => {
    const response = await api.get('/personnelRequests');
    return response.data;
  },

  getById: async (id: string): Promise<PersonnelRequest> => {
    const response = await api.get(`/personnelRequests/${id}`);
    return response.data;
  },

  getByDepartment: async (departmentId: string): Promise<PersonnelRequest[]> => {
    const response = await api.get(`/personnelRequests/department/${departmentId}`);
    return response.data;
  },

  getPendingApproval: async (): Promise<PersonnelRequest[]> => {
    const response = await api.get('/personnelRequests/pending-approval');
    return response.data;
  },

  getPendingHRReview: async (): Promise<PersonnelRequest[]> => {
    const response = await api.get('/personnelRequests/pending-hr-review');
    return response.data;
  },

  create: async (data: CreatePersonnelRequestRequest): Promise<PersonnelRequest> => {
    const response = await api.post('/personnelRequests', data);
    return response.data;
  },

  update: async (id: string, data: UpdatePersonnelRequestRequest): Promise<PersonnelRequest> => {
    const response = await api.put(`/personnelRequests/${id}`, data);
    return response.data;
  },

  delete: async (id: string): Promise<void> => {
    await api.delete(`/personnelRequests/${id}`);
  },

  submit: async (id: string): Promise<PersonnelRequest> => {
    const response = await api.post(`/personnelRequests/${id}/submit`);
    return response.data;
  },

  review: async (id: string, data: ReviewPersonnelRequestRequest): Promise<PersonnelRequest> => {
    const response = await api.post(`/personnelRequests/${id}/review`, data);
    return response.data;
  },

  approve: async (id: string, data: ApprovePersonnelRequestRequest): Promise<PersonnelRequest> => {
    const response = await api.post(`/personnelRequests/${id}/approve`, data);
    return response.data;
  },

  reject: async (id: string, data: RejectPersonnelRequestRequest): Promise<PersonnelRequest> => {
    const response = await api.post(`/personnelRequests/${id}/reject`, data);
    return response.data;
  },

  markAsRecruiting: async (id: string): Promise<PersonnelRequest> => {
    const response = await api.post(`/personnelRequests/${id}/recruiting`);
    return response.data;
  },

  markAsFilled: async (id: string): Promise<PersonnelRequest> => {
    const response = await api.post(`/personnelRequests/${id}/filled`);
    return response.data;
  },
};
