import type { Bucket } from '../contracts/assistant/Bucket';
import type { RiskBand } from '../contracts/assistant/RiskBand';
import type { AssessmentAnswers } from './AssessmentAnswers';
import type { InvestmentPlanInput } from './InvestmentPlanInput';
import type { InvestmentPlanResult } from './InvestmentPlanResult';
import { roundTo50 } from '../money/roundTo50';
import { allocateBuckets } from './allocateBuckets';
import { measureCapacity } from './measureCapacity';
import { DEBT_RATES } from './DEBT_RATES';
import { planWarning } from './planWarning';
import { realReturn } from './realReturn';

/** Willingness from the seven situations, capped by the capacity of the situation, turned into shares by bucket. */
export function investmentPlan(input: InvestmentPlanInput): InvestmentPlanResult {
  const { answers, usualSurplus, returns } = input;
  const tolerance = (situations(answers).reduce((sum, points) => sum + points, 0) / 70) * 100;
  const { capacity, reasons } = measureCapacity(input);
  const score = Math.round(Math.min(tolerance, capacity));
  const band = bandOf(score);

  const suggestedMonthly = suggestMonthly(input);
  const monthly = input.monthly ?? suggestedMonthly;
  const { code, shares } = allocateBuckets({ plan: input, band, score, monthlyMoney: Math.max(monthly, usualSurplus) });
  const allocations = (Object.entries(shares) as [Bucket, number][])
    .filter(([, percent]) => percent > 0)
    .map(([bucket, percent]) => ({ bucket, percent: Math.round(percent * 10) / 10 }));
  const nominalReturn = allocations.reduce((sum, { bucket, percent }) => sum + (percent * returns[bucket]) / 100, 0);

  return {
    band,
    tolerance: Math.round(tolerance),
    capacity,
    score,
    capacityReasons: reasons,
    ruleCode: code,
    allocations,
    suggestedMonthly,
    monthly,
    canPickStocks: answers.s3 === 10 && answers.tm === 'self',
    stocksPercent: allocations.filter(({ bucket }) => bucket === 'core' || bucket === 'sat').reduce((sum, { percent }) => sum + percent, 0),
    nominalReturn,
    realReturn: realReturn(nominalReturn, input.inflation),
    warning: planWarning(input),
  };
}

function situations({ s1, s2, s3, s4, s5, s6, s7 }: AssessmentAnswers): number[] {
  return [s1, s2, s3, s4, s5, s6, s7];
}

function bandOf(score: number): RiskBand {
  if (score <= 33) return 'conservative';
  return score <= 66 ? 'balanced' : 'growth';
}

/** What is left after the emergency fund's part, then after the debt's part. */
function suggestMonthly({ usualSurplus, emergencyShare, topDebtRate }: InvestmentPlanInput): number {
  const free = roundTo50(Math.max(0, usualSurplus) * (1 - emergencyShare));
  const debtShare = topDebtRate > DEBT_RATES.high ? 1 : topDebtRate >= DEBT_RATES.costly ? 0.5 : 0;
  return roundTo50(free * (1 - debtShare));
}
