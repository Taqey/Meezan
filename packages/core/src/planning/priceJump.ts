import { roundMoney } from '../money/roundMoney';

interface Input { income: number; essentials: number; extras: number; monthlyReserve: number; cash: number; jumpPercent: number }

/** Prices rise while income and instalments stay as they are. */
export function priceJump({ income, essentials, extras, monthlyReserve, cash, jumpPercent }: Input) {
  const more = ((essentials + extras) * jumpPercent) / 100;
  const before = income - essentials - extras - monthlyReserve;
  const worth = cash / (1 + jumpPercent / 100);
  return { more: roundMoney(more), before: roundMoney(before), after: roundMoney(before - more), cashWorth: roundMoney(worth) };
}
