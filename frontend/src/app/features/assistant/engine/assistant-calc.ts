/* ميزان — محرك حسابات المساعد الاقتصادي (دوال نقية بدون واجهة) */

export interface AssistantConfig {
  rule: { needs: number; wants: number; savings: number };
  austerity: { triggerSavingsPct: number; maxCutPct: number; roundTo: number; minSurplusAfterWantsCut: number };
  emergency: { months: { stable: number; medium: number; unstable: number }; soleEarnerExtra: number; maxMonths: number };
  splitTiers: Array<{ upToPct: number; em: number; inv: number }>;
  dtiThresholds: { green: number; yellow: number; orange: number };
  debtRefRate: number;
  debtMargin: number;
  inflationRate: number;
  typeThresholds: { conservative: number; balanced: number };
  eStarFormula: { base: number; slope: number };
  caps: { low: number; mid: number };
  goldShares: { Conservative: number; Balanced: number; Aggressive: number };
  horizonYearsMap: Record<string, number>;
  illustrativeReturns: {
    fi: number;
    index: number;
    gold: number;
    sectors: { defensive: number; realEstate: number; industrial: number; tech: number };
  };
}

export const DEFAULT_ASSISTANT_CONFIG: AssistantConfig = {
  rule: { needs: 50, wants: 30, savings: 20 },
  austerity: { triggerSavingsPct: 20, maxCutPct: 80, roundTo: 500, minSurplusAfterWantsCut: 500 },
  emergency: { months: { stable: 3, medium: 6, unstable: 9 }, soleEarnerExtra: 3, maxMonths: 12 },
  splitTiers: [
    { upToPct: 25, em: 75, inv: 25 },
    { upToPct: 75, em: 50, inv: 50 },
    { upToPct: 100, em: 25, inv: 75 }
  ],
  dtiThresholds: { green: 36, yellow: 43, orange: 50 },
  debtRefRate: 20.0,
  debtMargin: 3.0,
  inflationRate: 14.5,
  typeThresholds: { conservative: 33, balanced: 66 },
  eStarFormula: { base: 30, slope: 0.65 },
  caps: { low: 33, mid: 66 },
  goldShares: { Conservative: 0.10, Balanced: 0.075, Aggressive: 0.05 },
  horizonYearsMap: { under_3: 2, '3_to_5': 5, '6_to_10': 10, over_10: 15 },
  illustrativeReturns: {
    fi: 21.0,
    index: 30.0,
    gold: 15.0,
    sectors: { defensive: 24.0, realEstate: 26.0, industrial: 27.0, tech: 32.0 }
  }
};

export type InvestorType = 'Conservative' | 'Balanced' | 'Aggressive';
export type ExperienceMode = 'hands_off' | 'self_directed';

export interface InvestmentMethodDef {
  name: string;
  isAge: boolean;
  calc: (age: number) => number;
  coreRatio: number;
  satRatio: number;
  satType: 'defensive' | 'mixed' | 'growth';
}

export const INVESTMENT_METHODS: Record<InvestorType, InvestmentMethodDef[]> = {
  Conservative: [
    { name: 'قاعدة 100 − السن', isAge: true, calc: (age) => Math.max(0, Math.min(100, 100 - age)), coreRatio: 0.80, satRatio: 0.20, satType: 'defensive' },
    { name: 'المحفظة المتحفظة (40/60)', isAge: false, calc: () => 40, coreRatio: 0.80, satRatio: 0.20, satType: 'defensive' },
    { name: 'توزيع متعادل (50/50)', isAge: false, calc: () => 50, coreRatio: 0.80, satRatio: 0.20, satType: 'defensive' }
  ],
  Balanced: [
    { name: 'قاعدة 110 − السن', isAge: true, calc: (age) => Math.max(0, Math.min(100, 110 - age)), coreRatio: 0.70, satRatio: 0.30, satType: 'mixed' },
    { name: 'المحفظة المتوازنة (60/40)', isAge: false, calc: () => 60, coreRatio: 0.70, satRatio: 0.30, satType: 'mixed' }
  ],
  Aggressive: [
    { name: 'قاعدة 120 − السن', isAge: true, calc: (age) => Math.max(0, Math.min(100, 120 - age)), coreRatio: 0.60, satRatio: 0.40, satType: 'growth' },
    { name: 'محفظة النمو (80/20)', isAge: false, calc: () => 80, coreRatio: 0.60, satRatio: 0.40, satType: 'growth' },
    { name: 'تركيز الأسهم (90/10)', isAge: false, calc: () => 90, coreRatio: 0.60, satRatio: 0.40, satType: 'growth' }
  ]
};

