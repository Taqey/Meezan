import type { AuthUser } from '@/core/api/AuthUser';
import { apiClient } from '@/lib/apiClient';

export async function getCurrentUser(): Promise<AuthUser> {
  return apiClient.request<AuthUser>('/api/auth/me', { auth: true });
}
