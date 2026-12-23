import type { Day } from '../../contracts/common/Day';
import { dayInMonth } from './dayInMonth';
import { toDate } from './toDate';

/** The first date on this day of the month, not before the limit. */
export function nextDayOfMonth(limit: Day, dayOfMonth: number): Day {
  const date = toDate(limit);
  const thisMonth = dayInMonth(date.getUTCFullYear(), date.getUTCMonth(), dayOfMonth);
  return thisMonth >= limit ? thisMonth : dayInMonth(date.getUTCFullYear(), date.getUTCMonth() + 1, dayOfMonth);
}
