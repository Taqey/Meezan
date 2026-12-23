import type { OptimizePortfolioInput } from './OptimizePortfolioInput';

const MIN_BETA = 1e-4;

/** Elton-Gruber cut-off on the single-index model. Empty when no stock beats the safe rate. */
export function singleIndexWeights({ stocks, marketVariance, riskFree }: OptimizePortfolioInput): Map<string, number> {
  const ranked = stocks
    .filter((s) => s.beta > MIN_BETA && s.expectedReturn > riskFree)
    .map((s) => ({ ...s, treynor: (s.expectedReturn - riskFree) / s.beta }))
    .sort((a, b) => b.treynor - a.treynor);

  let excess = 0;
  let spread = 0;
  let cutOff = 0;
  let included = 0;
  ranked.forEach((s, i) => {
    excess += ((s.expectedReturn - riskFree) * s.beta) / s.residualVariance;
    spread += s.beta ** 2 / s.residualVariance;
    const candidate = (marketVariance * excess) / (1 + marketVariance * spread);
    if (s.treynor > candidate && (included === 0 || candidate > cutOff)) {
      cutOff = candidate;
      included = i + 1;
    }
  });

  const weights = new Map(ranked.slice(0, included).map((s) => [s.ticker, (s.beta / s.residualVariance) * (s.treynor - cutOff)]));
  const total = [...weights.values()].reduce((sum, w) => sum + w, 0);
  return new Map([...weights].filter(([, w]) => w > 0).map(([ticker, w]) => [ticker, w / total]));
}
