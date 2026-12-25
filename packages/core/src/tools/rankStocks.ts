import type { StockRank } from './StockRank';
import type { StockRisk } from './StockRisk';

const MIN_BETA = 1e-4;

/** Puts shares the user picked in order of return above the safe rate for each unit of risk, with their place by beta beside it. */
export function rankStocks({ stocks, riskFree }: { stocks: StockRisk[]; riskFree: number }): StockRank[] {
  const byMarket = stocks.filter((s) => s.beta > MIN_BETA).sort((a, b) => (b.expectedReturn - riskFree) / b.beta - (a.expectedReturn - riskFree) / a.beta).map((s) => s.ticker);
  return stocks
    .map((s) => { const at = byMarket.indexOf(s.ticker); return { ticker: s.ticker, reward: s.volatility > 0 ? (s.expectedReturn - riskFree) / s.volatility : 0, ...(at < 0 ? {} : { marketPlace: at + 1 }) }; })
    .sort((a, b) => b.reward - a.reward);
}
