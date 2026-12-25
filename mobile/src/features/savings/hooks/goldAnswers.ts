import type { GoldKarat } from '@meezan/core/contracts/money/GoldKarat';
import type { SavingsBody } from '@meezan/core/contracts/money/SavingsBody';
import { POUND_GRAMS, POUND_KARAT } from '@meezan/core/gold/goldPrices';
import type { Answers } from '@/components/wizard/Wizard';

/** The karat question has two answers that are not karats: gold pounds, and "I only know the amount". */
export const isWeighed = (a: Answers): boolean => a.place !== 'goldFund' && a.karat !== undefined && a.karat !== 'amount';

export function toGoldBody(a: Answers): SavingsBody {
  const place = String(a.place);
  const base = { kind: 'gold' as const, place, isForWearing: place === 'jewellery' && a.worn === 'yes' ? true : undefined };
  if (!isWeighed(a)) return { ...base, amount: Number(a.amount ?? 0) };
  const isPounds = a.karat === 'pound';
  return { ...base, amount: 0, grams: isPounds ? Number(a.pounds) * POUND_GRAMS : Number(a.grams), karat: isPounds ? POUND_KARAT : (Number(a.karat) as GoldKarat) };
}

export const toGoldAnswers = (x: SavingsBody): Answers => ({ place: x.place, karat: x.karat ?? 'amount', grams: x.grams, amount: x.amount, worn: x.isForWearing ? 'yes' : 'no' });
