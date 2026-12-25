import { renderHook } from '@testing-library/react-native';
import { moreToolFields } from '@/features/decisions/hooks/moreToolFields';
import type { MoreToolKey } from '@/features/decisions/hooks/toolList';
import type { MyMoney } from '@/lib/queries/useMyMoney';
import { useMoreResults } from '@/features/decisions/hooks/useMoreResults';

const my: MyMoney = { ready: true, settled: true, assumptions: undefined, income: 20000, surplus: 3000, extrasLeft: 0, savings: 50000, zakatable: 50000, wornGold: 0, freeSavings: 0, spending: 15000, essentials: 10000, extras: 5000, reserve: 2000, usable: 40000, safeMonths: 6, pounds: 45000, foreign: 5000, debtYear: 0, debtAll: 0 };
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
