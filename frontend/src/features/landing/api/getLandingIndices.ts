import type { IndexRowDto } from '@meezan/core/contracts/market/IndexRowDto';
import { apiClient } from '@/lib/apiClient';

export async function getLandingIndices(): Promise<IndexRowDto[]> {
  return apiClient.request<IndexRowDto[]>('/api/v1/market/indices');
}
