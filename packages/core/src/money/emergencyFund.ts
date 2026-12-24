import type { EmergencyFundResult } from './EmergencyFundResult';
import type { EmergencyFundInput } from './EmergencyFundInput';
import { emergencyMonths } from './emergencyMonths';
import { emergencyRate } from './emergencyRate';
import { roundMoney } from './roundMoney';

/** The usual surplus is a fifth of the income, so 20% of the income is all of it. */
const FULL_RATE = 20;

export function emergencyFund({ incomeKinds, dependants, hasSecondIncome, essentials, monthlyReserve, usualIncome, saved }: EmergencyFundInput): EmergencyFundResult {
  const months = emergencyMonths(incomeKinds, dependants, hasSecondIncome);
  // Someone who spends little or nothing on essentials still needs a cushion: never less than one month of income.
  const target = roundMoney(Math.max((essentials + monthlyReserve) * months, usualIncome));
  const monthlyNeed = roundMoney(target / months);
  return { months, monthlyNeed, target, share: Math.min(1, emergencyRate(incomeKinds, saved, target, monthlyNeed).percent / FULL_RATE) };
}
