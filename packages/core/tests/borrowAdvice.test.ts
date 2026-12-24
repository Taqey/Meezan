import { expect, it } from 'vitest';
import { borrowAdvice } from '../src/tools/borrowAdvice';
import type { BorrowAdviceInput } from '../src/tools/BorrowAdviceInput';

const base: BorrowAdviceInput = { purpose: 'need', price: 12000, borrow: { monthly: 1300, extraCost: 3600 }, income: 10000, monthlyReserve: 1000, surplus: 2000, freeSavings: 0, emergencyFund: 0 };
const say = (change: Partial<BorrowAdviceInput>) => borrowAdvice({ ...base, ...change });

it.each<[string, Partial<BorrowAdviceInput>, object]>([
  ['a need without money of its own: the least costly way', {}, { advice: 'leastCost', monthsToSave: 6, loadPercent: 23, isHeavy: false }],
  ['a need the emergency fund covers', { emergencyFund: 15000 }, { advice: 'fromEmergency', monthsToSave: 6 }],
  ['free savings come before the emergency fund', { emergencyFund: 15000, freeSavings: 12000 }, { advice: 'fromSavings', monthsToSave: 0 }],
  ['a need with a heavy load says so and still helps', { borrow: { monthly: 3000, extraCost: 0 } }, { advice: 'leastCost', loadPercent: 40, isHeavy: true }],
  ['useful and costly: wait', { purpose: 'useful' }, { advice: 'wait', monthsToSave: 6 }],
  ['useful and free of cost: either way', { purpose: 'useful', borrow: { monthly: 1000, extraCost: 0 } }, { advice: 'either', isHeavy: false }],
  ['useful, free of cost and heavy: wait', { purpose: 'useful', borrow: { monthly: 3000, extraCost: 0 } }, { advice: 'wait', isHeavy: true }],
  ['useful without an offer: save for it', { purpose: 'useful', borrow: undefined }, { advice: 'wait', isHeavy: false }],
  ['a treat is never worth a debt, even without a cost', { purpose: 'extra', borrow: { monthly: 1000, extraCost: 0 }, emergencyFund: 50000 }, { advice: 'avoid', monthsToSave: 6 }],
  ['a treat the savings cover', { purpose: 'extra', freeSavings: 20000 }, { advice: 'avoid', monthsToSave: 0 }],
])('%s', (_, change, expected) => {
  expect(say(change)).toMatchObject(expected);
});

it('promises no date without a surplus and no load without an income', () => {
  expect(say({ surplus: 0 }).monthsToSave).toBeUndefined();
  expect(say({ income: 0 })).toMatchObject({ loadPercent: undefined, isHeavy: false });
});
