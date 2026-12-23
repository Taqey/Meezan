import { apiClient } from '@/lib/apiClient';

export interface RegisterPayload {
  fullName: string;
  email: string;
  password: string;
}

export async function register<T = unknown>(payload: RegisterPayload): Promise<T> {
  return apiClient.request<T>('/api/auth/register', {
    method: 'POST',
    body: JSON.stringify(payload),
  });
}
