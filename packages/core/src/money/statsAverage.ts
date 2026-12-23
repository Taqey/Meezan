import type { PeriodTotal } from './PeriodTotal';
import { roundMoney } from './roundMoney';

/** Empty periods and the one still running are left out. */
export function statsAverage(periods: PeriodTotal[]): number {
  const counted = periods.filter(({ total, isComplete }) => isComplete && total > 0);
  if (counted.length === 0) return 0;
  return roundMoney(counted.reduce((sum, { total }) => sum + total, 0) / counted.length);
}
