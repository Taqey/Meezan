import { renderHook } from '@testing-library/react-native';
import { moreToolFields } from '@/features/decisions/hooks/moreToolFields';
import type { MoreToolKey, ToolKey } from '@/features/decisions/hooks/toolList';
import { useToolQuestions } from '@/features/decisions/hooks/useToolQuestions';
import { cairoToday } from '@/lib/dates/cairoToday';
import { monthIndex } from '@/lib/dates/monthIndex';
import type { MyMoney } from '@/lib/queries/useMyMoney';
import { useMoreResults } from '@/features/decisions/hooks/useMoreResults';

const my: MyMoney = { ready: true, settled: true, assumptions: undefined, income: 20000, surplus: 3000, extrasLeft: 0, savings: 50000, zakatable: 50000, wornGold: 0, freeSavings: 0, spending: 15000, essentials: 10000, extras: 5000, reserve: 2000, usable: 40000, reachable: 45000, safeMonths: 6, pounds: 45000, foreign: 5000, debtYear: 0, debtAll: 0 };
const tools = Object.keys(moreToolFields) as MoreToolKey[];
const example = (tool: MoreToolKey) => Object.fromEntries(moreToolFields[tool].map((f) => [f.key, f.start || (f.kind === 'money' ? 5000 : f.start)]));
const nothing = (tool: MoreToolKey) => Object.fromEntries(moreToolFields[tool].map((f) => [f.key, f.range?.[0] ?? (f.kind === 'days' ? 91 : 0)]));

describe('results of the added tools', () => {
  it.each(tools)('%s answers in words and real numbers', async (tool) => {
    const { result } = await renderHook(() => useMoreResults(my));
    for (const inputs of [example(tool), nothing(tool)]) {
      const r = result.current(tool, inputs);
      const all = [r.title, r.answer ?? '', r.note ?? '', ...r.facts.flat()].join(' ');
      expect(all).not.toMatch(/NaN|Infinity|undefined|tool\.|\{\w+\}/);
      if (!r.answer) expect(Number.isFinite(r.value)).toBe(true);
    }
  });
});

const rates: NonNullable<MyMoney['assumptions']>['rates'] = { inflation: { value: 13.9, on: '2026-12-23' }, safeReturn: { value: 20, on: '2026-12-23' }, usd: { value: 53.85, on: '2026-12-24' }, sar: { value: 14.35, on: '2026-12-24' }, bill364: { value: 26.517, on: '2026-12-24' } };
const known: MyMoney = { ...my, assumptions: { inflation: 13.9, referenceRate: 20, returns: { core: 0, sat: 0, balanced: 0, fi: 0, capital_preservation: 0, gold: 0 }, rates } };
const bare = (text: string) => text.replace(/[\u2066-\u2069\u200E\u200F]/g, '');
const form = async (tool: ToolKey, money = known) => (await renderHook(() => useToolQuestions(tool, money))).result.current;

describe('constants of the tools', () => {
  it('names each with its date and never asks for it', async () => {
    const rent = await form('rent');
    expect(rent.questions({}).map((q) => q.key)).toEqual(['p', 'm']);
    expect(bare(rent.standsOn({}).join())).toMatch(/20%.*23.*2026/);
  });

  it('asks for one the admin has not set', async () => {
    expect((await form('goldcert')).questions({}).map((q) => q.key)).toEqual(['a', 'y', 'r', 'b', 'c']);
    expect((await form('rent', { ...my, assumptions: { ...known.assumptions!, rates: {} } })).questions({}).map((q) => q.key)).toEqual(['p', 'm', 'r']);
  });

  it('takes the price of the currency and the yield of the term that were picked', async () => {
    const fx = await form('fx');
    expect([fx.read({ u: 1 }).x, fx.read({ u: 2 }).x]).toEqual([53.85, 14.35]);
    expect([1, 6].map((u) => fx.questions({ u }).some((q) => q.key === 'x'))).toEqual([false, true]);
    const bill = await form('tbill');
    expect([bill.read({ d: 364 }).r, bill.questions({ d: 364 }).length, bill.questions({ d: 91 }).length]).toEqual([26.517, 2, 3]);
  });

  it('keeps no constant on the phone, and ignores one kept before', async () => {
    const rent = await form('rent');
    expect(rent.keep({ p: 100, m: 5, r: 18, g: 10 })).toEqual({ p: 100, m: 5 });
    expect(rent.read({ p: 100, m: 5, r: 18, g: 10 })).toEqual({ p: 100, m: 5, r: 20 });
  });

  it('asks an old answer only for what the tool asks now', async () => {
    expect((await form('cert')).missing({ a: 100000, r: 18, m: 12, p: 4, w: 22 }).map((f) => f.key)).toEqual(['b']);
  });
});

describe('seasons', () => {
  it('counts the months from the calendar, and keeps a correction as the month itself', async () => {
    const season = await form('season');
    const [now, left] = [monthIndex(cairoToday()), season.read({ a: 5000 }).b!];
    expect(left).toBeGreaterThanOrEqual(1);
    expect(season.keep({ a: 5000, b: left, c: 0 })).toEqual({ a: 5000, c: 0, e: 0, g: 0 });
    expect(season.keep({ a: 5000, b: left + 2 })).toMatchObject({ 'b@': now + left + 2 });
    expect(season.read({ a: 5000, 'b@': now + left + 2 }).b).toBe(left + 2);
    // A month that has passed, and the plain count older versions kept.
    expect([season.read({ a: 5000, 'b@': now }).b, season.read({ a: 5000, b: 11 }).b]).toEqual([left, left]);
  });
});
