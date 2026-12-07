export type ExperienceMode = 'hands_off' | 'self_directed';
export type HorizonKey = 'short' | 'medium' | 'long' | 'under_2' | '2_to_3' | '3_to_5' | '6_to_10' | 'over_10';
export type BucketKey = 'fi' | 'capital_preservation' | 'balanced' | 'core' | 'gold' | 'sat';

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
  // Enhanced behavioral & scientific inputs (optional for backwards compatibility)
  behavioralScores?: [number, number, number, number, number, number, number];
  liquidityRisk?: 'yes' | 'maybe' | 'no';
  goldPreference?: 'not' | 'somewhat' | 'very';
  incomeStability?: 'stable' | 'medium' | 'unstable';
  soleEarner?: boolean;
  simplifiedBalancedMode?: boolean;
  inflationRatePct?: number;
}

export interface AllocationBucket {
  key: BucketKey;
  labelAr: string;
  pct: number;
  amountEgp: number;
  color: string;
}

export interface EmergencyPhase {
  nameAr: string;
  emPct: number;
  invPct: number;
  emAmountEgp: number;
  invAmountEgp: number;
  months: number | 'مستمر';
}

export interface FinancialPlanResult {
  monthlySurplus: number;
  savingsRatePct: number;
  dtiPct: number;
  dtiStatus: 'green' | 'yellow' | 'red';
  emergencyMonths: number;
  emergencyTargetEgp: number;
  emergencyGapEgp: number;
  emergencyCoveragePct: number;
  emergencyPhases: EmergencyPhase[];
  debtAlert: boolean;
  debtDecision: 'all' | 'half' | 'invest' | 'none';
  debtDecisionText: string;
  profileKey: 'conservative' | 'balanced' | 'aggressive';
  canUseSimplifiedBalanced: boolean;
  investorTypeAr: string;
  stol: number;
  cap: number;
  sScore: number;
  selectedRuleName: string;
  whyThisProfileAr: string;
  deficitNoteAr?: string;
  expectedReturnNominal: number;
  expectedReturnReal: number;
  buckets: AllocationBucket[];
  monthlyInvestableEgp: number;
}

interface RuleDef {
  name: string;
  isAge: boolean;
  calc: (age: number) => number;
  coreRatio: number;
  satRatio: number;
}

const INVESTMENT_RULES: Record<'conservative' | 'balanced' | 'aggressive', RuleDef[]> = {
  conservative: [
    { name: 'قاعدة 100 − السن', isAge: true, calc: (age) => Math.max(0, Math.min(90, 100 - age)), coreRatio: 0.8, satRatio: 0.2 },
    { name: 'Vanguard LifeStrategy Conservative (40/60)', isAge: false, calc: () => 40, coreRatio: 0.8, satRatio: 0.2 },
    { name: 'Couch Potato — Scott Burns (50/50)', isAge: false, calc: () => 50, coreRatio: 0.8, satRatio: 0.2 },
  ],
  balanced: [
    { name: 'قاعدة 110 − السن', isAge: true, calc: (age) => Math.max(0, Math.min(90, 110 - age)), coreRatio: 0.7, satRatio: 0.3 },
    { name: 'Vanguard LifeStrategy Balanced (60/40)', isAge: false, calc: () => 60, coreRatio: 0.7, satRatio: 0.3 },
  ],
  aggressive: [
    { name: 'قاعدة 120 − السن', isAge: true, calc: (age) => Math.max(0, Math.min(90, 120 - age)), coreRatio: 0.6, satRatio: 0.4 },
    { name: 'Vanguard LifeStrategy Aggressive (80/20)', isAge: false, calc: () => 80, coreRatio: 0.6, satRatio: 0.4 },
    { name: 'Buffett (90/10)', isAge: false, calc: () => 90, coreRatio: 0.6, satRatio: 0.4 },
  ],
};

const BUCKET_META: Record<BucketKey, { labelAr: string; color: string; expectedReturn: number }> = {
  core: { labelAr: 'صناديق أسهم رئيسية (مؤشرات)', color: '#10b981', expectedReturn: 30.0 },
  sat: { labelAr: 'نمو وقطاعات مختارة', color: '#8b5cf6', expectedReturn: 29.0 },
  balanced: { labelAr: 'صناديق متوازنة (أسهم + دخل ثابت)', color: '#14b8a6', expectedReturn: 25.0 },
  fi: { labelAr: 'صناديق نقدية وعائد ثابت', color: '#38bdf8', expectedReturn: 21.0 },
  capital_preservation: { labelAr: 'حفاظ على رأس المال', color: '#0ea5e9', expectedReturn: 21.5 },
  gold: { labelAr: 'ذهب وتحوط تضخم', color: '#d4a14a', expectedReturn: 15.0 },
};

