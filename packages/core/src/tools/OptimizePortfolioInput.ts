import type { StockRisk } from './StockRisk';

export interface OptimizePortfolioInput {
  stocks: StockRisk[];
  marketVariance: number;
  riskFree: number;
  amount: number;
  capPercent: number;
}
