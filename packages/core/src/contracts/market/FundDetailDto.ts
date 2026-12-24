import type { ChartRange } from './ChartRange';

export interface FundDetailDto {
  code: string;
  name: string;
  logo?: string;
  category: string;
  price?: number;
  /** The day the price belongs to. Fund prices can be weeks old. */
  priceOn?: string;
  changePct?: number;
  return1Y?: number;
  /** "history" is worked out from our own prices, "provider" is the source's figure when our history is too short. */
  return1YSource?: 'history' | 'provider';
  return3Y?: number;
  return3YSource?: 'history' | 'provider';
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
