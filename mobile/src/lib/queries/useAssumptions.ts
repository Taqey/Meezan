import type { AssumptionsDto } from '@meezan/core/contracts/assistant/AssumptionsDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

/** A server from before the constants of the tools sends no rates; the tools then ask for them. */
type Answer = Omit<AssumptionsDto, 'rates'> & Partial<Pick<AssumptionsDto, 'rates'>>;

/** The gold price in it changes a few times a day. */
export function useAssumptions() {
  return useQuery({ queryKey: keys.assumptions, staleTime: 30 * 60_000, queryFn: async ({ signal }): Promise<AssumptionsDto> => { const { rates, ...rest } = await api.get<Answer>('/assumptions', { signal }); return { ...rest, rates: rates ?? {} }; } });
}
