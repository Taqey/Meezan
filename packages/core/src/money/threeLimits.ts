import type { ThreeLimitsResult } from './ThreeLimitsResult';
import type { ThreeLimitsInput } from './ThreeLimitsInput';
import { extrasLimit } from './extrasLimit';
import { roundMoney } from './roundMoney';

/** The 50/30/20 guard: saving at least 20%, extras at most 30%, essentials take what they need up to 80%. */
export function threeLimits(input: ThreeLimitsInput): ThreeLimitsResult {
  const { income, essentialsSpent, extrasSpent, monthlyReserve } = input;
  const essentialsNeed = roundMoney(essentialsSpent + monthlyReserve);
  const limit = extrasLimit(income, essentialsNeed);
  return {
    income,
    essentialsNeed,
    essentialsSpent,
    extrasSpent,
    extrasLimit: limit,
    savingsExpected: roundMoney(Math.max(0, income - essentialsNeed - extrasSpent)),
    savingsTarget: roundMoney(income * 0.2),
  };
}
