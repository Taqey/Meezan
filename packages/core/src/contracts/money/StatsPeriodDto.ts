import type { Day } from '../common/Day';

export interface StatsPeriodDto {
  key: string;
  start: Day;
  total: number;
}
