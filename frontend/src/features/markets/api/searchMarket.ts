import type { SearchDto } from '@meezan/core/contracts/market/SearchDto';
import { apiClient } from '@/lib/apiClient';
import { buildQueryString } from './buildQueryString';

export async function searchMarket(
  q: string,
  signal?: AbortSignal
): Promise<SearchDto> {
  const qs = buildQueryString({ q });
  return apiClient.request<SearchDto>(`/api/v1/market/search${qs}`, { signal });
}
