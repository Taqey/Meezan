import type { SavingsDto } from '@meezan/core/contracts/money/SavingsDto';
import { renderHook } from '@testing-library/react-native';
import { typeWeight } from '@/components/ui/typeWeight';
import type { Answers } from '@/components/wizard/Wizard';
import { toolFields } from '@/features/decisions/hooks/toolFields';
import { useToolResult } from '@/features/decisions/hooks/useToolResult';
import { toGoldAnswers, toGoldBody } from '@/features/savings/hooks/goldAnswers';
import { useGoldQuestions } from '@/features/savings/hooks/useGoldQuestions';
import { cairoClock } from '@/lib/dates/cairoClock';
import { changed, GOLD, goldChart, goldNow, priced } from '@/lib/mock/gold';
import type { MyMoney } from '@/lib/queries/useMyMoney';

const mockPrices: { data: object } = { data: {} };
jest.mock('@/lib/queries/useAssumptions', () => ({ useAssumptions: () => mockPrices }));

const keysOf = async (answers: Answers) => { const { result } = await renderHook(() => useGoldQuestions()); return result.current(answers).map((q) => q.key); };

describe('gold', () => {
  beforeEach(() => { mockPrices.data = GOLD; });

  it('types a weight with its fraction, three decimals at most', () => {
    const type = (keys: string[], start = '') => keys.reduce((text, key) => typeWeight(text, key), start);
    expect([type(['1', '2', '.', '5']), type(['.', '5']), type(['1', '.', '.', '2', '3', '4', '5']), type(['1', '2', '.', 'del', 'del']), typeWeight('10', '7', true), type(['0', '8'])]).toEqual(['12.5', '0.5', '1.234', '1', '7', '8']);
  });

  it('asks for the weight, and for the amount only when the weight is not known', async () => {
    expect(await keysOf({ place: 'bars', karat: 24 })).toEqual(['place', 'karat', 'grams']);
    expect(await keysOf({ place: 'bars', karat: 'pound' })).toEqual(['place', 'karat', 'pounds']);
    expect(await keysOf({ place: 'jewellery', karat: 18 })).toEqual(['place', 'karat', 'grams', 'worn']);
    expect(await keysOf({ place: 'jewellery', karat: 'amount' })).toEqual(['place', 'karat', 'amount', 'worn']);
    expect(await keysOf({ place: 'goldFund', karat: 21 })).toEqual(['place', 'amount']);
    mockPrices.data = {};
    expect(await keysOf({ place: 'bars' })).toEqual(['place', 'amount']);
  });

  it('sends grams for a weight, and only jewellery is worn', () => {
    expect(toGoldBody({ place: 'bars', karat: 'pound', pounds: 2.5, worn: 'yes' })).toEqual({ kind: 'gold', place: 'bars', amount: 0, grams: 20, karat: 21 });
    expect(toGoldBody({ place: 'jewellery', karat: 18, grams: 7.25, worn: 'yes' })).toEqual({ kind: 'gold', place: 'jewellery', amount: 0, grams: 7.25, karat: 18, isForWearing: true });
    expect(toGoldBody({ place: 'goldFund', karat: 21, grams: 5, amount: 9000 })).toEqual({ kind: 'gold', place: 'goldFund', amount: 9000 });
    const old: SavingsDto = { id: 1, kind: 'gold', amount: 35000, place: 'bars' };
    expect(toGoldBody(toGoldAnswers(old))).toEqual({ kind: 'gold', place: 'bars', amount: 35000 });
  });

  it('is worth what the shop pays, and covering takes grams that undo gives back', () => {
    const gold = priced({ kind: 'gold', amount: 0, grams: 20, karat: 18 } as const);
    expect(gold.amount).toBe(95571.43);
    const less = changed(gold, -9557.14);
    expect([less.grams, changed(less, 9557.14).grams]).toEqual([18, 20]);
    expect(changed({ kind: 'gold', amount: 9000 } as const, -1000)).toEqual({ kind: 'gold', amount: 8000 });
  });

  it('draws only the days that are known', () => {
    expect([goldNow().chartRanges.includes('year'), goldChart('year'), goldChart('month')?.t.length, goldChart('week')?.t.at(-1)]).toEqual([false, undefined, 31, '2026-12-24']);
  });

  it('tells the time of a price in Cairo', () => {
    expect([cairoClock('2026-12-24T18:44:27Z'), cairoClock('2026-12-24T22:05:00Z')]).toEqual([{ day: '2026-12-24', time: '8:44', isMorning: false }, { day: '2026-12-25', time: '12:05', isMorning: true }]);
  });

  it('never asks for the gold price in zakat, and has no answer without it', async () => {
    expect(toolFields.zak.map((f) => f.key)).toEqual(['a', 'd']);
    const zakat = async (assumptions: object | undefined) => (await renderHook(() => useToolResult({ assumptions, debtYear: 0, debtAll: 0 } as unknown as MyMoney))).result.current('zak', { a: 500000, d: 0, g: 1 });
    expect((await zakat({ ...GOLD, rates: {} })).value).toBe(12500);
    expect((await zakat(undefined)).value).toBe(0);
  });
});
