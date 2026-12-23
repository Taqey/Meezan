import type { EarlyPaymentSavingInput } from './EarlyPaymentSavingInput';
import { roundMoney } from './roundMoney';

/** Interest avoided by paying everything today. An estimate: the lender may add a fee. */
export function earlyPaymentSaving({ amount, everyMonths, paymentsLeft, yearlyRate }: EarlyPaymentSavingInput): number {
  const rate = ((yearlyRate / 100) * Math.max(1, everyMonths)) / 12;
  if (rate <= 0 || paymentsLeft <= 0) return 0;
  const worthToday = (amount * (1 - (1 + rate) ** -paymentsLeft)) / rate;
  return roundMoney(amount * paymentsLeft - worthToday);
}
