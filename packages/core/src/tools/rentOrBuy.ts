import type { RentOrBuyInput } from './RentOrBuyInput';
import { roundMoney } from '../money/roundMoney';

/** One year both ways. Nobody knows how much a home will rise, so the answer is the yearly rise that makes both equal: above it buying wins. */
export function rentOrBuy({ price, monthlyRent, returnPercent }: RentOrBuyInput) {
  const rentYield = price > 0 ? (monthlyRent * 1200) / price : 0;
  return {
    rentSaved: roundMoney(monthlyRent * 12),
    rentGain: roundMoney((price * returnPercent) / 100),
    rentYield: roundMoney(rentYield),
    growthNeeded: roundMoney(returnPercent - rentYield),
  };
}
