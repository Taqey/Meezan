import type { GoldKarat } from '../contracts/money/GoldKarat';

export const GOLD_KARATS: readonly GoldKarat[] = [24, 22, 21, 18, 14];
export const POUND_GRAMS = 8;
export const POUND_KARAT: GoldKarat = 21;

/** The market prices a karat by its share of 24, so all of them follow from 21. */
export function goldPrice(price21: number, karat: GoldKarat): number {
  return (price21 * karat) / 21;
}
