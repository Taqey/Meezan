import { roundMoney } from '../money/roundMoney';

interface Input { fuel: number; upkeep: number; yearlyFees: number }

/** What a car takes in cash every month. The value it loses is left out: there is no figure for it in Egypt that can be trusted. */
export function carMonthlyCost({ fuel, upkeep, yearlyFees }: Input) {
  const monthly = fuel + upkeep + yearlyFees / 12;
  return { feesMonthly: roundMoney(yearlyFees / 12), monthly: roundMoney(monthly), yearly: roundMoney(monthly * 12) };
}
