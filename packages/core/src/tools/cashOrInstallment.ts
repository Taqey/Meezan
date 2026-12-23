import type { CashOrInstallmentInput } from './CashOrInstallmentInput';
import { internalYearlyRate } from '../money/internalYearlyRate';
import { roundMoney } from '../money/roundMoney';

/** extraCost is negative when paying over time is cheaper than cash. */
export function cashOrInstallment({ price, down, payment, months }: CashOrInstallmentInput) {
  const totalPaid = down + payment * months;
  return {
    totalPaid: roundMoney(totalPaid),
    extraCost: roundMoney(totalPaid - price),
    yearlyRate: roundMoney(internalYearlyRate(price - down, payment, months)),
  };
}
