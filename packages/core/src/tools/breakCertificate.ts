import type { BreakCertificateInput } from './BreakCertificateInput';
import { roundMoney } from '../money/roundMoney';

/** Simple return to the maturity date both ways. A positive difference means breaking is better. rateNeeded is the new return that makes both equal. */
export function breakCertificate({ amount, rate, monthsLeft, refund, newRate }: BreakCertificateInput) {
  const keepGain = (amount * rate * monthsLeft) / 1200;
  const breakGain = refund * (1 + (newRate * monthsLeft) / 1200) - amount;
  const rateNeeded = refund > 0 && monthsLeft > 0 ? roundMoney((((amount + keepGain) / refund - 1) * 1200) / monthsLeft) : undefined;
  return { keepGain: roundMoney(keepGain), breakGain: roundMoney(breakGain), difference: roundMoney(breakGain - keepGain), lost: roundMoney(amount - refund), rateNeeded };
}
