import { apiClient } from '@/lib/apiClient';

export async function getStockMarketData<T = unknown>(ticker: string): Promise<T> {
  return apiClient.request<T>(`/api/stocks/${encodeURIComponent(ticker)}/market-data`);
}
