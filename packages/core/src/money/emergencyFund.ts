import type { EmergencyFundResult } from './EmergencyFundResult';
import type { EmergencyFundInput } from './EmergencyFundInput';
import { emergencyMonths } from './emergencyMonths';
import { emergencyRate } from './emergencyRate';
import { roundMoney } from './roundMoney';

/** The usual surplus is a fifth of the income, so 20% of the income is all of it. */
const FULL_RATE = 20;

export function emergencyFund({ incomeKinds, dependants, hasSecondIncome, essentials, monthlyReserve, saved }: EmergencyFundInput): EmergencyFundResult {
  const months = emergencyMonths(incomeKinds, dependants, hasSecondIncome);
  const monthlyNeed = roundMoney(essentials + monthlyReserve);
  const target = roundMoney(monthlyNeed * months);
  return { months, monthlyNeed, target, share: Math.min(1, emergencyRate(incomeKinds, saved, target, monthlyNeed).percent / FULL_RATE) };
}
