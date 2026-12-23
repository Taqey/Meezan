import type { PaginatedOrList } from '@/core/api/PaginatedOrList';
import type { PaginationDto } from '@/core/api/PaginationDto';
import { unwrapPagination } from '@/core/api/unwrapPagination';
import type { FundRecommendationDto } from '@/core/types/FundRecommendationDto';
import type { RecommendFundsRequest } from '@/core/types/RecommendFundsRequest';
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
