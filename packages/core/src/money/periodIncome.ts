import type { PeriodIncomeInput } from './PeriodIncomeInput';
import { roundMoney } from './roundMoney';

/** Payments that stayed with the user, and nothing else: no money is shown before it is recorded. */
export function periodIncome({ payments, carriedOver = 0 }: PeriodIncomeInput): number {
  const kept = payments.filter((p) => p.destination === undefined || p.destination === 'keep');
  return roundMoney(kept.reduce((total, p) => total + p.amount, 0) + carriedOver);
}
