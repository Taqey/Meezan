import type { OptimizePortfolioInput } from './OptimizePortfolioInput';
import { partsOfOne } from './partsOfOne';

/**
 * Elton, Gruber and Padberg on the constant correlation model, without short sales. Ranked by excess return ÷ volatility,
 * C = ρ ÷ (1 − ρ + iρ) × the sum of the first i values, and Z = (value − C*) ÷ ((1 − ρ) × volatility). Empty when no share beats the safe rate.
 */
export function constantCorrelationWeights({ stocks, riskFree, correlation = 0 }: OptimizePortfolioInput): Map<string, number> {
  const ranked = stocks
    .filter((s) => s.volatility > 0)
    .map((s) => ({ ...s, value: (s.expectedReturn - riskFree) / s.volatility }))
    .filter((s) => s.value > 0)
    .sort((a, b) => b.value - a.value);
  let sum = 0;
  let cutOff = 0;
  const selected: typeof ranked = [];
  for (const [i, s] of ranked.entries()) {
    sum += s.value;
    const next = (correlation / (1 - correlation + (i + 1) * correlation)) * sum;
    if (s.value <= next) break;
    cutOff = next;
    selected.push(s);
  }
  if (selected.length === 0) return new Map();
  return partsOfOne(selected.map((s) => [s.ticker, (s.value - cutOff) / ((1 - correlation) * s.volatility)]));
}
