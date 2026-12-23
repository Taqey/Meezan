import type { Day } from '../../contracts/common/Day';
import { toDate } from './toDate';

export function daysBetween(from: Day, to: Day): number {
  return Math.round((toDate(to).getTime() - toDate(from).getTime()) / 86_400_000);
}
