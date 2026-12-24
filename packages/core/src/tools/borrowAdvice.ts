import type { BorrowAdviceInput } from './BorrowAdviceInput';
import type { BorrowAdviceResult } from './BorrowAdviceResult';
import { roundMoney } from '../money/roundMoney';

const SAFE_LOAD = 36;

/** What the money is for decides the advice. It is advice only: nothing is refused. */
export function borrowAdvice({ purpose, price, borrow, income, monthlyReserve, surplus, freeSavings, emergencyFund }: BorrowAdviceInput): BorrowAdviceResult {
  const missing = Math.max(0, price - freeSavings);
  const loadPercent = borrow && income > 0 ? roundMoney(((monthlyReserve + borrow.monthly) / income) * 100) : undefined;
  const isHeavy = (loadPercent ?? 0) > SAFE_LOAD;
  const advice = (): BorrowAdviceResult['advice'] => {
    if (purpose === 'extra') return 'avoid';
    if (missing === 0) return 'fromSavings';
    if (purpose === 'need') return emergencyFund >= price ? 'fromEmergency' : 'leastCost';
    return borrow && borrow.extraCost <= 0 && !isHeavy ? 'either' : 'wait';
  };
  return { advice: advice(), monthsToSave: missing === 0 ? 0 : surplus > 0 ? Math.ceil(missing / surplus) : undefined, loadPercent, isHeavy };
}
