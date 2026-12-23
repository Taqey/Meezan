import type { Day } from '@meezan/core/contracts/common/Day';
import { toDay } from './toDay';

/** The given day of a month index. */
export function monthDay(index: number, day = 1): Day {
  return toDay(Math.floor(index / 12), index % 12, day);
}
