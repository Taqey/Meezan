import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import { apiClient } from '@/lib/apiClient';

export async function getFundDetail(
  code: string,
  signal?: AbortSignal
): Promise<FundDetailDto> {
  return apiClient.request<FundDetailDto>(
    `/api/v1/market/funds/${encodeURIComponent(code)}`,
    { signal }
  );
}
