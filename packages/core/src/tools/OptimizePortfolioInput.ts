import type { StockRisk } from './StockRisk';

export interface OptimizePortfolioInput {
  stocks: StockRisk[];
  marketVariance: number;
  /** In the unit of the shares' returns. */
  riskFree: number;
  amount: number;
  capPercent: number;
  /** Average correlation between the chosen shares. Only the constant correlation model reads it. */
  correlation?: number;
  model?: 'singleIndex' | 'constantCorrelation';
}
