import type { EmergencyFundResult } from './EmergencyFundResult';
import type { EmergencyFundInput } from './EmergencyFundInput';
import { emergencyMonths } from './emergencyMonths';
import { emergencyShare } from './emergencyShare';
import { roundMoney } from './roundMoney';
import { roundTo50 } from './roundTo50';

export function emergencyFund(input: EmergencyFundInput): EmergencyFundResult {
  const { incomeKinds, dependants, hasSecondIncome, essentials, monthlyReserve, saved } = input;
  const surplus = Math.max(0, input.surplus);
  const months = emergencyMonths(incomeKinds, dependants, hasSecondIncome);
  const monthlyNeed = roundMoney(essentials + monthlyReserve);
  const target = roundMoney(monthlyNeed * months);
  const share = emergencyShare(saved, target, monthlyNeed);
  const missing = Math.max(0, target - saved);
  const suggestedTransfer = roundMoney(Math.min(roundTo50(surplus * share), surplus, missing));
  return {
    months,
    monthlyNeed,
    target,
    share,
    suggestedTransfer,
    monthsToFinish: suggestedTransfer > 0 ? Math.ceil(missing / suggestedTransfer) : undefined,
  };
}
