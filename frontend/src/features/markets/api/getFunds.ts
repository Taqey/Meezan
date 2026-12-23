import type { PaginatedOrList } from '@meezan/core/api/PaginatedOrList';
import type { PaginationDto } from '@meezan/core/api/PaginationDto';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';
import type { FundListItemDto } from '@meezan/core/types/FundListItemDto';
import { apiClient } from '@/lib/apiClient';

export async function getFunds(): Promise<PaginationDto<FundListItemDto>> {
  const payload = await apiClient.request<PaginatedOrList<FundListItemDto>>('/api/funds');
  return unwrapPagination(payload);
}
