import type { ZakatInput } from './ZakatInput';
import type { ZakatResult } from './ZakatResult';
import { roundMoney } from '../money/roundMoney';

const NISAB_GRAMS = 85;
const RATE = 0.025;

/** 2.5% of what reaches the price of 85 grams of 21k gold and stays a lunar year. */
export function zakat({ savings, gold21Price, deduct, debtThisYear, debtAll }: ZakatInput): ZakatResult {
  if (gold21Price <= 0) return { nisab: 0, deducted: 0, isDue: false, amount: 0 };
  const nisab = roundMoney(gold21Price * NISAB_GRAMS);
  const due = (base: number) => (base >= nisab ? roundMoney(base * RATE) : 0);

  const deducted = { none: 0, year: debtThisYear, all: debtAll }[deduct];
  const base = Math.max(0, savings - deducted);
  const result: ZakatResult = { nisab, deducted, isDue: base >= nisab, amount: due(base) };
  if (!result.isDue) result.shortOfNisab = roundMoney(nisab - base);
  if (savings >= nisab && deducted > 0) result.amountWithoutDeduction = due(savings);
  if (savings >= nisab && deducted === 0 && debtAll > 0) result.amountDeductingAll = due(Math.max(0, savings - debtAll));
  return result;
}
