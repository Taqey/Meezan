/** Percentages are percent points. rows holds every stock the user picked, largest first. */
export interface OptimizePortfolioResult {
  rows: { ticker: string; percent: number; shares: number; cost: number }[];
  used: number;
  cash: number;
  expectedReturn: number;
  volatility: number;
  sharpe: number;
  /** No stock beat the safe rate, so the least bad are split equally. */
  fallback: boolean;
}
