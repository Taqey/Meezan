import type { Day } from '@meezan/core/contracts/common/Day';

/** Builds a day; a day that the month does not have falls on its last one. */
export function toDay(year: number, month: number, day: number): Day {
  const y = year + Math.floor(month / 12);
  const m = ((month % 12) + 12) % 12;
  const last = new Date(Date.UTC(y, m + 1, 0)).getUTCDate();
  return `${y}-${String(m + 1).padStart(2, '0')}-${String(Math.min(day, last)).padStart(2, '0')}`;
}
