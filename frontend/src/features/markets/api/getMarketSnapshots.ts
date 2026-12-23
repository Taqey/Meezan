import { apiClient } from '@/lib/apiClient';

export async function getMarketSnapshots<T = unknown>(): Promise<T> {
  return apiClient.request<T>('/api/market-snapshots');
}
