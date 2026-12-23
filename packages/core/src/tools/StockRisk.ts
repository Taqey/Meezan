/** Yearly numbers as fractions, from the single-index model. */
export interface StockRisk {
  ticker: string;
  price: number;
  expectedReturn: number;
  volatility: number;
  beta: number;
  residualVariance: number;
}
