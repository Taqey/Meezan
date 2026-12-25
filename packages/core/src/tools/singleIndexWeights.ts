import type { OptimizePortfolioInput } from './OptimizePortfolioInput';
import { partsOfOne } from './partsOfOne';

const MIN_BETA = 1e-4;

/**
 * Elton, Gruber and Padberg on the single index model, without short sales. Ranked by excess return ÷ beta;
 * a share is in while its value passes the cut-off C, and Z = beta ÷ own variance × (value − C*). Empty when no share beats the safe rate.
 */
export function singleIndexWeights({ stocks, marketVariance, riskFree }: OptimizePortfolioInput): Map<string, number> {
  const ranked = stocks
    .filter((s) => s.beta > MIN_BETA)
    .map((s) => ({ ...s, value: (s.expectedReturn - riskFree) / s.beta }))
    .filter((s) => s.value > 0)
    .sort((a, b) => b.value - a.value);
  let excess = 0;
  let spread = 0;
  let cutOff = 0;
  for (const s of ranked) {
    excess += (s.value * s.beta ** 2) / s.residualVariance;
    spread += s.beta ** 2 / s.residualVariance;
    const next = (marketVariance * excess) / (1 + marketVariance * spread);
    if (s.value <= next) break;
    cutOff = next;
  }
  return partsOfOne(ranked.map((s) => [s.ticker, (s.beta / s.residualVariance) * (s.value - cutOff)]));
}
