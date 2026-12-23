import type { AccountDto } from '@meezan/core/contracts/account/AccountDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

export function useAccount() {
  return useQuery({ queryKey: keys.account, queryFn: ({ signal }) => api.get<AccountDto>('/me', { signal }) });
}
