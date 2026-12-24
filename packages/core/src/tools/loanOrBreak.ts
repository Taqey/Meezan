import { roundMoney } from '../money/roundMoney';

interface Input { need: number; certificateRate: number; loanRate: number; months: number; penaltyPercent: number }

/** What the money costs until the loan ends. A positive difference means breaking costs less. */
export function loanOrBreak({ need, certificateRate, loanRate, months, penaltyPercent }: Input) {
  const loanCost = (need * loanRate * months) / 1200;
  const breakCost = (need * penaltyPercent) / 100 + (need * certificateRate * months) / 1200;
  return { loanCost: roundMoney(loanCost), breakCost: roundMoney(breakCost), difference: roundMoney(loanCost - breakCost) };
}
