import type { OptimizeRowDto } from './OptimizeRowDto';

/** One way to split the amount. Percentages are percent points; the return and the volatility are for a year. */
export interface OptimizeModelDto {
  used: number;
  cash: number;
  rows: OptimizeRowDto[];
  expectedReturn: number;
  volatility: number;
  sharpe: number;
  /** No stock beat the safe rate, so the least bad are split equally. */
  fallback: boolean;
}
