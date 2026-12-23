import type { PaginatedOrList } from '@/core/api/PaginatedOrList';
import type { PaginationDto } from '@/core/api/PaginationDto';
import { unwrapPagination } from '@/core/api/unwrapPagination';
import type { FundListItemDto } from '@/core/types/FundListItemDto';
import { apiClient } from '@/lib/apiClient';

export async function getFunds(): Promise<PaginationDto<FundListItemDto>> {
  const payload = await apiClient.request<PaginatedOrList<FundListItemDto>>('/api/funds');
  return unwrapPagination(payload);
}
