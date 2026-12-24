import type { ChartEventDto } from './ChartEventDto';
import type { ChartRange } from './ChartRange';
import type { Day } from '../common/Day';

/** At most 250 points. t is the day, v the price. */
export interface ChartDto {
  range: ChartRange;
  changePct: number;
  low: number;
  high: number;
  t: Day[];
  v: number[];
  /** Stocks only: what happened inside the range, oldest first. */
  events?: ChartEventDto[];
}
