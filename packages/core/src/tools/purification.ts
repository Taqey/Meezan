import type { PurificationInput } from './PurificationInput';
import type { PurificationResult } from './PurificationResult';
import { roundMoney } from '../money/roundMoney';

const NEEDS = {
  musaffa: ['rate', 'dividends'],
  sp: ['rate', 'dividends', 'capitalGain'],
  faisal: ['rate', 'dividends', 'capitalGain'],
  aaoifi: ['shares', 'daysHeld', 'prohibitedPerShare'],
} as const;

/** Nothing is guessed: a missing number is named and the amount stays 0. */
export function purification(input: PurificationInput): PurificationResult {
  const missing = NEEDS[input.method].filter((key) => input[key] === undefined);
  return { amount: missing.length > 0 ? 0 : roundMoney(amountOf(input)), missing };
}

function amountOf({ method, rate = 0, dividends = 0, capitalGain = 0, shares = 0, daysHeld = 0, prohibitedPerShare = 0 }: PurificationInput): number {
  if (method === 'aaoifi') return shares * prohibitedPerShare * (Math.min(365, daysHeld) / 365);
  const income = method === 'musaffa' ? dividends : dividends + Math.max(0, capitalGain);
  return (rate / 100) * income;
}
