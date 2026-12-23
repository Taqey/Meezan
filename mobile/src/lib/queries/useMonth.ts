import type { MonthSummaryDto } from '@meezan/core/contracts/money/MonthSummaryDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

export function useMonth(enabled = true) {
  return useQuery({ queryKey: keys.month, enabled, queryFn: ({ signal }) => api.get<MonthSummaryDto>('/money/month', { signal }) });
}
