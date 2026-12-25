import type { Day } from '../common/Day';
import type { Instant } from '../common/Instant';
import type { ChartRange } from './ChartRange';
import type { GoldPriceDto } from './GoldPriceDto';

/** Gold in Egypt. 21 karat is what the source says; the others follow from it. */
export interface GoldDto {
  source: string;
  /** The day of the price. */
  on: Day;
  /** Its moment, when the source gives one. */
  at?: Instant;
  /** 24, 22, 21, 18, 14. */
  karats: GoldPriceDto[];
  /** The gold pound: 8 grams of 21. */
  poundSell: number;
  poundBuy?: number;
  /** Against the last price before that day, the one of `changeFrom`. Only between two prices of the same source. */
  changePct?: number;
  changeFrom?: Day;
  /** The first day of the chart. */
  historyFrom?: Day;
  /** Days up to this one came once from another site. */
  pastUntil?: Day;
  pastSource?: string;
  chartRanges: ChartRange[];
}
