import type { Day } from '../../contracts/common/Day';
import { toDate } from './toDate';
import { toDay } from './toDay';

export function addDays(day: Day, days: number): Day {
  return toDay(new Date(toDate(day).getTime() + days * 86_400_000));
}
