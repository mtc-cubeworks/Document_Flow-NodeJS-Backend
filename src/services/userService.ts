import api from '../lib/api';
import { User, UserRole } from '../types';

export interface CreateUserRequest {
  email: string;
  employeeId: string;
  firstName: string;
  lastName: string;
  position: string;
  role: UserRole;
  departmentId?: string;
  password?: string;
}

export interface UpdateUserRequest {
  email?: string;
  employeeId?: string;
  firstName?: string;
  lastName?: string;
  position?: string;
  role?: UserRole | number; // Accept both string and number for enum
  departmentId?: string;
  isActive?: boolean;
}

export interface ChangePasswordRequest {
  newPassword: string;
  requirePasswordChange?: boolean;
}

export interface ResetPasswordResponse {
  temporaryPassword: string;
  message: string;
}

export const userService = {
  /**
   * Get all users with optional filtering
   */
  async getUsers(role?: UserRole, isActive?: boolean): Promise<User[]> {
    const params = new URLSearchParams();
    if (role) params.append('role', role);
    if (isActive !== undefined) params.append('isActive', isActive.toString());
    
    const response = await api.get<User[]>(`/users?${params.toString()}`);
    return response.data;
  },

  /**
   * Get user by ID
   */
  async getUserById(id: string): Promise<User> {
    const response = await api.get<User>(`/users/${id}`);
    return response.data;
  },

  /**
   * Create a new user
   */
  async createUser(request: CreateUserRequest): Promise<User> {
    const response = await api.post<User>('/users', request);
    return response.data;
  },

  /**
   * Update an existing user
   */
  async updateUser(id: string, request: UpdateUserRequest): Promise<User> {
    const response = await api.put<User>(`/users/${id}`, request);
    return response.data;
  },

  /**
   * Deactivate a user (soft delete)
   */
  async deactivateUser(id: string): Promise<boolean> {
    const response = await api.delete<boolean>(`/users/${id}`);
    return response.data;
  },

  /**
   * Reactivate a deactivated user
   */
  async reactivateUser(id: string): Promise<User> {
    const response = await api.put<User>(`/users/${id}/reactivate`, {});
    return response.data;
  },

  /**
   * Change user password (admin function)
   */
  async changePassword(id: string, request: ChangePasswordRequest): Promise<boolean> {
    const response = await api.put<boolean>(`/users/${id}/change-password`, request);
    return response.data;
  },

  /**
   * Reset user password and get temporary password
   */
  async resetPassword(id: string): Promise<ResetPasswordResponse> {
    const response = await api.post<ResetPasswordResponse>(`/users/${id}/reset-password`, {});
    return response.data;
  },
};
