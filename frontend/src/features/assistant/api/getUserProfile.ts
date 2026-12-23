import type { UserFinancialProfileDto } from '@meezan/core/types/UserFinancialProfileDto';
import { apiClient } from '@/lib/apiClient';

export async function getUserProfile(): Promise<UserFinancialProfileDto> {
  return apiClient.request<UserFinancialProfileDto>('/api/me/profile', {
    auth: true,
  });
}
