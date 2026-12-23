import type { GameyaOrSaveInput } from './GameyaOrSaveInput';
import { roundMoney } from '../money/roundMoney';

/** Assumes the payout is invested at the same return to the last month. A positive difference means the gam'eya is better. */
export function gameyaOrSave({ payment, months, turn, returnPercent }: GameyaOrSaveInput) {
  const rate = returnPercent / 1200;
  const pot = payment * months;
  const monthsInvested = months - Math.min(Math.max(1, turn), months);
  const gameyaEnd = pot * (1 + rate) ** monthsInvested;
  const aloneEnd = rate > 0 ? (payment * ((1 + rate) ** months - 1)) / rate : pot;
  return { pot, gameyaEnd: roundMoney(gameyaEnd), aloneEnd: roundMoney(aloneEnd), difference: roundMoney(gameyaEnd - aloneEnd) };
}
