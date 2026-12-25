import { expect, test } from 'vitest';
import { GOLD_KARATS, goldPrice } from '../src/gold/goldPrices';
import { goldValue } from '../src/gold/goldValue';
import { zakatableSavings } from '../src/gold/zakatableSavings';

test('the karats follow 21 the way the market prices them', () => {
  // iSagha, 24 December 2026: within a quarter of a pound for every karat.
  const page = { 24: 6428.5, 22: 5892.75, 21: 5625, 18: 4821.5, 14: 3750 };
  for (const karat of GOLD_KARATS) expect(Math.abs(goldPrice(5625, karat) - page[karat])).toBeLessThan(0.25);
});

test('grams are worth what the shop pays', () => {
  expect(goldValue(20, 18, 5575)).toBe(95571.43);
  expect(goldValue(8, 21, 5575)).toBe(44600);
});

test('worn jewellery stays out of zakat and gold by weight is at the announced price', () => {
  const savings = [
    { kind: 'cash', amount: 1000 }, { kind: 'gold', amount: 55750, grams: 10, karat: 21 }, { kind: 'gold', amount: 9000 },
    { kind: 'gold', amount: 27875, grams: 5, karat: 21, isForWearing: true }, { kind: 'gold', amount: 4000, isForWearing: true },
  ] as const;
  expect(zakatableSavings(savings, 5625)).toEqual({ counted: 66250, worn: 32125 });
  expect(zakatableSavings(savings)).toEqual({ counted: 65750, worn: 31875 });
});
