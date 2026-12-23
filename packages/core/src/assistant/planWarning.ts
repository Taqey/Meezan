import type { NextStepDto } from '../contracts/assistant/NextStepDto';
import type { InvestmentPlanInput } from './InvestmentPlanInput';
import { roundTo50 } from '../money/roundTo50';
import { DEBT_RATES } from './DEBT_RATES';

/** What comes before investing. The plan is still shown under it. */
export function planWarning({ usualSurplus, topDebtRate, emergencyShare }: InvestmentPlanInput): NextStepDto | undefined {
  const fillEmergency: NextStepDto = { code: 'fillEmergency', amount: roundTo50(usualSurplus * emergencyShare) };
  if (usualSurplus < 0) return { code: 'closeGap', amount: -usualSurplus };
  if (usualSurplus === 0) return { code: 'saveAnything' };
  if (topDebtRate > DEBT_RATES.high) return { code: 'payHighDebt', rate: topDebtRate };
  if (emergencyShare === 1) return fillEmergency;
  if (topDebtRate >= DEBT_RATES.costly) return { code: 'payHighDebt', rate: topDebtRate };
  return emergencyShare > 0 ? fillEmergency : undefined;
}
