import type { UserFinancialProfileDto } from '@meezan/core/types/UserFinancialProfileDto';
import { apiClient } from '@/lib/apiClient';

export async function updateUserProfile(
  profile: UserFinancialProfileDto
): Promise<UserFinancialProfileDto> {
  return apiClient.request<UserFinancialProfileDto>('/api/me/profile', {
    method: 'PUT',
    auth: true,
    body: JSON.stringify(profile),
  });
}
