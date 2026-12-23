import type { FinancialIndependenceInput } from './FinancialIndependenceInput';
import { roundMoney } from '../money/roundMoney';

export function financialIndependence({ monthlySpending, withdrawalRate, savings }: FinancialIndependenceInput) {
  const yearlySpending = monthlySpending * 12;
  const target = withdrawalRate > 0 ? yearlySpending / (withdrawalRate / 100) : 0;
  return { yearlySpending: roundMoney(yearlySpending), target: roundMoney(target), reachedPercent: target > 0 ? roundMoney((savings / target) * 100) : 0 };
}
