import { roundMoney } from '../money/roundMoney';
import { carMonthlyCost } from './carMonthlyCost';

interface Input { price: number; monthlyTake: number; commissionPercent: number; fuel: number; upkeep: number; yearlyFees: number; depreciationPercent: number; returnPercent: number }

/** The real month of a car that carries passengers, against investing its price without working. */
export function carForWork({ monthlyTake, commissionPercent, returnPercent, ...car }: Input) {
  const cost = carMonthlyCost(car).monthly;
  const commission = (monthlyTake * commissionPercent) / 100;
  const net = monthlyTake - commission - cost;
  const invested = (car.price * returnPercent) / 1200;
  return { commission: roundMoney(commission), cost, net: roundMoney(net), invested: roundMoney(invested), forYourWork: roundMoney(net - invested) };
}
