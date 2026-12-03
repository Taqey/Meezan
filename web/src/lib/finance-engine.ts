export type ExperienceMode = 'hands_off' | 'self_directed';
export type HorizonKey = 'short' | 'medium' | 'long';
export type BucketKey = 'fi' | 'core' | 'gold' | 'sat';

export interface FinancialInput {
  age: number;
  monthlyIncome: number;
  monthlyEssentials: number;
  monthlyInstallments: number;
  monthlyWants: number;
  cashSavings: number;
  highInterestDebt: number;
  debtAprPct: number;
  dependents: boolean;
  riskTolerance: 'low' | 'medium' | 'high';
  horizon: HorizonKey;
  experienceMode: ExperienceMode;
  halalOnly: boolean;
}

export interface AllocationBucket {
  key: BucketKey;
  labelAr: string;
  pct: number;
  amountEgp: number;
  color: string;
}

export interface FinancialPlanResult {
  monthlySurplus: number;
  dtiPct: number;
  dtiStatus: 'green' | 'yellow' | 'red';
  emergencyTargetEgp: number;
  emergencyGapEgp: number;
  debtAlert: boolean;
  investorTypeAr: string;
  buckets: AllocationBucket[];
  monthlyInvestableEgp: number;
}

export function computeFinancialPlan(input: FinancialInput): FinancialPlanResult {
  const income = Math.max(1, input.monthlyIncome);
  const totalOut = Math.max(0, input.monthlyEssentials) + Math.max(0, input.monthlyInstallments) + Math.max(0, input.monthlyWants);
  const surplus = Math.max(0, Math.round(income - totalOut));
  const dtiPct = Math.round((Math.max(0, input.monthlyInstallments) / income) * 1000) / 10;
  const dtiStatus: 'green' | 'yellow' | 'red' = dtiPct <= 25 ? 'green' : dtiPct <= 35 ? 'yellow' : 'red';

  const emergencyMonths = input.dependents ? 6 : 4;
  const emergencyTargetEgp = Math.round(
    (Math.max(0, input.monthlyEssentials) + Math.max(0, input.monthlyInstallments)) * emergencyMonths
  );
  const emergencyGapEgp = Math.max(0, emergencyTargetEgp - Math.max(0, input.cashSavings));
  const debtAlert = input.highInterestDebt > 0 && input.debtAprPct >= 20;

  let fi = 35;
  let core = 35;
  let gold = 20;
  let sat = 10;
  let investorTypeAr = 'متوازن';

  if (input.riskTolerance === 'low' || input.horizon === 'short') {
    fi = 55;
    core = 20;
    gold = 20;
    sat = 5;
    investorTypeAr = 'محافظ (تركيز أمان وسيولة)';
  } else if (input.riskTolerance === 'high' && input.horizon === 'long') {
    fi = 15;
    core = 45;
    gold = 15;
    sat = 25;
    investorTypeAr = 'نمو طويل الأجل';
  }

  // If emergency gap exists, divert 30% of surplus toward emergency reserve (in fi)
  const monthlyInvestableEgp = emergencyGapEgp > 0 ? Math.round(surplus * 0.7) : surplus;

  const buckets: AllocationBucket[] = [
    { key: 'core', labelAr: 'صناديق أسهم رئيسية', pct: core, amountEgp: Math.round((monthlyInvestableEgp * core) / 100), color: '#10b981' },
    { key: 'fi', labelAr: 'صناديق نقدية وعائد ثابت', pct: fi, amountEgp: Math.round((monthlyInvestableEgp * fi) / 100), color: '#38bdf8' },
    { key: 'gold', labelAr: 'ذهب وتحوط تضخم', pct: gold, amountEgp: Math.round((monthlyInvestableEgp * gold) / 100), color: '#d4a14a' },
    { key: 'sat', labelAr: 'نمو وقطاعات مختارة', pct: sat, amountEgp: Math.round((monthlyInvestableEgp * sat) / 100), color: '#8b5cf6' },
  ];

  return {
    monthlySurplus: surplus,
    dtiPct,
    dtiStatus,
    emergencyTargetEgp,
    emergencyGapEgp,
    debtAlert,
    investorTypeAr,
    buckets,
    monthlyInvestableEgp,
  };
}

export function computeFinancingComparison(params: {
  cashPrice: number;
  downPayment: number;
  monthlyInstallment: number;
  months: number;
  altAnnualReturnPct: number;
  userIncome: number;
  userExistingInstallments: number;
}) {
  const totalPaid = Math.round(params.downPayment + params.monthlyInstallment * params.months);
  const financedCapital = Math.max(0, params.cashPrice - params.downPayment);
  const monthlyRate = params.altAnnualReturnPct / 100 / 12;

  // Remaining capital invested while paying monthly installments
  let invested = financedCapital;
  for (let m = 0; m < params.months; m++) {
    invested = invested * (1 + monthlyRate) - params.monthlyInstallment;
  }

  const netOpportunityAdvantage = Math.round(invested);
  const newDtiPct = params.userIncome > 0
    ? Math.round(((params.userExistingInstallments + params.monthlyInstallment) / params.userIncome) * 1000) / 10
    : 0;

  return {
    totalInstallmentPaid: totalPaid,
    extraNominalCost: totalPaid - params.cashPrice,
    netOpportunityAdvantage,
    recommendationAr:
      netOpportunityAdvantage > 0
        ? 'التقسيط + استثمار الكاش أوفر مالياً بشرط انضباط الأقساط.'
        : 'الدفع كاش أوفر لك من إجمالي تكلفة التقسيط.',
    newDtiPct,
    dtiSafe: newDtiPct <= 35,
  };
}

