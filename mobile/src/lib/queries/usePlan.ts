import type { InvestmentPlanDto } from '@meezan/core/contracts/assistant/InvestmentPlanDto';
import { useQuery } from '@tanstack/react-query';
import { ApiError } from '@/lib/api/ApiError';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

/** Shared read of the saved investment plan. Answers 404 until the assessment is complete. */
export function usePlan() {
  return useQuery({
    queryKey: keys.plan,
    retry: (n, e) => n < 1 && !(e instanceof ApiError && e.status === 404),
    queryFn: ({ signal }) => api.get<InvestmentPlanDto>('/assistant/plan', { signal }),
  });
}
