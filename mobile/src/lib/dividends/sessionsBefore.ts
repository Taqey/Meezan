import type { Day } from '@meezan/core/contracts/common/Day';
import { addDays } from '@meezan/core/money/dates/addDays';

const FRIDAY = 5;
const SATURDAY = 6;

/** The day that is this many sessions earlier. The exchange opens Sunday to Thursday; holidays are not known here. */
export function sessionsBefore(day: Day, count: number): Day {
  let at = day;
  for (let left = count; left > 0;) {
    at = addDays(at, -1);
    const weekday = new Date(`${at}T00:00:00Z`).getUTCDay();
    if (weekday !== FRIDAY && weekday !== SATURDAY) left--;
  }
  return at;
}
