import type { RankRowDto } from './RankRowDto';
import type { RefusedStockDto } from './RefusedStockDto';

/** The user's own picks, the highest in the calculation first. Never a recommendation. */
export interface RankDto {
  rows: RankRowDto[];
  refused: RefusedStockDto[];
  /** The yearly rate they are measured against, after tax, in percent. */
  safeRate: number;
}
