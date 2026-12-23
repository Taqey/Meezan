import { apiClient } from '@/lib/apiClient';

export interface LoginPayload {
  email: string;
  password: string;
}

export async function login<T = unknown>(payload: LoginPayload): Promise<T> {
  return apiClient.request<T>('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify(payload),
  });
}
