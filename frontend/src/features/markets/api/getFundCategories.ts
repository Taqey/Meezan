import type { FundCategoryDto } from '@meezan/core/contracts/market/FundCategoryDto';
import { apiClient } from '@/lib/apiClient';

export async function getFundCategories(signal?: AbortSignal): Promise<FundCategoryDto[]> {
  return apiClient.request<FundCategoryDto[]>('/api/v1/market/funds/categories', { signal });
}
