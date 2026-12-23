import type { PaginatedOrList } from '@/core/api/PaginatedOrList';
import type { PaginationDto } from '@/core/api/PaginationDto';
import { unwrapPagination } from '@/core/api/unwrapPagination';
import type { UserPortfolioHoldingDto } from '@/core/types/UserPortfolioHoldingDto';
import { apiClient } from '@/lib/apiClient';

export async function getHoldings(): Promise<PaginationDto<UserPortfolioHoldingDto>> {
  const payload = await apiClient.request<PaginatedOrList<UserPortfolioHoldingDto>>(
    '/api/me/holdings',
    { auth: true }
  );
  return unwrapPagination(payload);
}
