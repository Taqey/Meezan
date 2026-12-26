import type { GoldDto } from '@meezan/core/contracts/market/GoldDto';
import { apiClient } from '@/lib/apiClient';

export async function getGold(signal?: AbortSignal): Promise<GoldDto> {
  return apiClient.request<GoldDto>('/api/v1/market/gold', { signal });
}
