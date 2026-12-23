import type { Day } from '../../contracts/common/Day';
import { toDay } from './toDay';

/** month counts from January and may be outside 0 to 11. Days 29 to 31 fall on the last day of shorter months. */
export function dayInMonth(year: number, month: number, dayOfMonth: number): Day {
  const lastDay = new Date(Date.UTC(year, month + 1, 0)).getUTCDate();
  return toDay(new Date(Date.UTC(year, month, Math.min(dayOfMonth, lastDay))));
}
