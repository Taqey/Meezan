import type { AllocationSlice } from '../types/AllocationSlice';
import type { AssistantAssessmentInput } from '../types/AssistantAssessmentInput';
import type { AssistantPlanResult } from '../types/AssistantPlanResult';
import { calculateDtiStatus } from './calculateDtiStatus';
import { calculateFisherRealReturn } from './calculateFisherRealReturn';

export function evaluateAssistantPlan(
  input: AssistantAssessmentInput
): AssistantPlanResult {
  const inflation = input.inflationRate ?? 0.2;
  const totalOutflow =
    Math.max(0, input.essentialExpensesEgp) +
    Math.max(0, input.variableExpensesEgp) +
    Math.max(0, input.monthlyInstallmentsEgp);
  const monthlySurplusEgp = Math.max(0, input.monthlyNetIncomeEgp - totalOutflow);
  const dti = calculateDtiStatus(input.monthlyInstallmentsEgp, input.monthlyNetIncomeEgp);

  let emergencyMonths =
    input.incomeStability === 'stable' ? 3 : input.incomeStability === 'moderate' ? 4 : 9;
  if (input.supportsFamily) emergencyMonths = Math.max(emergencyMonths, 6);
  if (input.soleBreadwinner && input.supportsFamily) emergencyMonths += 3;
  const emergencyTargetMonths = Math.min(12, emergencyMonths);

  const essentialBase = Math.max(1, input.essentialExpensesEgp + input.monthlyInstallmentsEgp);
  const emergencyTargetEgp = essentialBase * emergencyTargetMonths;
  const emergencyCoveragePercent = Math.min(
    100,
    (Math.max(0, input.emergencyCashEgp) / emergencyTargetEgp) * 100
  );

  const rawBehavioral = input.behavioralScores.reduce((sum, s) => sum + s, 0);
  const stolScore = Math.round(Math.min(100, Math.max(0, (rawBehavioral / 70) * 100)));

  let capacityCap = 100;
  if (
    input.incomeStability === 'variable' ||
    (input.soleBreadwinner && input.supportsFamily) ||
    input.age >= 55 ||
    input.horizon === '2to3' ||
    input.horizon === '3to5' ||
    emergencyCoveragePercent < 25
  ) {
    capacityCap = 66;
  }
  if (input.liquidityNeed === 'certain' || input.horizon === 'lt2') {
    capacityCap = 33;
  }
  const finalRiskScore = Math.min(stolScore, capacityCap);

  const goldPct =
    input.goldPreference === 'none'
      ? 0
      : finalRiskScore <= 33
      ? 10
      : finalRiskScore <= 66
      ? 7.5
      : 5;

  const buildSlice = (
    key: AllocationSlice['key'],
    labelAr: string,
    labelEn: string,
    percent: number
  ): AllocationSlice => ({
    key,
    labelAr,
    labelEn,
    percent,
    monthlyEgp: Math.round((monthlySurplusEgp * percent) / 100),
  });

  if (input.monthlyNetIncomeEgp <= totalOutflow) {
    return {
      monthlySurplusEgp: 0,
      dtiPercent: dti.ratioPercent,
      dtiStatus: dti.status,
      emergencyTargetMonths,
      emergencyTargetEgp,
      emergencyCoveragePercent,
      stolScore,
      capacityCap,
      finalRiskScore,
      scenarioKey: 'deficit',
      ruleNameAr: 'خطة معالجة العجز الشهري',
      ruleNameEn: 'Monthly Deficit Recovery',
      expectedNominalReturn: 0,
      expectedRealReturn: calculateFisherRealReturn(0, inflation),
      allocations: [],
    };
  }

  if (input.emergencyCashEgp < essentialBase) {
    return {
      monthlySurplusEgp,
      dtiPercent: dti.ratioPercent,
      dtiStatus: dti.status,
      emergencyTargetMonths,
      emergencyTargetEgp,
      emergencyCoveragePercent,
      stolScore,
      capacityCap,
      finalRiskScore,
      scenarioKey: 'critical_emergency',
      ruleNameAr: 'خطة الطوارئ الحرجة (أمان 100%)',
      ruleNameEn: 'Critical Emergency Shield (100% Cash)',
      expectedNominalReturn: 0.22,
      expectedRealReturn: calculateFisherRealReturn(0.22, inflation),
      allocations: [
        buildSlice('money_market', 'صناديق نقدية آمنة للطوارئ', 'Money Market Emergency Fund', 100),
      ],
    };
  }

  if (input.highInterestDebtEgp > 0 && input.highInterestAprPercent > 23) {
    return {
      monthlySurplusEgp,
      dtiPercent: dti.ratioPercent,
      dtiStatus: dti.status,
      emergencyTargetMonths,
      emergencyTargetEgp,
      emergencyCoveragePercent,
      stolScore,
      capacityCap,
      finalRiskScore,
      scenarioKey: 'high_debt',
      ruleNameAr: 'خطة سداد الديون عالية الفائدة أولاً',
      ruleNameEn: 'High-Interest Debt Payoff First',
      expectedNominalReturn: input.highInterestAprPercent / 100,
      expectedRealReturn: calculateFisherRealReturn(input.highInterestAprPercent / 100, inflation),
      allocations: [
        buildSlice('money_market', 'سداد إضافي للدين عالي الفائدة', 'Guaranteed Debt Payoff', 100),
      ],
    };
  }

  if (input.liquidityNeed === 'certain' || input.horizon === 'lt2') {
    const mm = 100 - goldPct;
    return {
      monthlySurplusEgp,
      dtiPercent: dti.ratioPercent,
      dtiStatus: dti.status,
      emergencyTargetMonths,
      emergencyTargetEgp,
      emergencyCoveragePercent,
      stolScore,
      capacityCap,
      finalRiskScore,
      scenarioKey: 'short_horizon',
      ruleNameAr: 'خطة حفظ رأس المال (أفق قصير)',
      ruleNameEn: 'Capital Preservation (Short Horizon)',
      expectedNominalReturn: 0.23,
      expectedRealReturn: calculateFisherRealReturn(0.23, inflation),
      allocations: [
        buildSlice('money_market', 'صناديق نقدية وعائد ثابت', 'Money Market & Fixed Income', mm),
        ...(goldPct > 0
          ? [buildSlice('gold', 'ذهب للتحوط ضد التضخم', 'Gold Inflation Hedge', goldPct)]
          : []),
      ],
    };
  }

  if (monthlySurplusEgp < 3000) {
    const mm = 40 - goldPct;
    return {
      monthlySurplusEgp,
      dtiPercent: dti.ratioPercent,
      dtiStatus: dti.status,
      emergencyTargetMonths,
      emergencyTargetEgp,
      emergencyCoveragePercent,
      stolScore,
      capacityCap,
      finalRiskScore,
      scenarioKey: 'simplified_balanced',
      ruleNameAr: 'الخطة المبسطة بصندوق متوازن واحد',
      ruleNameEn: 'Simplified Single Balanced Fund',
      expectedNominalReturn: 0.27,
      expectedRealReturn: calculateFisherRealReturn(0.27, inflation),
      allocations: [
        buildSlice('balanced', 'صندوق متوازن (إعادة توازن تلقائية)', 'Balanced Fund', 60),
        buildSlice('money_market', 'صناديق نقدية', 'Money Market', mm),
        ...(goldPct > 0 ? [buildSlice('gold', 'ذهب عيار 21 / صناديق ذهب', 'Gold Hedge', goldPct)] : []),
      ],
    };
  }

  if (input.age >= 50 || finalRiskScore <= 33) {
    const cashPct = input.age >= 60 ? 65 : 55;
    const balancedPct = 100 - cashPct - goldPct;
    return {
      monthlySurplusEgp,
      dtiPercent: dti.ratioPercent,
      dtiStatus: dti.status,
      emergencyTargetMonths,
      emergencyTargetEgp,
      emergencyCoveragePercent,
      stolScore,
      capacityCap,
      finalRiskScore,
      scenarioKey: 'pre_retirement',
      ruleNameAr: input.age >= 60 ? 'خطة حفظ الثروة (60+)' : 'خطة تحوط ما قبل التقاعد (50+)',
      ruleNameEn: input.age >= 60 ? 'Wealth Preservation (60+)' : 'Pre-Retirement Hedge (50+)',
      expectedNominalReturn: 0.26,
      expectedRealReturn: calculateFisherRealReturn(0.26, inflation),
      allocations: [
        buildSlice('money_market', 'صناديق نقدية ودخل ثابت', 'Money Market & Fixed Income', cashPct),
        buildSlice('balanced', 'صناديق متوازنة', 'Balanced Funds', balancedPct),
        ...(goldPct > 0 ? [buildSlice('gold', 'ذهب تحوط تضخم', 'Gold Hedge', goldPct)] : []),
      ],
    };
  }

  const baseRule = finalRiskScore <= 66 ? 110 : 120;
  const rawEquity = Math.min(90, Math.max(30, baseRule - input.age));
  const adjustedEquity = Math.max(20, rawEquity - goldPct);
  const corePct = Math.round(adjustedEquity * 0.7);
  const growthPct = Math.round(adjustedEquity * 0.3);
  const mmPct = Math.max(0, 100 - corePct - growthPct - goldPct);

  const nominal = 0.22 * (mmPct / 100) + 0.34 * ((corePct + growthPct) / 100) + 0.32 * (goldPct / 100);

  return {
    monthlySurplusEgp,
    dtiPercent: dti.ratioPercent,
    dtiStatus: dti.status,
    emergencyTargetMonths,
    emergencyTargetEgp,
    emergencyCoveragePercent,
    stolScore,
    capacityCap,
    finalRiskScore,
    scenarioKey: 'balanced_growth',
    ruleNameAr: `قاعدة ${baseRule} − السن (${input.age})`,
    ruleNameEn: `${baseRule} − Age (${input.age}) Rule`,
    expectedNominalReturn: nominal,
    expectedRealReturn: calculateFisherRealReturn(nominal, inflation),
    allocations: [
      buildSlice('core_equity', 'صناديق أسهم رئيسية (مؤشرات)', 'Core Equity Funds', corePct),
      buildSlice('growth_sectors', 'نمو وقطاعات مختارة', 'Growth & Sectors', growthPct),
      buildSlice('money_market', 'صناديق نقدية وعائد ثابت', 'Money Market & Fixed Income', mmPct),
      ...(goldPct > 0 ? [buildSlice('gold', 'ذهب وتحوط تضخم (WGC)', 'Gold Hedge (WGC)', goldPct)] : []),
    ],
  };
}
