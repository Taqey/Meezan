import type { AssumptionsDto } from '@meezan/core/contracts/assistant/AssumptionsDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

export function useAssumptions() {
  return useQuery({ queryKey: keys.assumptions, staleTime: 6 * 60 * 60_000, queryFn: ({ signal }) => api.get<AssumptionsDto>('/assumptions', { signal }) });
}
