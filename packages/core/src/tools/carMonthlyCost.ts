import { roundMoney } from '../money/roundMoney';

interface Input { price: number; depreciationPercent: number; fuel: number; upkeep: number; yearlyFees: number }

/** What a car takes every month, with the value it loses. */
export function carMonthlyCost({ price, depreciationPercent, fuel, upkeep, yearlyFees }: Input) {
  const running = fuel + upkeep + yearlyFees / 12;
  const lostValue = (price * depreciationPercent) / 1200;
  return { running: roundMoney(running), lostValue: roundMoney(lostValue), monthly: roundMoney(running + lostValue), yearly: roundMoney((running + lostValue) * 12) };
}
