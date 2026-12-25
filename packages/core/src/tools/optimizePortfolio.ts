import type { OptimizePortfolioInput } from './OptimizePortfolioInput';
import type { OptimizePortfolioResult } from './OptimizePortfolioResult';
import type { StockRisk } from './StockRisk';
import { roundMoney } from '../money/roundMoney';
import { capWeights } from './capWeights';
import { constantCorrelationWeights } from './constantCorrelationWeights';
import { singleIndexWeights } from './singleIndexWeights';

const FALLBACK_SIZE = 3;

/** Splits an amount over stocks the user picked, in whole shares. It never picks a stock. */
export function optimizePortfolio(input: OptimizePortfolioInput): OptimizePortfolioResult | undefined {
  const { stocks, marketVariance, riskFree, amount, capPercent } = input;
  if (stocks.length < 2) return undefined;

  const together = input.model === 'constantCorrelation';
  const best = together ? constantCorrelationWeights(input) : singleIndexWeights(input);
  const fallback = best.size === 0;
  const weights = capWeights(fallback ? leastBad(stocks, riskFree) : best, byReward(stocks, riskFree).map((s) => s.ticker), capPercent);
  const weightOf = (s: StockRisk) => weights.get(s.ticker) ?? 0;

  const rows = [...stocks]
    .sort((a, b) => weightOf(b) - weightOf(a))
    .map((s) => {
      const shares = s.price > 0 ? Math.floor((amount * weightOf(s)) / s.price + 1e-9) : 0;
      return { ticker: s.ticker, percent: Math.round(weightOf(s) * 1000) / 10, shares, cost: roundMoney(shares * s.price) };
    });
  const used = roundMoney(rows.reduce((sum, { cost }) => sum + cost, 0));

  const expectedReturn = stocks.reduce((sum, s) => sum + weightOf(s) * s.expectedReturn, 0);
  const volatility = Math.sqrt(together ? constantCorrelationVariance(stocks, weightOf, input.correlation ?? 0) : singleIndexVariance(stocks, weightOf, marketVariance));
  return {
    rows,
    used,
    cash: roundMoney(amount - used),
    expectedReturn: roundMoney(expectedReturn * 100),
    volatility: roundMoney(volatility * 100),
    sharpe: volatility > 0 ? roundMoney((expectedReturn - riskFree) / volatility) : 0,
    fallback,
  };
}

type WeightOf = (stock: StockRisk) => number;

function singleIndexVariance(stocks: StockRisk[], weightOf: WeightOf, marketVariance: number): number {
  const beta = stocks.reduce((sum, s) => sum + weightOf(s) * s.beta, 0);
  return beta ** 2 * marketVariance + stocks.reduce((sum, s) => sum + weightOf(s) ** 2 * s.residualVariance, 0);
}

function constantCorrelationVariance(stocks: StockRisk[], weightOf: WeightOf, correlation: number): number {
  const all = stocks.reduce((sum, s) => sum + weightOf(s) * s.volatility, 0);
  return (1 - correlation) * stocks.reduce((sum, s) => sum + (weightOf(s) * s.volatility) ** 2, 0) + correlation * all ** 2;
}

function leastBad(stocks: StockRisk[], riskFree: number): Map<string, number> {
  const chosen = byReward(stocks, riskFree).slice(0, FALLBACK_SIZE);
  return new Map(chosen.map((s) => [s.ticker, 1 / chosen.length]));
}

function byReward(stocks: StockRisk[], riskFree: number): StockRisk[] {
  const reward = (s: StockRisk) => (s.volatility > 0 ? (s.expectedReturn - riskFree) / s.volatility : -Infinity);
  return [...stocks].sort((a, b) => reward(b) - reward(a));
}
