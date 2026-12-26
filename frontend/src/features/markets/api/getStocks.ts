import type { PageDto } from '@meezan/core/contracts/common/PageDto';
import type { StockQuery } from '@meezan/core/contracts/market/StockQuery';
import type { StockRowDto } from '@meezan/core/contracts/market/StockRowDto';
import { apiClient } from '@/lib/apiClient';
import { buildQueryString } from './buildQueryString';

export async function getStocks(
  query: StockQuery = {},
  signal?: AbortSignal
): Promise<PageDto<StockRowDto>> {
  const qs = buildQueryString({
    q: query.q,
    shariah: query.shariah,
    sectorId: query.sectorId,
    index: query.index,
    size: query.size,
    fair: query.fair,
    profit: query.profit,
    sort: query.sort,
    page: query.page,
    pageSize: query.pageSize,
  });
  return apiClient.request<PageDto<StockRowDto>>(`/api/v1/market/stocks${qs}`, { signal });
}
