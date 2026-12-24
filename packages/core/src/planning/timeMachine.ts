import { roundMoney } from '../money/roundMoney';

interface Input { amount: number; values: readonly number[] }

/** An amount put in at the first price and still there at the last. Null without two prices. */
export function timeMachine({ amount, values }: Input) {
  const [first, last] = [values[0], values.at(-1)];
  if (values.length < 2 || !first || last === undefined) return null;
  const now = (amount * last) / first;
  return { now: roundMoney(now), gain: roundMoney(now - amount), changePercent: roundMoney((last / first - 1) * 100), lowest: roundMoney((amount * Math.min(...values)) / first) };
}
