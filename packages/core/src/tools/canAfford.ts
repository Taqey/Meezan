import type { CanAffordInput } from './CanAffordInput';
import type { CanAffordResult } from './CanAffordResult';
import { roundMoney } from '../money/roundMoney';

const MAX_MONTHS = 120;

/** This month's extras first, then savings above the emergency fund, then what is left every month. */
export function canAfford(input: CanAffordInput): CanAffordResult {
  const { price, monthlyIncome, extrasLeft, freeSavings } = input;
  if (monthlyIncome <= 0) return { verdict: 'needsIncome' };
  const effort = { workDays: roundMoney((price / monthlyIncome) * 30), incomePercent: roundMoney((price / monthlyIncome) * 100) };
  if (price <= extrasLeft) return { verdict: 'fromExtras', ...effort, leftAfter: roundMoney(extrasLeft - price) };
  if (price <= freeSavings) return { verdict: 'fromSavings', ...effort, leftAfter: roundMoney(freeSavings - price) };
  return { ...waiting(input), ...effort };
}

function waiting({ price, extrasLeft, monthlySurplus }: CanAffordInput): Pick<CanAffordResult, 'verdict' | 'months'> {
  if (monthlySurplus <= 0) return { verdict: 'no' };
  const months = Math.ceil((price - extrasLeft) / monthlySurplus);
  return months <= MAX_MONTHS ? { verdict: 'later', months } : { verdict: 'tooFar' };
}