function normalizePercentages(items: Array<{ key: BucketKey; rawPct: number }>, investable: number): AllocationBucket[] {
  const nonZero = items.filter((it) => it.rawPct > 0.01);
  if (nonZero.length === 0) return [];

  const totalRaw = nonZero.reduce((sum, it) => sum + it.rawPct, 0);
  const rounded = nonZero.map((it) => ({
    key: it.key,
    pct: Math.round((it.rawPct / totalRaw) * 100),
  }));

  const sumPct = rounded.reduce((s, r) => s + r.pct, 0);
  const diff = 100 - sumPct;
  if (diff !== 0) {
    let maxIdx = 0;
    for (let i = 1; i < rounded.length; i++) {
      if (rounded[i].pct > rounded[maxIdx].pct) maxIdx = i;
    }
    rounded[maxIdx].pct += diff;
  }

  return rounded.map((r) => ({
    key: r.key,
    labelAr: BUCKET_META[r.key].labelAr,
    pct: r.pct,
    amountEgp: Math.round((investable * r.pct) / 100),
    color: BUCKET_META[r.key].color,
  }));
}

function isVeryShortHorizon(h: HorizonKey): boolean {
  return h === 'short' || h === 'under_2';
}

function isMediumHorizon(h: HorizonKey): boolean {
  return h === 'medium' || h === '2_to_3' || h === '3_to_5';
}

