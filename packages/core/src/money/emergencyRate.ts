import type { IncomeKind } from '../contracts/account/IncomeKind';
import type { EmergencyFact } from '../contracts/money/EmergencyFact';

const IRREGULAR_POINTS = 5;
const IRREGULAR_MONTHS = 3;

/** Percent of the income while the fund fills: 20, 15, 10, then 5, and 5 more for irregular income below three months. */
export function emergencyRate(incomeKinds: IncomeKind[], saved: number, target: number, monthlyNeed: number): { percent: number; facts: EmergencyFact[] } {
  if (saved >= target) return { percent: 0, facts: [] };
  const [percent, fact]: [number, EmergencyFact] =
    saved < monthlyNeed ? [20, 'underMonth'] : saved * 3 < target ? [15, 'underThird'] : saved * 3 < target * 2 ? [10, 'underTwoThirds'] : [5, 'nearlyFull'];
  const irregular = incomeKinds.length > 0 && !incomeKinds.includes('salary') && saved < monthlyNeed * IRREGULAR_MONTHS;
  return irregular ? { percent: percent + IRREGULAR_POINTS, facts: [fact, 'irregular'] } : { percent, facts: [fact] };
}
