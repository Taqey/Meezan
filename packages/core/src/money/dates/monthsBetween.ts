import type { Day } from '../../contracts/common/Day';
import { toDate } from './toDate';

/** Calendar months, whatever the day. */
export function monthsBetween(from: Day, to: Day): number {
  const a = toDate(from);
  const b = toDate(to);
  return (b.getUTCFullYear() - a.getUTCFullYear()) * 12 + b.getUTCMonth() - a.getUTCMonth();
}