export function computeFinancialPlan(input: FinancialInput): FinancialPlanResult {
  const age = Math.max(18, Math.min(80, input.age || 30));
  const income = Math.max(1, input.monthlyIncome);
  const essentials = Math.max(0, input.monthlyEssentials);
  const installments = Math.max(0, input.monthlyInstallments);
  const wants = Math.max(0, input.monthlyWants);
  const needsTotal = essentials + installments;
  const totalOut = needsTotal + wants;
  const surplus = Math.max(0, Math.round(income - totalOut));
  const rawSurplus = Math.round(income - totalOut);
  const savingsRatePct = Math.round((rawSurplus / income) * 1000) / 10;

  // CBE DTI thresholds (<=36% green, <=43% yellow, >43% red)
  const dtiPct = Math.round((installments / income) * 1000) / 10;
  const dtiStatus: 'green' | 'yellow' | 'red' = dtiPct <= 36 ? 'green' : dtiPct <= 43 ? 'yellow' : 'red';

  // Emergency Target Months: 3 (stable) / 4 (default medium) / 6 (dependents) / 9 (unstable) + 3 if sole earner with dependents (max 12)
  const stability = input.incomeStability ?? 'medium';
  let emergencyMonths = stability === 'stable' ? 3 : stability === 'unstable' ? 9 : 4;
  if (input.dependents) emergencyMonths = Math.max(emergencyMonths, 6);
  if (input.soleEarner && input.dependents) emergencyMonths += 3;
  emergencyMonths = Math.min(12, emergencyMonths);

  const emergencyTargetEgp = Math.round(needsTotal * emergencyMonths);
  const cashSavings = Math.max(0, input.cashSavings);
  const emergencyGapEgp = Math.max(0, emergencyTargetEgp - cashSavings);
  const emergencyCoveragePct = emergencyTargetEgp > 0 ? Math.min(100, Math.round((cashSavings / emergencyTargetEgp) * 100)) : 100;

  // Split Tiers Simulation (100% month 1 -> 75/25 -> 50/50 -> 25/75 -> 100% invest)
  const emergencyPhases: EmergencyPhase[] = [];
  if (surplus > 0) {
    if (cashSavings < needsTotal) {
      const monthsFirst = Math.max(1, Math.ceil((needsTotal - cashSavings) / surplus));
      emergencyPhases.push({
        nameAr: 'تأمين الشهر الأول من الاحتياجات (100% طوارئ)',
        emPct: 100,
        invPct: 0,
        emAmountEgp: surplus,
        invAmountEgp: 0,
        months: monthsFirst,
      });
    }
    if (emergencyCoveragePct < 75 && emergencyGapEgp > 0) {
      const emPct = emergencyCoveragePct < 25 ? 75 : 50;
      const invPct = 100 - emPct;
      const emAmt = Math.round((surplus * emPct) / 100);
      const invAmt = surplus - emAmt;
      const monthsTier = emAmt > 0 ? Math.max(1, Math.ceil(emergencyGapEgp / emAmt)) : 1;
      emergencyPhases.push({
        nameAr: `بناء صندوق الطوارئ (${emPct}% طوارئ / ${invPct}% استثمار)`,
        emPct,
        invPct,
        emAmountEgp: emAmt,
        invAmountEgp: invAmt,
        months: monthsTier,
      });
    } else if (emergencyGapEgp > 0) {
      const emAmt = Math.round(surplus * 0.25);
      const invAmt = surplus - emAmt;
      emergencyPhases.push({
        nameAr: 'إكمال الربع الأخير للطوارئ (25% طوارئ / 75% استثمار)',
        emPct: 25,
        invPct: 75,
        emAmountEgp: emAmt,
        invAmountEgp: invAmt,
        months: Math.max(1, Math.ceil(emergencyGapEgp / Math.max(1, emAmt))),
      });
    }
    emergencyPhases.push({
      nameAr: 'بعد اكتمال الطوارئ (100% استثمار)',
      emPct: 0,
      invPct: 100,
      emAmountEgp: 0,
      invAmountEgp: surplus,
      months: 'مستمر',
    });
  }

  // Debt decision vs Reference rate (20% ± 3%)
  const refRate = 20.0;
  const debtMargin = 3.0;
  const hasDebt = input.highInterestDebt > 0 && input.debtAprPct > 0;
  let debtDecision: 'all' | 'half' | 'invest' | 'none' = 'none';
  let debtDecisionText = '';
  if (hasDebt) {
    if (input.debtAprPct > refRate + debtMargin) {
      debtDecision = 'all';
      debtDecisionText = `فائدة الدين (${input.debtAprPct}%) أعلى من العائد المرجعي (${refRate}%)؛ الأولوية لسداد الدين أولاً لأنه عائد مضمون 100%.`;
    } else if (Math.abs(input.debtAprPct - refRate) <= debtMargin) {
      debtDecision = 'half';
      debtDecisionText = `فائدة الدين (${input.debtAprPct}%) قريبة من العائد المرجعي؛ قسّم حصة الاستثمار بالنصف بين السداد والاستثمار.`;
    } else {
      debtDecision = 'invest';
      debtDecisionText = `فائدة الدين (${input.debtAprPct}%) أقل من العائد المرجعي؛ استمر بالقسط العادي واستثمر الفائض.`;
    }
  }
  const debtAlert = debtDecision === 'all' || (input.highInterestDebt > 0 && input.debtAprPct >= 20);

  // Behavioral Risk Willingness (Stol) vs Objective Risk Capacity (cap)
  const stol = input.behavioralScores
    ? Math.round((input.behavioralScores.reduce((s, v) => s + v, 0) / 70) * 100)
    : input.riskTolerance === 'low'
      ? 25
      : input.riskTolerance === 'high'
        ? 85
        : 55;

  let cap = 100;
  const liquidityRisk = input.liquidityRisk ?? 'maybe';
  if (liquidityRisk === 'yes' || isVeryShortHorizon(input.horizon)) {
    cap = Math.min(cap, 33);
  }
  if (
    isMediumHorizon(input.horizon) ||
    stability === 'unstable' ||
    (input.soleEarner && input.dependents) ||
    age >= 55 ||
    emergencyCoveragePct < 25
  ) {
    cap = Math.min(cap, 66);
  }

  const sScore = Math.min(stol, cap);
  const profileKey: 'conservative' | 'balanced' | 'aggressive' =
    sScore <= 33 ? 'conservative' : sScore <= 66 ? 'balanced' : 'aggressive';
  const hasMarketExperience = (input.behavioralScores?.[2] ?? 5) >= 10;
  const canUseSimplifiedBalanced =
    (profileKey === 'conservative' || profileKey === 'balanced') &&
    input.experienceMode === 'hands_off' &&
    !hasMarketExperience;

  // E* = 30 + 0.65 * S_score, matched to closest global rule, max equity 90% (Buffett 90/10)
  const eStar = 30 + 0.65 * sScore;
  const rules = INVESTMENT_RULES[profileKey];
  let chosenRule = rules[0];
  let bestDiff = Infinity;
  for (const r of rules) {
    const eq = r.calc(age);
    const diff = Math.abs(eq - eStar);
    if (diff < bestDiff) {
      bestDiff = diff;
      chosenRule = r;
    }
  }
  const rawEq = Math.min(90, chosenRule.calc(age));

  // Monthly investable during current phase
  let monthlyInvestableEgp = surplus;
  if (rawSurplus <= 0) {
    monthlyInvestableEgp = 0;
  } else if (emergencyGapEgp > 0) {
    const firstPhaseRatio = cashSavings < needsTotal ? 0.2 : emergencyCoveragePct < 25 ? 0.35 : 0.7;
    monthlyInvestableEgp = Math.round(surplus * firstPhaseRatio);
  }
  if (debtDecision === 'half') {
    monthlyInvestableEgp = Math.round(monthlyInvestableEgp * 0.5);
  }

  // Case routing & edge-case overrides
  const goldPref = input.goldPreference ?? 'somewhat';
  const wantGold = goldPref !== 'not';
  const goldWeight = !wantGold
    ? 0
    : profileKey === 'conservative'
      ? 10
      : profileKey === 'balanced'
        ? 7.5
        : 5;

  let investorTypeAr =
    profileKey === 'conservative'
      ? 'محافظ (تركيز أمان وسيولة)'
      : profileKey === 'aggressive'
        ? 'نمو طويل الأجل'
        : 'متوازن';

  let whyThisProfileAr = `درجة رغبتك النفسية ${stol}/100 وسقف قدرتك الموضوعي ${cap}/100 — استندنا لـ ${chosenRule.name}.`;
  let deficitNoteAr: string | undefined;
  let allocationItems: Array<{ key: BucketKey; rawPct: number }> = [];

  if (rawSurplus <= 0) {
    deficitNoteAr = `يوجد عجز شهري قدره ${Math.abs(rawSurplus).toLocaleString('en-US')} ج.م — الأولوية خفض المصاريف الترفيهية وتأمين الشهر الأول للطوارئ قبل أي استثمار.`;
    allocationItems = [{ key: 'fi', rawPct: 100 }];
  } else if (cashSavings < needsTotal && emergencyGapEgp > 0) {
    // Case 3: < 1 month emergency -> 100% Money Market
    investorTypeAr = 'طوارئ حرجة (أمان 100%)';
    whyThisProfileAr = 'السيولة المتاحة أقل من مصاريف شهر واحد — نركّز 100% في النقدي حتى تأمين أول شهر أمان.';
    allocationItems = [{ key: 'fi', rawPct: 100 }];
  } else if (isVeryShortHorizon(input.horizon) || liquidityRisk === 'yes') {
    // Case 4: Short horizon (< 2y) or sudden cash need -> Sat = 0%, Core = 0%
    investorTypeAr = 'قصير الأجل (حفظ رأس المال)';
    whyThisProfileAr = 'الأفق الزمني القصير أو احتمال الاحتياج للسيولة يمنع دخول الأسهم لتفادي البيع وقت الهبوط.';
    if (input.halalOnly) {
      allocationItems = [
        { key: 'fi', rawPct: 100 - goldWeight },
        { key: 'gold', rawPct: goldWeight },
      ];
    } else {
      const defPool = 100 - goldWeight;
      allocationItems = [
        { key: 'fi', rawPct: defPool * 0.65 },
        { key: 'capital_preservation', rawPct: defPool * 0.35 },
        { key: 'gold', rawPct: goldWeight },
      ];
    }
  } else if (
    (canUseSimplifiedBalanced && input.simplifiedBalancedMode) ||
    (input.experienceMode === 'hands_off' && monthlyInvestableEgp > 0 && monthlyInvestableEgp < 3000)
  ) {
    // Case 5: Small investable amount (<3000) or user opted for simplified balanced mode -> Sat = 0%
    investorTypeAr = profileKey === 'conservative' ? 'محافظ (خطة مبسطة)' : 'متوازن (خطة مبسطة بصندوق متوازن)';
    whyThisProfileAr =
      monthlyInvestableEgp < 3000
        ? 'المبلغ الشهري أقل من 3,000 ج.م، لذلك نجمع الأسهم والدخل الثابت في صندوق متوازن واحد لتفادي التشتيت.'
        : 'وضع الخطة المبسطة: يجمع الصندوق المتوازن بين الأسهم والدخل الثابت بإعادة توازن تلقائية.';
    allocationItems = [
      { key: 'balanced', rawPct: 60 },
      { key: 'fi', rawPct: 40 - goldWeight },
      { key: 'gold', rawPct: goldWeight },
    ];
  } else if (profileKey === 'conservative' || age >= 50) {
    // Cases 7, 10, 11: Conservative or 50+ pre-retirement/retirement -> Sat = 0%, Capital Preservation + Balanced
    investorTypeAr = age >= 60 ? 'حفظ ثروة ودخل دوري (60+)' : age >= 50 ? 'تحوط ما قبل التقاعد (50+)' : 'محافظ (حماية أصل المال)';
    whyThisProfileAr =
      age >= 50
        ? 'السن فوق 50 يتطلب تقليل تذبذب الأسهم الفردية والاعتماد على السيولة وحفظ رأس المال والمتوازن.'
        : `تحمل المخاطر (${sScore}/100) يفضّل الاستقرار على التذبذب، لذلك ألغينا القطاعات العالية واعتمدنا المتوازن وحفظ رأس المال.`;
    if (input.halalOnly) {
      allocationItems = [
        { key: 'fi', rawPct: age >= 60 ? 65 : 55 },
        { key: 'balanced', rawPct: (age >= 60 ? 35 : 45) - goldWeight },
        { key: 'gold', rawPct: goldWeight },
      ];
    } else {
      allocationItems = [
        { key: 'fi', rawPct: age >= 60 ? 45 : 35 },
        { key: 'capital_preservation', rawPct: age >= 60 ? 30 : 25 },
        { key: 'balanced', rawPct: (age >= 60 ? 25 : 40) - goldWeight },
        { key: 'gold', rawPct: goldWeight },
      ];
    }
  } else {
    // Cases 6, 8, 9, 12: Balanced or Aggressive with >=3000 EGP, >=3y horizon, age < 50
    const nonGold = 100 - goldWeight;
    const eqShare = Math.min(90, Math.max(35, rawEq));
    const fiShare = Math.max(10, 100 - eqShare);
    const totalEf = eqShare + fiShare;
    const normEq = (eqShare / totalEf) * nonGold;
    const normFi = (fiShare / totalEf) * nonGold;

    allocationItems = [
      { key: 'core', rawPct: normEq * chosenRule.coreRatio },
      { key: 'sat', rawPct: normEq * chosenRule.satRatio },
      { key: 'fi', rawPct: normFi },
      { key: 'gold', rawPct: goldWeight },
    ];
  }

  const buckets = normalizePercentages(allocationItems, monthlyInvestableEgp);

  // Expected Nominal & Fisher Real Return
  const inflationPct = input.inflationRatePct ?? 13.9;
  const expectedReturnNominal =
    Math.round(
      buckets.reduce((sum, b) => sum + (b.pct / 100) * BUCKET_META[b.key].expectedReturn, 0) * 10
    ) / 10;
  const expectedReturnReal =
    Math.round((((1 + expectedReturnNominal / 100) / (1 + inflationPct / 100) - 1) * 100) * 10) / 10;

  return {
    monthlySurplus: surplus,
    savingsRatePct,
    dtiPct,
    dtiStatus,
    emergencyMonths,
    emergencyTargetEgp,
    emergencyGapEgp,
    emergencyCoveragePct,
    emergencyPhases,
    debtAlert,
    debtDecision,
    debtDecisionText,
    profileKey,
    canUseSimplifiedBalanced,
    investorTypeAr,
    stol,
    cap,
    sScore,
    selectedRuleName: chosenRule.name,
    whyThisProfileAr,
    deficitNoteAr,
    expectedReturnNominal,
    expectedReturnReal,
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

  let invested = financedCapital;
  for (let m = 0; m < params.months; m++) {
    invested = invested * (1 + monthlyRate) - params.monthlyInstallment;
  }

  const netOpportunityAdvantage = Math.round(invested);
  const newDtiPct =
    params.userIncome > 0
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
  const requiredMonthly =
    r > 0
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

export function computeRebalancePlan(targetBuckets: AllocationBucket[], holdings: HoldingItem[], extraMonthlyEgp: number) {
  const totalActual = holdings.reduce((acc, h) => acc + Math.max(0, h.currentValueEgp), 0);
  const byBucket: Record<string, number> = {};
  for (const h of holdings) {
    byBucket[h.bucket] = (byBucket[h.bucket] || 0) + Math.max(0, h.currentValueEgp);
  }

  const rawRows = targetBuckets.map((tb) => {
    const actualEgp = byBucket[tb.key] || 0;
    const actualPct = totalActual > 0 ? Math.round((actualEgp / totalActual) * 1000) / 10 : 0;
    const targetEgp = Math.round((totalActual * tb.pct) / 100);
    const deltaEgp = targetEgp - actualEgp;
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
