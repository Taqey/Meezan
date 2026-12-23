import type { InvestmentPlanInput } from './InvestmentPlanInput';
import type { RiskCapacity } from './RiskCapacity';
import { needsMoneySoon } from './needsMoneySoon';

/** What the situation allows, whatever the person feels. The strongest reason is named. */
export function measureCapacity(input: InvestmentPlanInput): RiskCapacity {
  const { answers, stableIncome, soleBreadwinner, age, emergencyCoverage } = input;
  if (needsMoneySoon(answers)) return { capacity: 33, reasons: ['needSoon'] };
  if (answers.h < 5) return { capacity: 66, reasons: ['horizon'] };
  if (!stableIncome) return { capacity: 66, reasons: ['income'] };
  if (soleBreadwinner) return { capacity: 66, reasons: ['onlyIncome'] };
  if (age >= 55) return { capacity: 66, reasons: ['age'] };
  if (emergencyCoverage < 0.25) return { capacity: 66, reasons: ['emergency'] };
  return { capacity: 100, reasons: [] };
}
