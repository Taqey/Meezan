import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import type { MoneyDivisionDto } from '@meezan/core/contracts/money/MoneyDivisionDto';
import { divideMoney } from '@meezan/core/money/divideMoney';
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
  const inHand = home.inHand - essentials - extras;
  const due = home.division?.emergency?.amount ?? 0;
  const { emergency, left, toCover } = divideMoney({ income: home.limits.income, inHand, reserved: home.division?.reserved ?? 0, emergencyDue: due, notIncome: 0 });
  const part = home.division?.emergency;
  const division: MoneyDivisionDto | undefined = home.division && { ...home.division, left, toCover: undefined, emergency: part && { ...part, amount: emergency, facts: emergency < due && !part.facts.includes('spent') ? [...part.facts, 'spent'] : part.facts } };
  return {
    inHand,
    division,
    toCover,
    essentialsSpent: home.limits.essentialsSpent + essentials,
    extrasSpent: home.limits.extrasSpent + extras,
    recent: recent.slice(0, SHOWN),
  };
}
