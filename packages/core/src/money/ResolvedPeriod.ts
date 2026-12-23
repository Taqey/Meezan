import type { Day } from '../contracts/common/Day';
import type { PeriodDto } from '../contracts/money/PeriodDto';

/** share is the part of a normal month that the first period covers, otherwise 1. */
export interface ResolvedPeriod extends PeriodDto {
  expectedEnd: Day;
  daysLeft: number;
  share: number;
}
