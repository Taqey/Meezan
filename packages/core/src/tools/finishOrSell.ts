import { roundMoney } from '../money/roundMoney';

interface Input { priceNow: number; finishingCost: number; priceFinished: number; monthlyRent: number; growthPercent: number; returnPercent: number; years: number }

/** Finish and rent out, or sell as it is and invest the price with the cost of finishing. A positive difference means finishing is better. */
export function finishOrSell({ priceNow, finishingCost, priceFinished, monthlyRent, growthPercent, returnPercent, years }: Input) {
  const rents = monthlyRent * 12 * years;
  const finishEnd = priceFinished * (1 + growthPercent / 100) ** years + rents;
  const sellEnd = (priceNow + finishingCost) * (1 + returnPercent / 100) ** years;
  return { finishEnd: roundMoney(finishEnd), sellEnd: roundMoney(sellEnd), difference: roundMoney(finishEnd - sellEnd), rents: roundMoney(rents) };
}
