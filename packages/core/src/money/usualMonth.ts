import type { UsualMonthResult } from './UsualMonthResult';
import type { UsualMonthInput } from './UsualMonthInput';
import { extrasLimit } from './extrasLimit';
import { roundMoney } from './roundMoney';

export function usualMonth({ usualIncome, essentials, monthlyReserve }: UsualMonthInput): UsualMonthResult {
  const need = essentials + monthlyReserve;
  const limit = extrasLimit(usualIncome, need);
  const surplus = roundMoney(usualIncome - need - limit);
  return { extrasLimit: limit, surplus, shortfall: Math.max(0, -surplus) };
}
