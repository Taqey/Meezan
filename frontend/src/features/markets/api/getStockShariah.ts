import type { ShariahReportDto } from '@meezan/core/contracts/market/ShariahReportDto';
import { apiClient } from '@/lib/apiClient';

export async function getStockShariah(
  ticker: string,
  signal?: AbortSignal
): Promise<ShariahReportDto> {
  return apiClient.request<ShariahReportDto>(
    `/api/v1/market/stocks/${encodeURIComponent(ticker)}/shariah`,
    { signal }
  );
}
