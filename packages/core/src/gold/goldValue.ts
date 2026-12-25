import type { GoldKarat } from '../contracts/money/GoldKarat';
import { roundMoney } from '../money/roundMoney';
import { goldPrice } from './goldPrices';

export function goldValue(grams: number, karat: GoldKarat, price21: number): number {
  return roundMoney(grams * goldPrice(price21, karat));
}
