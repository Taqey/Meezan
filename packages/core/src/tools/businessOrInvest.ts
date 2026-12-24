import { roundMoney } from '../money/roundMoney';

interface Input { capital: number; buyPrice: number; sellPrice: number; fixedCosts: number; ownWage: number; returnPercent: number }

/**
 * Nobody knows the sales of a business before it opens, so the answer is what it must sell in a month.
 * The owner's own work is a cost too; without it a business looks better than it is. Null when each sale loses money.
 */
export function businessOrInvest({ capital, buyPrice, sellPrice, fixedCosts, ownWage, returnPercent }: Input) {
  const margin = sellPrice > 0 ? 1 - buyPrice / sellPrice : 0;
  const invested = (capital * returnPercent) / 1200;
  if (margin <= 0) return { invested: roundMoney(invested), salesToCover: null, salesToWin: null };
  return { invested: roundMoney(invested), salesToCover: roundMoney((fixedCosts + ownWage) / margin), salesToWin: roundMoney((fixedCosts + ownWage + invested) / margin) };
}