export interface HealthRawInput {
  age?: number | string;
  incomeType?: 'fixed' | 'variable' | string;
  income?: number | string;
  minIncome?: number | string;
  essentials?: number | string;
  installments?: number | string;
  wants?: number | string;
  hasDebt?: 'yes' | 'no' | boolean;
  debtBalance?: number | string;
  debtRate?: number | string;
  cash?: number | string;
  emMode?: 'none' | 'half' | 'all' | 'amount' | 'unknown' | string;
  emAmount?: number | string;
  stability?: 'stable' | 'medium' | 'unstable' | string;
  earners?: number | string;
  dependents?: 'yes' | 'no' | boolean;
  ausChoice?: 'yes' | 'part' | 'no' | string;
  ausValue?: number | string;
}

export interface InvestmentRawInput {
  q1?: number | string;
  q2?: number | string;
  q3?: number | string;
  q4?: number | string;
  q5?: number | string;
  q6?: number | string;
  q7?: number | string;
  q8?: 'yes' | 'maybe' | 'no' | string;
  q9?: 'under_3' | '3_to_5' | '6_to_10' | 'over_10' | string;
  q10?: 'not' | 'somewhat' | 'very' | string;
  q11?: 'yes' | 'no' | boolean;
  experienceMode?: ExperienceMode | string;
  manualRemoveGold?: boolean;
}

export interface SimulationPhase {
  name: string;
  emRatio: number;
  invRatio: number;
  emAmount: number;
  invAmount: number;
  months: number | 'مستمر';
}

export interface FinancialHealthResult {
  inputs: {
    age: number;
    incomeType: 'fixed' | 'variable';
    income: number;
    minIncome: number;
    essentials: number;
    installments: number;
    wants: number;
    hasDebt: boolean;
    debtBalance: number;
    debtRate: number;
    cash: number;
    emMode: string;
    emAmount: number;
    stability: 'stable' | 'medium' | 'unstable';
    earners: number;
    dependents: boolean;
    ausChoice: string;
    ausValue: number;
  };
  Y: number;
  N: number;
  W: number;
  S: number;
  savingsRate: number;
  N_star: number;
  isUnderSavings: boolean;
  showAusterity: boolean;
  austerityNote: string;
  N_prime: number;
  S_prime: number;
  S_prime_rate: number;
  mm: number;
  T: number;
  A: number;
  c: number;
  excess: number;
  coveredMonths: number;
  simulation: { totalMonthsToComplete: number; phases: SimulationPhase[] } | null;
  deficitPlan: {
    deficitAmount: number;
    optA: { cut: number; newWants: number; surplus: number; months: number | string };
    optB: { possible: boolean; cut: number; newWants: number; surplus: number; months: number | string | null };
  } | null;
  dti: number;
  dtiLevel: { key: string; color: string; label: string };
  variableIncomeWarning: { level: 'red' | 'yellow'; text: string } | null;
  debtPlan: {
    refRate: number;
    debtRate: number;
    debtBalance: number;
    decision: 'all' | 'half' | 'invest';
    decisionText: string;
    extraPayment: number;
    normalMonths: number | null;
    normalStatus: string;
    fastMonths: number | null;
    fastStatus: string;
  } | null;
}

