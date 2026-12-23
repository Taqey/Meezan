import { useQuery } from '@tanstack/react-query';
import { useCategories } from '@/lib/expenses/useCategories';
import { keys } from '@/lib/queries/keys';
import { expensesApi } from '../api/expensesApi';

export interface UsualItem {
  categoryId: number;
  name: string;
  lastAmount?: number;
}

/** What most people buy, until this person has habits of their own. */
const COMMON = ['coffee', 'supermarket', 'fuel', 'eating-out', 'public'];
const SHOWN = 5;

/** The most used subtypes with the last amount paid, so a repeat takes two taps. */
export function useUsual(selected?: number): UsualItem[] {
  const { all, byId } = useCategories();
  const query = useQuery({ queryKey: keys.usual, queryFn: ({ signal }) => expensesApi.usual(signal) });
  const own: UsualItem[] = (query.data ?? []).map((x) => ({ categoryId: x.categoryId, lastAmount: x.lastAmount, name: byId(x.categoryId)?.name ?? '' }));
  const common = all.filter((x) => COMMON.includes(x.slug) && !own.some((o) => o.categoryId === x.id)).sort((a, b) => COMMON.indexOf(a.slug) - COMMON.indexOf(b.slug)).map((x) => ({ categoryId: x.id, name: x.name }));
  const list = [...own, ...common].slice(0, SHOWN);
  const chosen = selected === undefined ? undefined : byId(selected);
  return chosen && !list.some((x) => x.categoryId === chosen.id) ? [{ categoryId: chosen.id, name: chosen.name }, ...list.slice(0, SHOWN - 1)] : list;
}
