import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import type { FeedItem } from '@/components/money/ExpenseFeed';
import { useCategories } from '@/lib/expenses/useCategories';
import { useOutbox } from '@/lib/offline/outboxStore';

const SHOWN = 3;

/** The server's numbers with the expenses that are still on the phone already taken off. */
export function useHomeNumbers(home: HomeDto) {
  const waiting = useOutbox((s) => s.waiting);
  const { byId } = useCategories();
  const now = waiting.filter((x) => x.on >= home.period.start);
  const essentials = now.filter((x) => byId(x.categoryId)?.isEssential).reduce((sum, x) => sum + x.amount, 0);
  const extras = now.reduce((sum, x) => sum + x.amount, 0) - essentials;
  const recent: FeedItem[] = [...waiting, ...home.recentExpenses.filter((x) => !waiting.some((w) => w.clientId === x.clientId))].sort((a, b) => b.on.localeCompare(a.on));
  return {
    inHand: home.inHand - essentials - extras,
    essentialsSpent: home.limits.essentialsSpent + essentials,
    extrasSpent: home.limits.extrasSpent + extras,
    recent: recent.slice(0, SHOWN),
  };
}
