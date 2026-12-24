import { roundMoney } from '../money/roundMoney';

interface Input { priceNow: number; finishingCost: number; priceFinished: number; monthlyRent: number; returnPercent: number; years: number }

/**
 * Finish and rent out, or sell as it is and invest the price with the cost of finishing. Each year's rent is invested at the same return, as the sale money is.
 * growthNeeded is the yearly rise of the finished price that makes both equal: above it finishing wins. Null when the rents alone are enough.
 */
export function finishOrSell({ priceNow, finishingCost, priceFinished, monthlyRent, returnPercent, years }: Input) {
  const rate = returnPercent / 100;
  const sellEnd = (priceNow + finishingCost) * (1 + rate) ** years;
  const rentsEnd = monthlyRent * 12 * (rate > 0 ? ((1 + rate) ** years - 1) / rate : years);
  const missing = sellEnd - rentsEnd;
  const growthNeeded = missing > 0 && priceFinished > 0 ? roundMoney(((missing / priceFinished) ** (1 / years) - 1) * 100) : null;
  return { sellEnd: roundMoney(sellEnd), rentsEnd: roundMoney(rentsEnd), growthNeeded };
}
