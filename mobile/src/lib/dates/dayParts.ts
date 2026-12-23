import type { Day } from '@meezan/core/contracts/common/Day';

export interface DayParts {
  year: number;
  /** 0 is January. */
  month: number;
  day: number;
}

export function dayParts(day: Day): DayParts {
  const [year = 0, month = 1, date = 1] = day.split('-').map(Number);
  return { year, month: month - 1, day: date };
}
