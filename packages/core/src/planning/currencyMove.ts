import { roundMoney } from '../money/roundMoney';

interface Input { foreignSavings: number; poundSavings: number; movePercent: number }

/** The foreign currency becomes dearer (above 0) or cheaper. Pounds then buy less or more of what is priced in it. */
export function currencyMove({ foreignSavings, poundSavings, movePercent }: Input) {
  const move = movePercent / 100;
  return { foreignChange: roundMoney(foreignSavings * move), poundBuysPercent: roundMoney((1 / (1 + move) - 1) * 100), poundWorth: roundMoney(poundSavings / (1 + move)) };
}
