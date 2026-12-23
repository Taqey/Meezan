import type { PeriodIncomeInput } from './PeriodIncomeInput';
import type { PeriodPayment } from './PeriodPayment';
import { roundMoney } from './roundMoney';

/** Payments that stayed with the user. A salaried user's first period uses its share of the salary until real income arrives; nobody else sees money before it is recorded. */
export function periodIncome({ isSalaried, isFirst, share, usualIncome, payments, carriedOver = 0 }: PeriodIncomeInput): number {
  const kept = payments.filter((p) => p.destination === undefined || p.destination === 'keep');
  const received = kept.reduce((total, p) => total + p.amount, 0);
  const estimate = isSalaried && isFirst && !payments.some(isMainIncome) ? usualIncome * share : 0;
  return roundMoney(estimate + received + carriedOver);
}

function isMainIncome({ kind }: PeriodPayment): boolean {
  return kind !== 'bonus' && kind !== 'other';
}
