import { useInfiniteQuery } from '@tanstack/react-query';
import type { FeedItem } from '@/components/money/ExpenseFeed';
import { useOutbox } from '@/lib/offline/outboxStore';
import { keys } from '@/lib/queries/keys';
import { expensesApi } from '../api/expensesApi';

const PAGE = 40;

/** All expenses grouped by day, newest first, with the ones still on the phone in their place. */
export function useExpensePages(categoryId?: number) {
  const waiting = useOutbox((s) => s.waiting);
  const query = useInfiniteQuery({
    queryKey: [...keys.expenses, categoryId], initialPageParam: 1,
    queryFn: ({ pageParam, signal }) => expensesApi.list({ categoryId, page: pageParam, pageSize: PAGE }, signal),
    getNextPageParam: (last) => (last.page * last.pageSize < last.totalItems ? last.page + 1 : undefined),
  });
  const sent = query.data?.pages.flatMap((p) => p.items) ?? [];
  const local = waiting.filter((x) => (categoryId === undefined || x.categoryId === categoryId) && !sent.some((s) => s.clientId === x.clientId));
  const days = new Map<string, FeedItem[]>();
  [...local, ...sent].sort((a, b) => b.on.localeCompare(a.on)).forEach((x) => days.set(x.on, [...(days.get(x.on) ?? []), x]));
  return { query, days: [...days].map(([day, items]) => ({ day, items, total: items.reduce((sum, x) => sum + x.amount, 0) })) };
}
