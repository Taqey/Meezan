import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import { apiClient } from '@/lib/apiClient';

export async function getStockDetail(
  ticker: string,
  signal?: AbortSignal
): Promise<StockDetailDto> {
  return apiClient.request<StockDetailDto>(
    `/api/v1/market/stocks/${encodeURIComponent(ticker)}`,
    { signal }
  );
}
