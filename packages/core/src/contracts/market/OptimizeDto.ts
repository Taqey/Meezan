import type { OptimizeRowDto } from './OptimizeRowDto';

export interface OptimizeDto {
  used: number;
  cash: number;
  rows: OptimizeRowDto[];
  volatility: number;
  sharpe: number;
  fallback: boolean;
  skipped: string[];
}
