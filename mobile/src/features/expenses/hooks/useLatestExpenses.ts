import type { FeedItem } from '@/components/money/ExpenseFeed';
import { useOutbox } from '@/lib/offline/outboxStore';
import { useHome } from '@/lib/queries/useHome';

const SHOWN = 3;

export function useLatestExpenses(): FeedItem[] {
  const waiting = useOutbox((s) => s.waiting);
  const recent = useHome().data?.recentExpenses ?? [];
  return [...waiting, ...recent.filter((x) => !waiting.some((w) => w.clientId === x.clientId))].sort((a, b) => b.on.localeCompare(a.on)).slice(0, SHOWN);
}
