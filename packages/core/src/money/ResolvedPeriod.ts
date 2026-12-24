import type { Day } from '../contracts/common/Day';
import type { PeriodDto } from '../contracts/money/PeriodDto';

export interface ResolvedPeriod extends PeriodDto {
  expectedEnd: Day;
  daysLeft: number;
}
