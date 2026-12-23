import type { StatsPeriodDto } from './StatsPeriodDto';
import type { StatsUnit } from './StatsUnit';

/** compareWith is the same number of days of the previous period while the period is still running. */
export interface StatsDto {
  unit: StatsUnit;
  average: number;
  periods: StatsPeriodDto[];
  compareWith?: number;
}
