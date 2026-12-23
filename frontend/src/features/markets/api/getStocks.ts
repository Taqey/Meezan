import type { PaginatedOrList } from '@/core/api/PaginatedOrList';
import type { PaginationDto } from '@/core/api/PaginationDto';
import { unwrapPagination } from '@/core/api/unwrapPagination';
import type { StockListItemDto } from '@/core/types/StockListItemDto';
import { apiClient } from '@/lib/apiClient';

export async function getStocks(): Promise<PaginationDto<StockListItemDto>> {
  const payload = await apiClient.request<PaginatedOrList<StockListItemDto>>('/api/stocks');
  return unwrapPagination(payload);
}
