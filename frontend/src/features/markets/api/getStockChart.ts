import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import { apiClient } from '@/lib/apiClient';
import { buildQueryString } from './buildQueryString';

export async function getStockChart(
  ticker: string,
  range: ChartRange,
  signal?: AbortSignal
): Promise<ChartDto> {
  const qs = buildQueryString({ range });
  return apiClient.request<ChartDto>(
    `/api/v1/market/stocks/${encodeURIComponent(ticker)}/chart${qs}`,
    { signal }
  );
}
