import { roundMoney } from '../money/roundMoney';

interface Input { savings: number; monthlySpending: number; lowIncome: number }

/** How long savings last in weak months, and with no work at all. Null means the weak month already covers the spending. */
export function freelanceRunway({ savings, monthlySpending, lowIncome }: Input) {
  const gap = Math.max(0, monthlySpending - lowIncome);
  return { gap: roundMoney(gap), months: gap > 0 ? Math.floor(savings / gap) : null, monthsWithoutIncome: monthlySpending > 0 ? Math.floor(savings / monthlySpending) : null };
}
