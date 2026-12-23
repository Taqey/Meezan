import type { Day } from '../../contracts/common/Day';

export function toDay(date: Date): Day {
  return date.toISOString().slice(0, 10);
}
