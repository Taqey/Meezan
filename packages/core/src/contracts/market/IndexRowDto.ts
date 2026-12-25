import type { ChartRange } from './ChartRange';

export interface IndexRowDto {
  code: string;
  name: string;
  value?: number;
  changePct?: number;
  stocks: number;
  /** Ranges the stored history covers. */
  chartRanges: ChartRange[];
}
