import { useEffect, useMemo, useState } from 'react';
import { apiFetch } from '@/lib/api';
import {
  computeFinancialPlan,
  computeFinancingComparison,
  computeGoalPlan,
  computeInflationImpact,
  computeRealEstateComparison,
  computeRebalancePlan,
  type FinancialInput,
} from '@/lib/finance-engine';
import { buildMetricExplanations } from '@/components/assistant/methodology-references';
import type { PortfolioHolding } from '@/components/assistant/types';
import type { FinancingState } from '@/components/assistant/FinancingCalculatorTab';
import type { RealEstateState } from '@/components/assistant/RealEstateTab';
import type { InflationState } from '@/components/assistant/InflationTab';
import type { GoalState } from '@/components/assistant/GoalSimulatorTab';

export function useAssistantCalculators(
  input: FinancialInput,
  holdings: PortfolioHolding[]
) {
  const [fin, setFin] = useState<FinancingState>({
    cashPrice: 120000,
    downPayment: 20000,
    monthlyInstallment: 8500,
    months: 12,
    altReturn: 23,
  });
  const [re, setRe] = useState<RealEstateState>({
    price: 3200000,
    down: 640000,
    mortgage: 32000,
    rent: 16000,
    years: 10,
    appPct: 18,
    invPct: 23,
  });
  const [inf, setInf] = useState<InflationState>({ amount: 100000, infPct: 13.9, years: 5, retPct: 26 });
  const [goal, setGoal] = useState<GoalState>({ target: 500000, years: 3, retPct: 24, infPct: 13.9 });
  const [platformInflationPct, setPlatformInflationPct] = useState<number | null>(null);

  useEffect(() => {
    let active = true;
    apiFetch<Record<string, string>>('/api/settings/public')
      .then((map) => {
        if (!active || !map) return;
        const raw = map['ASSISTANT_INFLATION_RATE'] ?? map['التضخم'];
        const parsed = raw != null ? Number(raw) : NaN;
        if (Number.isFinite(parsed) && parsed > 0) {
          setPlatformInflationPct(parsed);
          setInf((prev) => ({ ...prev, infPct: parsed }));
          setGoal((prev) => ({ ...prev, infPct: parsed }));
        }
      })
      .catch(() => {});
    return () => {
      active = false;
    };
  }, []);

  const effectiveInflation = platformInflationPct ?? 13.9;

  const plan = useMemo(
    () => computeFinancialPlan({ ...input, inflationRatePct: effectiveInflation }),
    [input, effectiveInflation]
  );

  const explanations = useMemo(
    () => buildMetricExplanations(input, plan, effectiveInflation),
    [input, plan, effectiveInflation]
  );

  const finResult = useMemo(
    () =>
      computeFinancingComparison({
        cashPrice: fin.cashPrice,
        downPayment: fin.downPayment,
        monthlyInstallment: fin.monthlyInstallment,
        months: fin.months,
        altAnnualReturnPct: fin.altReturn,
        userIncome: input.monthlyIncome,
        userExistingInstallments: input.monthlyInstallments,
      }),
    [fin, input.monthlyIncome, input.monthlyInstallments]
  );

  const reResult = useMemo(
    () =>
      computeRealEstateComparison({
        propertyPrice: re.price,
        downPayment: re.down,
        monthlyMortgage: re.mortgage,
        monthlyRent: re.rent,
        years: re.years,
        propertyAppreciationPct: re.appPct,
        investReturnPct: re.invPct,
      }),
    [re]
  );

  const infResult = useMemo(
    () => computeInflationImpact(inf.amount, inf.infPct, inf.years, inf.retPct),
    [inf]
  );

  const goalResult = useMemo(
    () => computeGoalPlan(goal.target, goal.years, goal.retPct, goal.infPct),
    [goal]
  );

  const rebalance = useMemo(
    () => computeRebalancePlan(plan.buckets, holdings, plan.monthlyInvestableEgp),
    [plan.buckets, holdings, plan.monthlyInvestableEgp]
  );

  const bucketKeysParam = useMemo(
    () => plan.buckets.map((b) => b.key).join(','),
    [plan.buckets]
  );

  return {
    effectiveInflation,
    platformInflationPct,
    plan,
    explanations,
    bucketKeysParam,
    rebalance,
    fin,
    setFin,
    finResult,
    re,
    setRe,
    reResult,
    inf,
    setInf,
    infResult,
    goal,
    setGoal,
    goalResult,
  };
}
