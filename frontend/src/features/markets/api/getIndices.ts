import type { IndexRowDto } from '@meezan/core/contracts/market/IndexRowDto';
import { apiClient } from '@/lib/apiClient';

export async function getIndices(signal?: AbortSignal): Promise<IndexRowDto[]> {
  return apiClient.request<IndexRowDto[]>('/api/v1/market/indices', { signal });
}