export function computeRealEstateComparison(params: {
  propertyPrice: number;
  downPayment: number;
  monthlyMortgage: number;
  monthlyRent: number;
  years: number;
  propertyAppreciationPct: number;
  investReturnPct: number;
}) {
  let propValue = params.propertyPrice;
  let renterPortfolio = params.downPayment;
  let breakEvenYear: number | null = null;

  const rProp = params.propertyAppreciationPct / 100;
  const rInv = params.investReturnPct / 100;

  for (let y = 1; y <= params.years; y++) {
    propValue *= 1 + rProp;
    const annualDiff = Math.max(0, params.monthlyMortgage - params.monthlyRent) * 12;
    renterPortfolio = (renterPortfolio + annualDiff) * (1 + rInv);
    if (breakEvenYear === null && propValue >= renterPortfolio) {
      breakEvenYear = y;
    }
  }

  return {
    buyEquityEgp: Math.round(propValue),
    rentPortfolioEgp: Math.round(renterPortfolio),
    winner: propValue >= renterPortfolio ? 'buy' : 'rent',
    breakEvenYear,
  };
}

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
  const requiredMonthly = r > 0
    ? Math.round((inflationAdjustedTarget * r) / (Math.pow(1 + r, months) - 1))
    : Math.round(inflationAdjustedTarget / months);

  return { inflationAdjustedTarget, requiredMonthly };
}

export interface HoldingItem {
  bucket: BucketKey | string;
  currentValueEgp: number;
}

export interface RebalanceRow {
  bucket: BucketKey;
  labelAr: string;
  targetPct: number;
  actualPct: number;
  actualEgp: number;
  deltaEgp: number;
  driftAlert: boolean;
  suggestedNewContributionEgp: number;
}

export function computeRebalancePlan(
  targetBuckets: AllocationBucket[],
  holdings: HoldingItem[],
  extraMonthlyEgp: number
) {
  const totalActual = holdings.reduce((acc, h) => acc + Math.max(0, h.currentValueEgp), 0);
  const byBucket: Record<string, number> = {};
  for (const h of holdings) {
    byBucket[h.bucket] = (byBucket[h.bucket] || 0) + Math.max(0, h.currentValueEgp);
  }

  // Compute deficits for add-only allocation
  const rawRows = targetBuckets.map((tb) => {
    const actualEgp = byBucket[tb.key] || 0;
    const actualPct = totalActual > 0 ? Math.round((actualEgp / totalActual) * 1000) / 10 : 0;
    const targetEgp = Math.round((totalActual * tb.pct) / 100);
    const deltaEgp = targetEgp - actualEgp; // positive = underweight, negative = overweight
    const driftAlert = totalActual > 0 && Math.abs(actualPct - tb.pct) >= 10;
    return {
      bucket: tb.key,
      labelAr: tb.labelAr,
      targetPct: tb.pct,
      actualPct,
      actualEgp,
      deltaEgp,
      driftAlert,
      underweight: Math.max(0, deltaEgp),
    };
  });

  const totalUnderweight = rawRows.reduce((a, r) => a + r.underweight, 0);
  const rows: RebalanceRow[] = rawRows.map((r) => {
    const suggestedNewContributionEgp =
      extraMonthlyEgp <= 0
        ? 0
        : totalUnderweight > 0
          ? Math.round((r.underweight / totalUnderweight) * extraMonthlyEgp)
          : Math.round((r.targetPct / 100) * extraMonthlyEgp);

    return {
      bucket: r.bucket,
      labelAr: r.labelAr,
      targetPct: r.targetPct,
      actualPct: r.actualPct,
      actualEgp: r.actualEgp,
      deltaEgp: r.deltaEgp,
      driftAlert: r.driftAlert,
      suggestedNewContributionEgp,
    };
  });

  return {
    totalActualEgp: totalActual,
    hasDriftAlert: rows.some((r) => r.driftAlert),
    rows,
  };
}

export function computePurification(shares: number, dividendPerShare: number, impureRatioPct: number) {
  const gross = Math.max(0, shares) * Math.max(0, dividendPerShare);
  const ratio = Math.max(0, Math.min(100, impureRatioPct)) / 100;
  const purificationAmount = Math.round(gross * ratio * 100) / 100;
  const netHalal = Math.max(0, Math.round((gross - purificationAmount) * 100) / 100);
  return { grossDividend: Math.round(gross * 100) / 100, purificationAmount, netHalal };
}
