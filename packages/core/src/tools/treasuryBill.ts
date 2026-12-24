import { roundMoney } from '../money/roundMoney';

interface Input { amount: number; yieldPercent: number; days: number }

/** Law 30 of 2023, article 58: 20% of the return, nothing deducted. Official text: docs/tools-sources.md. */
const TAX_PERCENT = 20;

/** A bill is bought below its face value and pays the face value at the end. The return is counted on 365 days. */
export function treasuryBill({ amount, yieldPercent, days }: Input) {
  const gain = (amount * yieldPercent * days) / 36500;
  const tax = (gain * TAX_PERCENT) / 100;
  const face = amount + gain;
  return { net: roundMoney(gain - tax), gain: roundMoney(gain), tax: roundMoney(tax), face: roundMoney(face), netYield: roundMoney(yieldPercent * (1 - TAX_PERCENT / 100)), discountRate: roundMoney(yieldPercent / (1 + (yieldPercent * days) / 36500)) };
}
