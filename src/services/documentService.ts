import api from '../lib/api';
import { Document, DocumentType } from '../types';

export interface UploadDocumentRequest {
  documentType: DocumentType;
  rfpId?: string;
}

export async function uploadDocument(
  file: File,
  request: UploadDocumentRequest
): Promise<Document> {
  const formData = new FormData();
  formData.append('file', file);
  formData.append('documentType', request.documentType);
  if (request.rfpId) {
    formData.append('rfpId', request.rfpId);
  }

  const response = await api.post('/documents/upload', formData, {
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  });
  return response.data;
}

export async function downloadDocument(id: string): Promise<Blob> {
  const response = await api.get(`/documents/${id}`, {
    responseType: 'blob',
  });
  return response.data;
}

export async function getDocumentsByEntity(
  entityType: string,
  entityId: string
): Promise<Document[]> {
  const response = await api.get(`/documents/${entityType}/${entityId}`);
  return response.data;
}

export async function getDocumentById(id: string): Promise<Document> {
  const response = await api.get(`/documents/details/${id}`);
  return response.data;
}

export async function deleteDocument(id: string): Promise<void> {
  await api.delete(`/documents/${id}`);
}
