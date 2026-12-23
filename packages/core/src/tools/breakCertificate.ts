import type { BreakCertificateInput } from './BreakCertificateInput';
import { roundMoney } from '../money/roundMoney';

/** Simple return to the maturity date both ways. A positive difference means breaking is better. */
export function breakCertificate({ amount, rate, monthsLeft, penaltyPercent, newRate }: BreakCertificateInput) {
  const keepGain = (amount * rate * monthsLeft) / 1200;
  const breakGain = amount * (1 - penaltyPercent / 100) * (1 + (newRate * monthsLeft) / 1200) - amount;
  return { keepGain: roundMoney(keepGain), breakGain: roundMoney(breakGain), difference: roundMoney(breakGain - keepGain) };
}
