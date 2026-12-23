import type { PaginatedOrList } from '@meezan/core/api/PaginatedOrList';
import type { PaginationDto } from '@meezan/core/api/PaginationDto';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';
import type { FundRecommendationDto } from '@meezan/core/types/FundRecommendationDto';
import type { RecommendFundsRequest } from '@meezan/core/types/RecommendFundsRequest';
import { apiClient } from '@/lib/apiClient';

export async function recommendFunds(
  request: RecommendFundsRequest
): Promise<PaginationDto<FundRecommendationDto>> {
  const payload = await apiClient.request<PaginatedOrList<FundRecommendationDto>>(
    '/api/public/assistant/recommend-funds',
    {
      method: 'POST',
      body: JSON.stringify(request),
    }
  );
  return unwrapPagination(payload);
}
