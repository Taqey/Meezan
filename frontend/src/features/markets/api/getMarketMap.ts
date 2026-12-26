import type { MapTileDto } from '@meezan/core/contracts/market/MapTileDto';
import { apiClient } from '@/lib/apiClient';
import { buildQueryString } from './buildQueryString';

export async function getMarketMap(
  of: string = 'sectors',
  signal?: AbortSignal
): Promise<MapTileDto[]> {
  const qs = buildQueryString({ of });
  return apiClient.request<MapTileDto[]>(`/api/v1/market/map${qs}`, { signal });
}
