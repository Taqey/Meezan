import { roundMoney } from '../money/roundMoney';

interface Input { yearlyFees: number; growthPercent: number; yearsUntil: number; yearsOfStudy: number }

/** Fees are paid at the start of each school year. The monthly amount is the smallest equal one that has every payment ready in time. */
export function educationCost({ yearlyFees, growthPercent, yearsUntil, yearsOfStudy }: Input) {
  const fees = Array.from({ length: yearsOfStudy }, (_, i) => yearlyFees * (1 + growthPercent / 100) ** (yearsUntil + i));
  const dueNow = yearsUntil === 0 ? (fees[0] ?? 0) : 0;
  let [saved, monthly] = [0, 0];
  fees.forEach((fee, i) => {
    const months = (yearsUntil + i) * 12;
    if (months === 0) return;
    saved += fee;
    monthly = Math.max(monthly, saved / months);
  });
  return { total: roundMoney(fees.reduce((sum, fee) => sum + fee, 0)), first: roundMoney(fees[0] ?? 0), last: roundMoney(fees.at(-1) ?? 0), dueNow: roundMoney(dueNow), monthly: roundMoney(monthly) };
}
