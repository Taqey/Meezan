import type { OptimizeBody } from '@meezan/core/contracts/market/OptimizeBody';
import type { OptimizeDto } from '@meezan/core/contracts/market/OptimizeDto';
import { api } from '@/lib/apiClient';

export const portfolioApi = {
  optimize: (body: OptimizeBody) => api.post<OptimizeDto>('/portfolio/optimize', body),
};
