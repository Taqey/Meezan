import type { PaginatedOrList } from '@meezan/core/api/PaginatedOrList';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';
import type { IndexSummaryDto } from '@meezan/core/types/IndexSummaryDto';
import { apiClient } from '@/lib/apiClient';

export async function getIndices(): Promise<IndexSummaryDto[]> {
  const payload = await apiClient.request<PaginatedOrList<IndexSummaryDto>>('/api/indices');
  return unwrapPagination(payload).items;
}
