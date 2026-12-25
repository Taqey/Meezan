import { roundMoney } from '../money/roundMoney';

interface Input { amount: number; rateToday: number; months: number; poundReturn: number; foreignReturn: number }

/** Keep the foreign currency or change it today and save in pounds. riseNeeded is the yearly rise of the currency that makes both equal: above it keeping wins. */
export function foreignIncome({ amount, rateToday, months, poundReturn, foreignReturn }: Input) {
  const today = amount * rateToday;
  const kept = 1 + (foreignReturn * months) / 1200;
  const changed = 1 + (poundReturn * months) / 1200;
  return { today: roundMoney(today), changeEnd: roundMoney(today * changed), keepEnd: roundMoney(today * kept), riseNeeded: roundMoney(((changed / kept) ** (12 / months) - 1) * 100) };
}
