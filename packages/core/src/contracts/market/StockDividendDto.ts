import type { Day } from '../common/Day';

export interface StockDividendDto {
  /** The first day the share trades without this cash: whoever held it before that day gets it. */
  exDay: Day;
  /** For each share, in pounds. */
  amount: number;
  paidOn?: Day;
  /** Of the current price. */
  yieldPct?: number;
}
