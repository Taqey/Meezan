export interface StockRank {
  ticker: string;
  /** Expected return above the safe rate ÷ volatility. */
  reward: number;
  /** Its place by return above the safe rate ÷ beta. Missing when it does not move with the index. */
  marketPlace?: number;
}
