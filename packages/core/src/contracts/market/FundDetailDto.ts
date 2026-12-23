import type { ChartRange } from './ChartRange';

export interface FundDetailDto {
  code: string;
  name: string;
  logo?: string;
  category: string;
  price?: number;
  changePct?: number;
  return1Y?: number;
  return3Y?: number;
  risk?: 1 | 2 | 3;
  maxDrawdown?: number;
  volatility?: number;
  size?: number;
  fee?: number;
  minimum?: string;
  startYear?: number;
  manager: string;
  currency: string;
  isShariah: boolean;
  chartRanges: ChartRange[];
  isFavourite?: boolean;
}
