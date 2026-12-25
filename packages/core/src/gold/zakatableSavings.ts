import type { SavingsBody } from '../contracts/money/SavingsBody';
import { roundMoney } from '../money/roundMoney';
import { goldValue } from './goldValue';

export interface ZakatableSavings {
  /** Gold by weight at the announced price; everything else as it is. */
  counted: number;
  /** Worn jewellery, which is left out. */
  worn: number;
}

export function zakatableSavings(savings: readonly SavingsBody[], gold21?: number): ZakatableSavings {
  const value = (x: SavingsBody) => (gold21 && x.grams !== undefined && x.karat ? goldValue(x.grams, x.karat, gold21) : x.amount);
  const total = (list: readonly SavingsBody[]) => roundMoney(list.reduce((sum, x) => sum + value(x), 0));
  return { counted: total(savings.filter((x) => !x.isForWearing)), worn: total(savings.filter((x) => x.isForWearing)) };
}
