import type { PaginatedOrList } from '@meezan/core/api/PaginatedOrList';
import type { PaginationDto } from '@meezan/core/api/PaginationDto';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';
import type { StockListItemDto } from '@meezan/core/types/StockListItemDto';
import { apiClient } from '@/lib/apiClient';

export async function getStocks(): Promise<PaginationDto<StockListItemDto>> {
  const payload = await apiClient.request<PaginatedOrList<StockListItemDto>>('/api/stocks');
  return unwrapPagination(payload);
}
