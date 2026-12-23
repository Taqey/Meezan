import type { EffectiveYearlyRateInput } from './EffectiveYearlyRateInput';
import { internalYearlyRate } from './internalYearlyRate';

/** The stated rate, or the one hidden in the cash price and the number of payments. 0 when nothing is known. */
export function effectiveYearlyRate({ amount, everyMonths, yearlyRate, cashPrice, paymentsTotal }: EffectiveYearlyRateInput): number {
  if (yearlyRate) return yearlyRate;
  if (!cashPrice || !paymentsTotal) return 0;
  return internalYearlyRate(cashPrice, amount, paymentsTotal) / Math.max(1, everyMonths);
}
