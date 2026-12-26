import type { PageDto } from '@meezan/core/contracts/common/PageDto';
import type { FundQuery } from '@meezan/core/contracts/market/FundQuery';
import type { FundRowDto } from '@meezan/core/contracts/market/FundRowDto';
import { apiClient } from '@/lib/apiClient';
import { buildQueryString } from './buildQueryString';

export async function getFunds(
  query: FundQuery = {},
  signal?: AbortSignal
): Promise<PageDto<FundRowDto>> {
  const qs = buildQueryString({
    category: query.category,
    shariah: query.shariah,
    q: query.q,
    sort: query.sort,
    page: query.page,
    pageSize: query.pageSize,
  });
  return apiClient.request<PageDto<FundRowDto>>(`/api/v1/market/funds${qs}`, { signal });
}
