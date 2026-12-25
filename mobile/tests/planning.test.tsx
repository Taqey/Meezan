import { renderHook } from '@testing-library/react-native';
import { useStress } from '@/features/planning/hooks/useStress';
import type { MyMoney } from '@/lib/queries/useMyMoney';

const my: MyMoney = {
  ready: true, settled: true, assumptions: undefined, income: 20000, essentials: 10000, extras: 5000, reserve: 2000, surplus: 3000, extrasLeft: 0, savings: 80000, zakatable: 80000, wornGold: 0, usable: 48000, reachable: 70000, safeMonths: 6, pounds: 60000, foreign: 10000, freeSavings: 0, spending: 15000, debtYear: 0, debtAll: 0,
};
const bare = (text: string) => text.replace(/[\u2066-\u2069\u200E\u200F]/g, '');

describe('stress test', () => {
  it('compares the months without a job with the safe months', async () => {
    const { result } = await renderHook(() => useStress(my));
    const r = result.current('job', 0);
    expect([bare(r.answer), r.bad]).toEqual(['4 شهور', true]);
  });

  it('turns a rise in prices into what is left or missing', async () => {
    const { result } = await renderHook(() => useStress(my));
    expect([10, 20, 30].map((n) => { const r = result.current('prices', n); return [bare(r.answer), r.bad]; })).toEqual([['1,500', false], ['0', false], ['1,500', true]]);
  });

  it('reads a cheaper currency as good news for pounds', async () => {
    const { result } = await renderHook(() => useStress(my));
    expect([20, -20].map((n) => { const r = result.current('currency', n); return [bare(r.answer), r.bad]; })).toEqual([['16.7%', true], ['25%', false]]);
  });

  it('has no number where there is no money', async () => {
    const { result } = await renderHook(() => useStress({ ...my, essentials: 0, extras: 0, reserve: 0, usable: 0, pounds: 0, foreign: 0, income: 0 }));
    for (const shock of ['job', 'prices', 'currency'] as const) expect(JSON.stringify(result.current(shock, 20))).not.toMatch(/NaN|Infinity|null|undefined/);
  });
});
