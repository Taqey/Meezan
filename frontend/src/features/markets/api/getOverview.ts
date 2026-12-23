import type { PublicOverviewDto } from '@meezan/core/types/PublicOverviewDto';
import { apiClient } from '@/lib/apiClient';

export async function getOverview(): Promise<PublicOverviewDto> {
  return apiClient.request<PublicOverviewDto>('/api/public/overview');
}
