import type { Day } from '../contracts/common/Day';
import type { ResolvedPeriod } from './ResolvedPeriod';
import type { ResolvePeriodInput } from './ResolvePeriodInput';
import { addMonths } from './dates/addMonths';
import { daysBetween } from './dates/daysBetween';
import { monthsBetween } from './dates/monthsBetween';

/** The user's month runs from one income to the next, whenever it comes. No payday is asked for or guessed. */
export function resolvePeriod({ today, setupDay, incomeKinds, lastStart }: ResolvePeriodInput): ResolvedPeriod {
  const from = (start: Day, startedBy: 'calendar' | 'payment', isFirst: boolean): ResolvedPeriod => {
    const end = addMonths(start, 1);
    return { start, expectedEnd: end, daysLeft: Math.max(0, daysBetween(today, end)), startedBy, isFirst };
  };
  if (lastStart) return from(lastStart.on, 'payment', false);
  if (!incomeKinds.length || incomeKinds.some((kind) => kind !== 'daily')) return from(setupDay, 'calendar', true);
  return from(`${today.slice(0, 7)}-01`, 'calendar', monthsBetween(setupDay, today) === 0);
}