export interface InvestmentResult {
  skipped: boolean;
  Stol?: number;
  cap?: number;
  S_score?: number;
  investorType?: InvestorType;
  E_star?: number;
  selectedMethod?: InvestmentMethodDef & { rawEquities: number; rawFI: number };
  wantGold?: boolean;
  goldShare?: number;
  expectedReturnNominal?: number;
  expectedReturnReal?: number;
  isShortHorizon?: boolean;
  isDebtDiverted?: boolean;
  isDebtHalfDiverted?: boolean;
  firstPhaseInv?: number;
  nextPhaseInv?: number;
  fullPhaseInv?: number;
  increaseNote?: string;
  growthName?: string;
  amountsBase?: number;
  amounts?: { fi: number; core: number; gold: number; sat: number; secDef: number; secTech: number };
  percentages?: { fi: number; core: number; gold: number; sat: number };
  longTermSim?: { years: number; totalDeposited: number; futureValueNominal: number; futureValueReal: number; cashPurchasingPower: number };
}

function distributeTotal<T extends { val: number }>(total: number, rawItems: T[]): Array<T & { amount: number }> {
  if (!rawItems.length) return [];
  const rounded = rawItems.map((item) => ({ ...item, amount: Math.round(item.val) }));
  const sum = rounded.reduce((acc, it) => acc + it.amount, 0);
  const diff = Math.round(total) - sum;
  if (diff !== 0) {
    let largestIdx = 0;
    for (let i = 1; i < rounded.length; i++) {
      if (rounded[i].val > rounded[largestIdx].val) largestIdx = i;
    }
    rounded[largestIdx].amount += diff;
  }
  return rounded;
}

function distributePercentages<T extends { val: number }>(targetTotal: number, rawItems: T[]): Array<T & { pct: number }> {
  if (!rawItems.length) return [];
  const rounded = rawItems.map((item) => ({ ...item, pct: Math.round(item.val * 10) / 10 }));
  const sum = rounded.reduce((acc, it) => acc + it.pct, 0);
  const diff = Math.round((targetTotal - sum) * 10) / 10;
  if (Math.abs(diff) > 0.001) {
    let largestIdx = 0;
    for (let i = 1; i < rounded.length; i++) {
      if (rounded[i].val > rounded[largestIdx].val) largestIdx = i;
    }
    rounded[largestIdx].pct = Math.round((rounded[largestIdx].pct + diff) * 10) / 10;
  }
  return rounded;
}

const num = (v: unknown, def = 0): number => {
  const val = Number(v);
  return Number.isNaN(val) ? def : val;
};

