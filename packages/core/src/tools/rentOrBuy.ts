import type { RentOrBuyInput } from './RentOrBuyInput';
import { roundMoney } from '../money/roundMoney';

/** One year both ways. A positive difference means renting and investing the price is better. */
export function rentOrBuy({ price, monthlyRent, growthPercent, returnPercent }: RentOrBuyInput) {
  const buyGain = monthlyRent * 12 + (price * growthPercent) / 100;
  const rentGain = (price * returnPercent) / 100;
  return {
    buyGain: roundMoney(buyGain),
    rentGain: roundMoney(rentGain),
    difference: roundMoney(rentGain - buyGain),
    rentYield: price > 0 ? roundMoney((monthlyRent * 1200) / price) : 0,
  };
}
