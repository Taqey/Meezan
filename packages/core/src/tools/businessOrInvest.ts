import { roundMoney } from '../money/roundMoney';

interface Input { capital: number; monthlySales: number; goodsPercent: number; fixedCosts: number; ownWage: number; returnPercent: number }

/** The owner's own work is a cost too; without it a business looks better than it is. */
export function businessOrInvest({ capital, monthlySales, goodsPercent, fixedCosts, ownWage, returnPercent }: Input) {
  const margin = 1 - goodsPercent / 100;
  const profit = monthlySales * margin - fixedCosts - ownWage;
  const invested = (capital * returnPercent) / 1200;
  return {
    profit: roundMoney(profit), invested: roundMoney(invested), difference: roundMoney(profit - invested),
    monthsToRecover: profit > 0 ? Math.ceil(capital / profit) : null,
    salesNeeded: margin > 0 ? roundMoney((fixedCosts + ownWage) / margin) : null,
  };
}
