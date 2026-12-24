import type { CommitmentDto } from '@meezan/core/contracts/money/CommitmentDto';
import type { Day } from '@meezan/core/contracts/common/Day';
import { addDays } from '@meezan/core/money/dates/addDays';
import { cairoToday } from '@/lib/dates/cairoToday';

export interface Reminder {
  id: string;
  on: Day;
  kind: 'due' | 'payday';
  commitment?: CommitmentDto;
}

const BEFORE = 2;

/** What this phone should remind of: payments two days ahead, and the day the salary is expected. */
export function remindersFor(items: readonly CommitmentDto[], choices: { due: boolean; payday: boolean }, nextPayday?: Day): Reminder[] {
  const today = cairoToday();
  const due = choices.due ? items.filter((x) => x.dueDayKnown && x.paymentsLeft !== 0).map((x): Reminder => ({ id: `due-${x.id}`, on: addDays(x.nextDue, -BEFORE), kind: 'due', commitment: x })) : [];
  const payday: Reminder[] = choices.payday && nextPayday ? [{ id: 'payday', on: nextPayday, kind: 'payday' }] : [];
  return [...due, ...payday].filter((x) => x.on > today);
}
