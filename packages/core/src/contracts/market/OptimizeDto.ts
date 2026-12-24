import type { OptimizeModelDto } from './OptimizeModelDto';
import type { RefusedStockDto } from './RefusedStockDto';

/** The split of the single index model, with the one of the constant correlation model beside it. */
export interface OptimizeDto extends OptimizeModelDto {
  correlated: OptimizeModelDto;
  /** Tickers of `refused`, for older apps. */
  skipped: string[];
  refused: RefusedStockDto[];
  /** The yearly rate both are measured against, after tax, in percent. */
  safeRate: number;
}
