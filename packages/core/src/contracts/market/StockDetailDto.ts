import type { ChartRange } from './ChartRange';
import type { Day } from '../common/Day';
import type { FairValueDto } from './FairValueDto';
import type { LevelsDto } from './LevelsDto';
import type { ShariahState } from './ShariahState';
import type { StockDividendDto } from './StockDividendDto';

export interface StockDetailDto {
  ticker: string;
  name: string;
  logo?: string;
  sector?: string;
  sectorId?: number;
  isFinancial: boolean;
  indices: string[];
  price?: number;
  changePct?: number;
  open?: number;
  high?: number;
  low?: number;
  pe?: number;
  peg?: number;
  pb?: number;
  eps?: number;
  bvps?: number;
  earningsGrowth?: number;
  revenueGrowth?: number;
  marketCap?: number;
  fair: FairValueDto[];
  levels?: LevelsDto;
  shariah: ShariahState;
  /** The company has its own Shariah board, so there is no report to open. */
  hasBoard?: boolean;
  growthAsOf?: Day;
  chartRanges: ChartRange[];
  isFavourite?: boolean;
  isPicked?: boolean;
  /** Cash dividends we know of, newest first, coming ones included. Missing means nothing is known, not that the company never pays. */
  dividends?: StockDividendDto[];
}
