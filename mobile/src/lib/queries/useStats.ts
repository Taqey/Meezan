import type { StatsDto } from '@meezan/core/contracts/money/StatsDto';
import type { StatsUnit } from '@meezan/core/contracts/money/StatsUnit';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

export function useStats(unit: StatsUnit) {
  return useQuery({ queryKey: [...keys.stats, unit], queryFn: ({ signal }) => api.get<StatsDto>('/money/stats', { query: { unit }, signal }) });
}
