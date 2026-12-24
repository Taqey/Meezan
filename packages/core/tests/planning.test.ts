import { describe, expect, it } from 'vitest';
import { currencyMove } from '../src/planning/currencyMove';
import { jobLoss } from '../src/planning/jobLoss';
import { priceJump } from '../src/planning/priceJump';
import { timeMachine } from '../src/planning/timeMachine';

describe('planning', () => {
  it('moves an amount with the price and remembers its worst day', () => {
    expect(timeMachine({ amount: 10000, values: [50, 40, 75] })).toEqual({ now: 15000, gain: 5000, changePercent: 50, lowest: 8000 });
    expect(timeMachine({ amount: 10000, values: [50] })).toBeNull();
  });

  it('counts whole months without income', () => {
    expect(jobLoss({ usable: 50000, essentials: 10000, monthlyReserve: 2000, extras: 4000 })).toEqual({ monthly: 12000, months: 4, usualMonths: 3 });
    expect(jobLoss({ usable: 50000, essentials: 0, monthlyReserve: 0, extras: 0 }).months).toBeNull();
  });

  it('raises spending but not income or instalments', () => {
    expect(priceJump({ income: 20000, essentials: 10000, extras: 5000, monthlyReserve: 2000, cash: 12000, jumpPercent: 20 })).toEqual({ more: 3000, before: 3000, after: 0, cashWorth: 10000 });
  });

  it('works for a dearer and a cheaper currency', () => {
    expect(currencyMove({ foreignSavings: 10000, poundSavings: 60000, movePercent: 20 })).toEqual({ foreignChange: 2000, poundBuysPercent: -16.67, poundWorth: 50000 });
    expect(currencyMove({ foreignSavings: 10000, poundSavings: 60000, movePercent: -20 })).toEqual({ foreignChange: -2000, poundBuysPercent: 25, poundWorth: 75000 });
  });
});
