import type { PaginatedOrList } from '@meezan/core/api/PaginatedOrList';
import type { PaginationDto } from '@meezan/core/api/PaginationDto';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';
import type { UserPortfolioHoldingDto } from '@meezan/core/types/UserPortfolioHoldingDto';
import { apiClient } from '@/lib/apiClient';

export async function getHoldings(): Promise<PaginationDto<UserPortfolioHoldingDto>> {
  const payload = await apiClient.request<PaginatedOrList<UserPortfolioHoldingDto>>(
    '/api/me/holdings',
    { auth: true }
  );
  return unwrapPagination(payload);
}
