import type { SavingsDto } from '@meezan/core/contracts/money/SavingsDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

export function useSavings(enabled = true) {
  return useQuery({ queryKey: keys.savings, enabled, queryFn: ({ signal }) => api.get<SavingsDto[]>('/money/savings', { signal }) });
}
