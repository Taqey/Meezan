export interface RankRowDto {
  ticker: string;
  name: string;
  logo?: string;
  /** Percent a year, dividends of the last year included. */
  expectedReturn: number;
  /** Percent a year. */
  volatility: number;
  /** How much it moves when EGX 30 moves by one. */
  beta: number;
  /** Expected return above the safe rate for each unit of volatility. The order follows it. */
  reward: number;
  /** Its place when measured by beta instead. Missing when it does not move with the index. */
  marketPlace?: number;
}
