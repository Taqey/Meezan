import type { ChartRange } from './ChartRange';

/** The return is worked out from our own prices, so it matches the chart. */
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
  fee?: number;
  manager: string;
  currency: string;
  isShariah: boolean;
  chartRanges: ChartRange[];
  isFavourite?: boolean;
}
