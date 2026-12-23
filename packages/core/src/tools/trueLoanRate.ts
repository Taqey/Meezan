import type { TrueLoanRateInput } from './TrueLoanRateInput';
import { internalYearlyRate } from '../money/internalYearlyRate';
import { roundMoney } from '../money/roundMoney';

/** A flat rate is charged on the whole amount to the last payment; the true rate counts only what is still owed. */
export function trueLoanRate({ amount, flatRate, years, feePercent }: TrueLoanRateInput) {
  const months = years * 12;
  const payment = months > 0 ? (amount * (1 + (flatRate / 100) * years)) / months : 0;
  const fee = (amount * feePercent) / 100;
  return {
    trueRate: roundMoney(internalYearlyRate(amount - fee, payment, months)),
    payment: roundMoney(payment),
    extraPaid: roundMoney(payment * months - amount + fee),
  };
}
