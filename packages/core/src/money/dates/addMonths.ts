import type { Day } from '../../contracts/common/Day';
import { dayInMonth } from './dayInMonth';
import { toDate } from './toDate';

export function addMonths(day: Day, months: number): Day {
  const date = toDate(day);
  return dayInMonth(date.getUTCFullYear(), date.getUTCMonth() + months, date.getUTCDate());
}
