import type { ChartRange } from './ChartRange';

/** The returns are worked out from our own prices, so they match the chart. Missing when the prices do not reach back far enough. */
export interface FundDetailDto {
  code: string;
  name: string;
  logo?: string;
  category: string;
  price?: number;
  /** The day the price belongs to. Fund prices can be weeks old. */
  priceOn?: string;
  changePct?: number;
  /** This year so far. */
  returnYtd?: number;
  return3M?: number;
  return6M?: number;
  fee?: number;
  manager: string;
  currency: string;
  isShariah: boolean;
  chartRanges: ChartRange[];
  isFavourite?: boolean;
}
