import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

export function useHome() {
  return useQuery({ queryKey: keys.home, queryFn: ({ signal }) => api.get<HomeDto>('/home', { signal }) });
}
