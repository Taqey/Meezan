import type { Day } from '@meezan/core/contracts/common/Day';
import { dayParts } from './dayParts';

/** Months since year 0, so months can be added and compared as numbers. */
export function monthIndex(day: Day): number {
  const p = dayParts(day);
  return p.year * 12 + p.month;
}