export function computeFinancialHealth(raw: HealthRawInput, cfg: AssistantConfig = DEFAULT_ASSISTANT_CONFIG): FinancialHealthResult {
  const age = Math.max(18, Math.min(80, num(raw.age, 35)));
  const incomeType = raw.incomeType === 'variable' ? 'variable' : 'fixed';
  const income = Math.max(0, num(raw.income, 0));
  const minIncome = Math.max(0, num(raw.minIncome, 0));
  const essentials = Math.max(0, num(raw.essentials, 0));
  const installments = Math.max(0, num(raw.installments, 0));
  const wants = Math.max(0, num(raw.wants, 0));
  const hasDebt = installments > 0 && (raw.hasDebt === 'yes' || raw.hasDebt === true);
  const debtBalance = hasDebt ? Math.max(0, num(raw.debtBalance, 0)) : 0;
  const debtRate = hasDebt ? Math.max(0, num(raw.debtRate, 0)) : 0;
  const cash = Math.max(0, num(raw.cash, 0));
  const emMode = raw.emMode || 'unknown';
  const emAmount = Math.min(cash, Math.max(0, num(raw.emAmount, 0)));
  const stability = (raw.stability === 'stable' || raw.stability === 'unstable') ? raw.stability : 'medium';
  const earners = Math.max(1, Math.round(num(raw.earners, 1)));
  const dependents = raw.dependents === 'yes' || raw.dependents === true;
  const ausChoice = raw.ausChoice || '';
  const ausValue = Math.max(0, num(raw.ausValue, 0));

  const Y = income;
  const N = essentials + installments;
  const W = wants;
  const S = Y - N - W;
  const savingsRate = Y > 0 ? (S / Y) * 100 : 0;

  const triggerSavings = (cfg.austerity.triggerSavingsPct / 100) * Y;
  const isUnderSavings = S < triggerSavings;
  const N_star_raw = Math.max((cfg.rule.needs / 100) * Y, (cfg.austerity.maxCutPct / 100) * N);
  const N_star = Math.floor(N_star_raw / cfg.austerity.roundTo) * cfg.austerity.roundTo;
  const showAusterity = isUnderSavings && N > N_star;

  let austerityNote = '';
  if (isUnderSavings && N <= N_star) {
    const cutNeeded = Math.round(triggerSavings - S);
    austerityNote = `مصاريفك الأساسية منضبطة؛ لتحقيق ادخار 20% قلّل الرغبات بحوالي ${cutNeeded.toLocaleString('en-US')} ج.م.`;
  }

  let N_prime = N;
  if (showAusterity) {
    if (ausChoice === 'yes') N_prime = N_star;
    else if (ausChoice === 'part' && ausValue > N_star && ausValue < N) N_prime = ausValue;
  }
  const S_prime = Y - N_prime - W;
  const S_prime_rate = Y > 0 ? (S_prime / Y) * 100 : 0;

  let mm = cfg.emergency.months[stability] || 6;
  if (incomeType === 'variable') mm = Math.max(mm, cfg.emergency.months.unstable);
  if (earners === 1 && dependents) mm += cfg.emergency.soleEarnerExtra;
  mm = Math.min(mm, cfg.emergency.maxMonths);

  const T = mm * N_prime;
  let A = 0;
  if (emMode === 'none') A = 0;
  else if (emMode === 'half') A = cash * 0.5;
  else if (emMode === 'all') A = cash;
  else if (emMode === 'amount') A = Math.min(cash, emAmount);
  else A = Math.min(cash, T);

  const c = T > 0 ? A / T : 1.0;
  const excess = Math.max(0, A - T);
  const coveredMonths = N_prime > 0 ? A / N_prime : 0;

  let simulation: FinancialHealthResult['simulation'] = null;
  let deficitPlan: FinancialHealthResult['deficitPlan'] = null;

  if (S_prime <= 0) {
    const deficitAmount = Math.max(0, -S_prime);
    const optA_cut = deficitAmount + 500;
    const optA_wants = Math.max(0, W - optA_cut);
    const optA_surplus = 500;
    const optA_months = A >= N_prime ? 'متحقق' : Math.ceil((N_prime - A) / optA_surplus);

    const tenPctY = Math.round(0.10 * Y);
    const optB_cut = deficitAmount + tenPctY;
    const optB_possible = optB_cut <= W;
    const optB_wants = optB_possible ? Math.max(0, W - optB_cut) : 0;
    const optB_surplus = tenPctY;
    const optB_months = !optB_possible ? null : A >= N_prime ? 'متحقق' : Math.ceil((N_prime - A) / optB_surplus);

    deficitPlan = {
      deficitAmount,
      optA: { cut: optA_cut, newWants: optA_wants, surplus: optA_surplus, months: optA_months },
      optB: { possible: optB_possible, cut: optB_cut, newWants: optB_wants, surplus: optB_surplus, months: optB_months }
    };
  } else {
    let simA = A;
    let monthsElapsed = 0;
    const phases: SimulationPhase[] = [];
    let currentPhase: SimulationPhase | null = null;

    while (simA < T && monthsElapsed < 600) {
      monthsElapsed++;
      let emRatio = 0;
      let invRatio = 0;
      let phaseName = '';

      if (simA < N_prime) {
        emRatio = 1.0;
        invRatio = 0.0;
        phaseName = 'تأمين شهر أول من الاحتياجات (100% طوارئ)';
      } else {
        const pctNow = (simA / T) * 100;
        let prevUp = 0;
        let tier = cfg.splitTiers[cfg.splitTiers.length - 1];
        for (const t of cfg.splitTiers) {
          if (pctNow < t.upToPct) {
            tier = t;
            break;
          }
          prevUp = t.upToPct;
        }
        emRatio = tier.em / 100;
        invRatio = tier.inv / 100;
        phaseName = `من ${prevUp}% لـ ${tier.upToPct}% (${tier.em}% طوارئ / ${tier.inv}% استثمار)`;
      }

      const emMonthAmount = Math.round(S_prime * emRatio);
      const invMonthAmount = Math.round(S_prime * invRatio);

      if (!currentPhase || currentPhase.name !== phaseName) {
        if (currentPhase) phases.push(currentPhase);
        currentPhase = { name: phaseName, emRatio: emRatio * 100, invRatio: invRatio * 100, emAmount: emMonthAmount, invAmount: invMonthAmount, months: 1 };
      } else {
        currentPhase.months = (currentPhase.months as number) + 1;
      }
      simA += S_prime * emRatio;
    }
    if (currentPhase) phases.push(currentPhase);
    phases.push({ name: 'بعد اكتمال الصندوق (100% استثمار)', emRatio: 0, invRatio: 100, emAmount: 0, invAmount: Math.round(S_prime), months: 'مستمر' });
    simulation = { totalMonthsToComplete: monthsElapsed, phases };
  }

  const dti = Y > 0 ? (installments / Y) * 100 : 0;
  let dtiLevel = { key: 'green', color: '#0d7a5f', label: 'آمنة' };
  if (dti > cfg.dtiThresholds.orange) dtiLevel = { key: 'red', color: '#c83e37', label: 'فوق سقف البنك المركزي للقروض الاستهلاكية' };
  else if (dti > cfg.dtiThresholds.yellow) dtiLevel = { key: 'orange', color: '#d97706', label: 'منطقة خطر' };
  else if (dti > cfg.dtiThresholds.green) dtiLevel = { key: 'yellow', color: '#b47b20', label: 'تحذير' };

  let variableIncomeWarning: FinancialHealthResult['variableIncomeWarning'] = null;
  if (incomeType === 'variable') {
    if (minIncome < N_prime) {
      variableIncomeWarning = { level: 'red', text: `أضعف شهر (${Math.round(minIncome).toLocaleString('en-US')} ج.م) لا يغطي احتياجاتك (${Math.round(N_prime).toLocaleString('en-US')} ج.م).` };
    } else if (minIncome < N_prime + W) {
      variableIncomeWarning = { level: 'yellow', text: 'في الشهر الضعيف الأولوية للاحتياجات فقط، وأي فائض في الشهر القوي يُوجّه للطوارئ.' };
    }
  }

  let debtPlan: FinancialHealthResult['debtPlan'] = null;
  if (hasDebt && debtBalance > 0 && debtRate > 0) {
    const ref = cfg.debtRefRate;
    const margin = cfg.debtMargin;
    let decision: 'all' | 'half' | 'invest' = 'invest';
    let decisionText = '';
    let extraPayment = 0;
    const fp = simulation?.phases.find((p) => p.invAmount > 0);
    const firstPhaseInv = fp ? fp.invAmount : 0;

    if (debtRate > ref + margin) {
      decision = 'all';
      extraPayment = firstPhaseInv;
      decisionText = `فائدة الدين (${debtRate}%) أعلى من عائد الأذون (${ref}%)؛ الأولوية لسداد الدين أولاً من حصة الاستثمار.`;
    } else if (Math.abs(debtRate - ref) <= margin) {
      decision = 'half';
      extraPayment = Math.round(firstPhaseInv * 0.5);
      decisionText = `فائدة الدين (${debtRate}%) قريبة من عائد الأذون؛ قسّم حصة الاستثمار بالنصف بين السداد والاستثمار.`;
    } else {
      decision = 'invest';
      extraPayment = 0;
      decisionText = `فائدة الدين (${debtRate}%) أقل من العائد المرجعي؛ استمر بالقسط العادي واستثمر الفائض.`;
    }

    const r_m = (debtRate / 100) / 12;
    const P_normal = installments;
    const P_fast = installments + extraPayment;
    const normalMonths = P_normal <= debtBalance * r_m ? null : Math.round(-Math.log(1 - (r_m * debtBalance) / P_normal) / Math.log(1 + r_m));
    const fastMonths = P_fast <= debtBalance * r_m ? null : Math.round(-Math.log(1 - (r_m * debtBalance) / P_fast) / Math.log(1 + r_m));

    debtPlan = {
      refRate: ref,
      debtRate,
      debtBalance,
      decision,
      decisionText,
      extraPayment,
      normalMonths,
      normalStatus: normalMonths === null ? 'القسط لا يغطي الفائدة' : 'ok',
      fastMonths,
      fastStatus: fastMonths === null ? 'القسط لا يغطي الفائدة' : 'ok'
    };
  }

  return {
    inputs: { age, incomeType, income, minIncome, essentials, installments, wants, hasDebt, debtBalance, debtRate, cash, emMode, emAmount, stability, earners, dependents, ausChoice, ausValue },
    Y, N, W, S, savingsRate, N_star, isUnderSavings, showAusterity, austerityNote,
    N_prime, S_prime, S_prime_rate, mm, T, A, c, excess, coveredMonths,
    simulation, deficitPlan, dti, dtiLevel, variableIncomeWarning, debtPlan
  };
}

