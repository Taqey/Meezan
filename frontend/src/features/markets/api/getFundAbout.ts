import type { FundAboutDto } from '@meezan/core/contracts/market/FundAboutDto';
import { apiClient } from '@/lib/apiClient';

export async function getFundAbout(
  code: string,
  signal?: AbortSignal
): Promise<FundAboutDto> {
  return apiClient.request<FundAboutDto>(
    `/api/v1/market/funds/${encodeURIComponent(code)}/about`,
    { signal }
  );
}
