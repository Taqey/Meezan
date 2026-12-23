import type { PaginatedOrList } from '@/core/api/PaginatedOrList';
import { unwrapPagination } from '@/core/api/unwrapPagination';
import type { IndexSummaryDto } from '@/core/types/IndexSummaryDto';
import { apiClient } from '@/lib/apiClient';

export async function getIndices(): Promise<IndexSummaryDto[]> {
  const payload = await apiClient.request<PaginatedOrList<IndexSummaryDto>>('/api/indices');
  return unwrapPagination(payload).items;
}
