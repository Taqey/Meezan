import type { RiskBand } from '../contracts/assistant/RiskBand';
import type { PlanRuleCode } from './PlanRuleCode';

const MAX_EQUITY = 90;

/** The published rule closest to the middle of the score and 100 minus age. The first wins a tie. */
export function chooseEquityRule(band: RiskBand, score: number, age: number): { code: PlanRuleCode; equity: number } {
  const target = (score + 100 - age) / 2;
  const [code, equity] = rules(band, age).reduce((best, rule) => (Math.abs(rule[1] - target) < Math.abs(best[1] - target) ? rule : best));
  return { code, equity: Math.min(MAX_EQUITY, equity) };
}

function rules(band: RiskBand, age: number): [PlanRuleCode, number][] {
  if (band === 'conservative') return [['100MinusAge', 100 - age], ['vanguard40', 40], ['fifty', 50]];
  if (band === 'balanced') return [['110MinusAge', 110 - age], ['vanguard60', 60]];
  return [['120MinusAge', 120 - age], ['vanguard80', 80], ['buffett90', 90]];
}
