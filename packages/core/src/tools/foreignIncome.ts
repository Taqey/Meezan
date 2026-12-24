import { roundMoney } from '../money/roundMoney';

interface Input { amount: number; rateToday: number; months: number; currencyRisePercent: number; poundReturn: number; foreignReturn: number }

/** Keep the foreign currency or change it today and save in pounds. A positive difference means keeping it is better. */
export function foreignIncome({ amount, rateToday, months, currencyRisePercent, poundReturn, foreignReturn }: Input) {
  const kept = 1 + (foreignReturn * months) / 1200;
  const today = amount * rateToday;
  const keepEnd = today * kept * (1 + currencyRisePercent / 100) ** (months / 12);
  const changeEnd = today * (1 + (poundReturn * months) / 1200);
  return {
    today: roundMoney(today), keepEnd: roundMoney(keepEnd), changeEnd: roundMoney(changeEnd), difference: roundMoney(keepEnd - changeEnd),
    riseNeeded: roundMoney((((1 + (poundReturn * months) / 1200) / kept) ** (12 / months) - 1) * 100),
  };
}
