import { roundMoney } from './roundMoney';

/** At most 30% of income, and never what is needed to keep 20% saved. */
export function extrasLimit(income: number, essentialsNeed: number): number {
  return roundMoney(Math.max(0, Math.min(income * 0.3, income * 0.8 - essentialsNeed)));
}
