import { roundMoney } from '../money/roundMoney';

interface Input { need: number; certificate: number; refund: number; certificateRate: number; loanRate: number; months: number }

/**
 * What the money costs until the loan is repaid in one go. refund is what the bank gives back for the whole certificate today; only the part that is needed is broken.
 * A positive difference means breaking costs less. Null when the certificate does not cover the need.
 */
export function loanOrBreak({ need, certificate, refund, certificateRate, loanRate, months }: Input) {
  if (!(refund > 0) || need > refund) return null;
  const broken = (need * certificate) / refund;
  const loanCost = (need * loanRate * months) / 1200;
  const breakCost = broken - need + (broken * certificateRate * months) / 1200;
  return { broken: roundMoney(broken), loanCost: roundMoney(loanCost), breakCost: roundMoney(breakCost), difference: roundMoney(loanCost - breakCost) };
}
