import type { IncomeKind } from '../contracts/account/IncomeKind';

/** Salary beside other income counts as salary; otherwise the least stable kind decides. */
export function emergencyMonths(incomeKinds: IncomeKind[], dependants: number, hasSecondIncome?: boolean | null): number {
  const byIncome = incomeKinds.length === 0 || incomeKinds.includes('salary') ? 3 : incomeKinds.every((k) => k === 'daily') ? 4 : 9;
  if (dependants === 0) return byIncome;
  return Math.min(12, Math.max(byIncome, 6) + (hasSecondIncome === false ? 3 : 0));
}
