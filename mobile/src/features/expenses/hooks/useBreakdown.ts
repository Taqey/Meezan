import type { StatsUnit } from '@meezan/core/contracts/money/StatsUnit';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { keys } from '@/lib/queries/keys';
import { expensesApi } from '../api/expensesApi';

export function useBreakdown(unit: StatsUnit, key: string | undefined, parentId?: number, enabled = true) {
  return useQuery({ queryKey: [...keys.stats, 'breakdown', unit, key, parentId], enabled: enabled && key !== undefined, placeholderData: keepPreviousData, queryFn: ({ signal }) => expensesApi.breakdown({ unit, key: key ?? '', parentId }, signal) });
}
