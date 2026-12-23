export interface FinancialIndependenceResult {
  targetCapitalEgp: number;
  yearsToGoal: number | null;
}

export function calculateFinancialIndependence(
  annualExpensesEgp: number,
  currentNetWorthEgp: number,
  monthlySavingsEgp: number,
  expectedRealReturnPercent = 4
): FinancialIndependenceResult {
  const safeRate = Math.max(0.01, expectedRealReturnPercent / 100);
  const targetCapitalEgp = Math.max(0, annualExpensesEgp) / safeRate;

  if (currentNetWorthEgp >= targetCapitalEgp) {
    return { targetCapitalEgp, yearsToGoal: 0 };
  }
  if (monthlySavingsEgp <= 0) {
    return { targetCapitalEgp, yearsToGoal: null };
  }

  let balance = Math.max(0, currentNetWorthEgp);
  const monthlyRate = Math.pow(1 + safeRate, 1 / 12) - 1;
  for (let m = 1; m <= 600; m++) {
    balance = balance * (1 + monthlyRate) + monthlySavingsEgp;
    if (balance >= targetCapitalEgp) {
      return { targetCapitalEgp, yearsToGoal: Number((m / 12).toFixed(1)) };
    }
  }
  return { targetCapitalEgp, yearsToGoal: null };
}
