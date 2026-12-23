import type { Day } from '../../contracts/common/Day';

export function toDate(day: Day): Date {
  return new Date(`${day}T00:00:00Z`);
}