export function computeInvestment(health: FinancialHealthResult, rawInv: InvestmentRawInput, cfg: AssistantConfig = DEFAULT_ASSISTANT_CONFIG): InvestmentResult {
  if (health.S_prime <= 0) return { skipped: true };

  const qScores: number[] = [];
  for (let idx = 1; idx <= 7; idx++) {
    const v = (rawInv as Record<string, unknown>)[`q${idx}`];
    if (v === '0' || v === 0) qScores.push(0);
    else if (v === '10' || v === 10) qScores.push(10);
    else qScores.push(5);
  }
  const q8 = rawInv.q8 || 'maybe';
  const q9 = rawInv.q9 || '3_to_5';
  const q10 = rawInv.q10 || 'somewhat';
  const manualRemoveGold = rawInv.manualRemoveGold === true;

  const sumScore = qScores.reduce((acc, v) => acc + v, 0);
  const Stol = (sumScore / 70) * 100;

  let cap = 100;
  if (q8 === 'yes' || q9 === 'under_3') cap = Math.min(cap, cfg.caps.low);
  if (
    q9 === '3_to_5' ||
    health.inputs.incomeType === 'variable' ||
    health.inputs.stability === 'unstable' ||
    (health.inputs.earners === 1 && health.inputs.dependents) ||
    health.inputs.age >= 55 ||
    health.c < 0.25
  ) {
    cap = Math.min(cap, cfg.caps.mid);
  }

  const S_score = Math.min(Stol, cap);
  let investorType: InvestorType = 'Balanced';
  if (S_score <= cfg.typeThresholds.conservative) investorType = 'Conservative';
  else if (S_score <= cfg.typeThresholds.balanced) investorType = 'Balanced';
  else investorType = 'Aggressive';

  const E_star = cfg.eStarFormula.base + cfg.eStarFormula.slope * S_score;
  const methodList = INVESTMENT_METHODS[investorType];
  let selectedMethod: (InvestmentMethodDef & { rawEquities: number; rawFI: number }) | null = null;
  let bestDiff = Infinity;

  for (const m of methodList) {
    const eq = m.calc(health.inputs.age);
    const diff = Math.abs(eq - E_star);
    if (diff < bestDiff) {
      bestDiff = diff;
      selectedMethod = { ...m, rawEquities: eq, rawFI: 100 - eq };
    } else if (Math.abs(diff - bestDiff) < 1e-6 && selectedMethod) {
      if ((m.isAge && !selectedMethod.isAge) || (m.isAge === selectedMethod.isAge && eq < selectedMethod.rawEquities)) {
        selectedMethod = { ...m, rawEquities: eq, rawFI: 100 - eq };
      }
    }
  }
  if (!selectedMethod) selectedMethod = { ...methodList[0], rawEquities: 50, rawFI: 50 };

  const wantGold = (q10 === 'somewhat' || q10 === 'very') && !manualRemoveGold;
  const g = wantGold ? cfg.goldShares[investorType] : 0;

  const eqPortion = (selectedMethod.rawEquities / 100) * (1 - g);
  const fiPortion = (selectedMethod.rawFI / 100) * (1 - g);
  const goldPortion = g;
  const corePortion = eqPortion * selectedMethod.coreRatio;
  const satPortion = eqPortion * selectedMethod.satRatio;

  let secDefPortion = 0;
  let secTechPortion = 0;
  if (selectedMethod.satType === 'defensive') secDefPortion = satPortion;
  else if (selectedMethod.satType === 'growth') secTechPortion = satPortion;
  else {
    secDefPortion = satPortion * 0.5;
    secTechPortion = satPortion * 0.5;
  }

  const gs = cfg.illustrativeReturns.sectors;
  const growthCands: Array<[keyof typeof gs, string]> = [['realEstate', 'عقار'], ['industrial', 'صناعي'], ['tech', 'تكنولوجيا']];
  const growthBest = growthCands.reduce((b, c) => (gs[c[0]] > gs[b[0]] ? c : b), growthCands[0]);
  const retSecTech = gs[growthBest[0]];
  const growthName = growthBest[1];

  const expectedReturnNominal =
    fiPortion * cfg.illustrativeReturns.fi +
    corePortion * cfg.illustrativeReturns.index +
    goldPortion * cfg.illustrativeReturns.gold +
    secDefPortion * cfg.illustrativeReturns.sectors.defensive +
    secTechPortion * retSecTech;

  const inflation = cfg.inflationRate;
  const expectedReturnReal = ((1 + expectedReturnNominal / 100) / (1 + inflation / 100) - 1) * 100;

  const phasesList = health.simulation?.phases || [];
  let invIdx = phasesList.findIndex((p) => p.invAmount > 0);
  if (invIdx < 0) invIdx = 0;
  const firstPhaseInv = phasesList[invIdx]?.invAmount ?? 0;
  const nextPhaseInv = phasesList[invIdx + 1]?.invAmount ?? firstPhaseInv;
  let monthsToNext = 0;
  for (let k = 0; k <= invIdx && k < phasesList.length; k++) {
    const m = phasesList[k].months;
    monthsToNext += typeof m === 'number' ? m : 0;
  }
  const fullPhaseInv = health.S_prime;
  let increaseNote = '';
  if (phasesList[invIdx + 1] && nextPhaseInv !== firstPhaseInv) {
    increaseNote = `المبلغ بيزيد إلى ${Math.round(nextPhaseInv).toLocaleString('en-US')} بعد ${monthsToNext} شهر` +
      (fullPhaseInv !== nextPhaseInv ? `، وإلى ${Math.round(fullPhaseInv).toLocaleString('en-US')} بعد اكتمال الطوارئ.` : '.');
  }

  const isDebtDiverted = health.debtPlan?.decision === 'all';
  const isDebtHalfDiverted = health.debtPlan?.decision === 'half';
  let netInvestFirst = firstPhaseInv;
  if (isDebtDiverted) netInvestFirst = 0;
  else if (isDebtHalfDiverted) netInvestFirst = Math.round(firstPhaseInv * 0.5);
  const amountsBase = isDebtDiverted ? firstPhaseInv : netInvestFirst;

  const distAmounts = distributeTotal(amountsBase, [
    { key: 'fi', val: amountsBase * fiPortion },
    { key: 'core', val: amountsBase * corePortion },
    { key: 'gold', val: amountsBase * goldPortion },
    { key: 'sat', val: amountsBase * satPortion }
  ]);
  const amtFI = distAmounts.find((x) => x.key === 'fi')?.amount ?? 0;
  const amtCore = distAmounts.find((x) => x.key === 'core')?.amount ?? 0;
  const amtGold = distAmounts.find((x) => x.key === 'gold')?.amount ?? 0;
  const amtSat = distAmounts.find((x) => x.key === 'sat')?.amount ?? 0;

  const distSat = distributeTotal(amtSat, [
    { key: 'secDef', val: amtSat * (secDefPortion / (satPortion || 1)) },
    { key: 'secTech', val: amtSat * (secTechPortion / (satPortion || 1)) }
  ]);
  const amtSecDef = distSat.find((x) => x.key === 'secDef')?.amount ?? 0;
  const amtSecTech = distSat.find((x) => x.key === 'secTech')?.amount ?? 0;

  const distPcts = distributePercentages(100, [
    { key: 'fi', val: fiPortion * 100 },
    { key: 'core', val: corePortion * 100 },
    { key: 'gold', val: goldPortion * 100 },
    { key: 'sat', val: satPortion * 100 }
  ]);

  const simYears = cfg.horizonYearsMap[q9] || 5;
  const simMonths = simYears * 12;
  const r_m = Math.pow(1 + expectedReturnNominal / 100, 1 / 12) - 1;
  let totalDeposited = 0;
  let futureValueNominal = 0;
  let cashPurchasingPower = 0;

  for (let m = 0; m < simMonths; m++) {
    let monthlyDep = fullPhaseInv;
    if (health.simulation?.phases) {
      let accum = 0;
      for (const p of health.simulation.phases) {
        if (p.months === 'مستمر' || (m >= accum && m < accum + (p.months as number))) {
          monthlyDep = p.invAmount;
          break;
        }
        accum += p.months as number;
      }
    }
    if (health.debtPlan?.fastMonths && m < health.debtPlan.fastMonths) {
      monthlyDep = Math.max(0, monthlyDep - health.debtPlan.extraPayment);
    }
    totalDeposited += monthlyDep;
    futureValueNominal = futureValueNominal * (1 + r_m) + monthlyDep;
    cashPurchasingPower += monthlyDep / Math.pow(1 + inflation / 100, (simMonths - m) / 12);
  }
  const futureValueReal = futureValueNominal / Math.pow(1 + inflation / 100, simYears);

  return {
    skipped: false,
    Stol, cap, S_score, investorType, E_star, selectedMethod, wantGold, goldShare: g,
    expectedReturnNominal, expectedReturnReal,
    isShortHorizon: q9 === 'under_3',
    isDebtDiverted, isDebtHalfDiverted,
    firstPhaseInv, nextPhaseInv, fullPhaseInv, increaseNote, growthName,
    amountsBase,
    amounts: { fi: amtFI, core: amtCore, gold: amtGold, sat: amtSat, secDef: amtSecDef, secTech: amtSecTech },
    percentages: {
      fi: distPcts.find((x) => x.key === 'fi')?.pct ?? 0,
      core: distPcts.find((x) => x.key === 'core')?.pct ?? 0,
      gold: distPcts.find((x) => x.key === 'gold')?.pct ?? 0,
      sat: distPcts.find((x) => x.key === 'sat')?.pct ?? 0
    },
    longTermSim: { years: simYears, totalDeposited, futureValueNominal, futureValueReal, cashPurchasingPower }
  };
}

export function computeNewInstallment(health: FinancialHealthResult, rawInst: number | string) {
  const installment = Number(rawInst) || 0;
  if (installment <= 0) return null;
  const newN = health.N_prime + installment;
  const newS = health.Y - newN - health.W;
  const newDti = health.Y > 0 ? ((health.inputs.installments + installment) / health.Y) * 100 : 0;
  return { installment, newN, newS, newDti, isPossible: newS >= 0 };
}
