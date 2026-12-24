import type { CommitmentDto } from '@meezan/core/contracts/money/CommitmentDto';
import type { Day } from '@meezan/core/contracts/common/Day';
import { addDays } from '@meezan/core/money/dates/addDays';
import { cairoToday } from '@/lib/dates/cairoToday';

export interface Reminder {
  id: string;
  on: Day;
  commitment: CommitmentDto;
}

const BEFORE = 2;

/** What this phone should remind of: payments, two days ahead. */
export function remindersFor(items: readonly CommitmentDto[]): Reminder[] {
  const today = cairoToday();
  return items.filter((x) => x.dueDayKnown && x.paymentsLeft !== 0).map((x) => ({ id: `due-${x.id}`, on: addDays(x.nextDue, -BEFORE), commitment: x })).filter((x) => x.on > today);
}
