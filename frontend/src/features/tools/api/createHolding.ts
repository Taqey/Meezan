import type { UserPortfolioHoldingDto } from '@meezan/core/types/UserPortfolioHoldingDto';
import { apiClient } from '@/lib/apiClient';

export type CreateHoldingPayload = Omit<UserPortfolioHoldingDto, 'id'>;

export async function createHolding(
  payload: CreateHoldingPayload
): Promise<UserPortfolioHoldingDto> {
  return apiClient.request<UserPortfolioHoldingDto>('/api/me/holdings', {
    method: 'POST',
    auth: true,
    body: JSON.stringify(payload),
  });
}
