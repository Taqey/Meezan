import { useQuery } from '@tanstack/react-query';
import { useCategories } from '@/lib/expenses/useCategories';
import { keys } from '@/lib/queries/keys';
import { expensesApi } from '../api/expensesApi';

export interface UsualItem {
  categoryId: number;
  name: string;
  averageAmount?: number;
}

const SHOWN = 5;

/** What this person records most, in order, with the average they pay. Empty until they have habits of their own: nothing is suggested from other people. */
export function useUsual(selected?: number): UsualItem[] {
  const { byId } = useCategories();
  const query = useQuery({ queryKey: keys.usual, queryFn: ({ signal }) => expensesApi.usual(signal) });
  const own: UsualItem[] = (query.data ?? []).map((x) => ({ categoryId: x.categoryId, averageAmount: x.averageAmount, name: byId(x.categoryId)?.name ?? '' }));
  const chosen = selected === undefined ? undefined : byId(selected);
  return chosen && !own.some((x) => x.categoryId === chosen.id) ? [{ categoryId: chosen.id, name: chosen.name }, ...own.slice(0, SHOWN - 1)] : own;
}
