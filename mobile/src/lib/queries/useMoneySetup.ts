import type { MoneySetupDto } from '@meezan/core/contracts/money/MoneySetupDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

export function useMoneySetup() {
  return useQuery({ queryKey: keys.setup, queryFn: ({ signal }) => api.get<MoneySetupDto>('/money/setup', { signal }) });
}
