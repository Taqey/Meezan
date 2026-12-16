export function computeInflationImpact(amountEgp: number, annualInflationPct: number, years: number, targetReturnPct: number) {
  const inf = annualInflationPct / 100;
  const ret = targetReturnPct / 100;
  const idlePurchasingPower = Math.round(amountEgp / Math.pow(1 + inf, years));
  const investedNominal = Math.round(amountEgp * Math.pow(1 + ret, years));
  const investedReal = Math.round(investedNominal / Math.pow(1 + inf, years));
  return { idlePurchasingPower, investedNominal, investedReal };
}

export function computeGoalPlan(targetAmountEgp: number, years: number, expectedReturnPct: number, inflationPct: number) {
  const inflationAdjustedTarget = Math.round(targetAmountEgp * Math.pow(1 + inflationPct / 100, Math.max(1, years)));
  const months = Math.max(1, years * 12);
  const r = expectedReturnPct / 100 / 12;
  const requiredMonthly =
    r > 0
      ? Math.round((inflationAdjustedTarget * r) / (Math.pow(1 + r, months) - 1))
      : Math.round(inflationAdjustedTarget / months);

  return { inflationAdjustedTarget, requiredMonthly };
}
