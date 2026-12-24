import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import { renderHook } from '@testing-library/react-native';
import { useCompared } from '@/features/comparison/hooks/useCompared';

const stock = (ticker: string, more: Partial<StockDetailDto>): StockDetailDto => ({ ticker, name: ticker, isFinancial: false, indices: [], fair: [], shariah: 'compliant', chartRanges: [], ...more });
const mockStocks: Record<string, StockDetailDto> = {
  A: stock('A', { price: 10, pe: 8, fair: [{ method: 'graham', value: 8, gapPct: 25 }] }),
  B: stock('B', { price: 20, fair: [{ method: 'peg', value: 25, gapPct: -20 }] }),
};
const mockFund: FundDetailDto = { code: 'F', name: 'F', category: 'x', manager: 'm', currency: 'EGP', isShariah: false, chartRanges: [], returnYtd: 12.5 };
const mockAnswer = (data: unknown) => ({ data, isError: false, refetch: jest.fn() });

jest.mock('@/lib/market/useSubjects', () => ({
  useSubjectStock: (code?: string) => mockAnswer(code ? mockStocks[code] : undefined),
  useSubjectFund: (code?: string) => mockAnswer(code ? mockFund : undefined),
}));

const bare = (text: string) => text.replace(/[\u2066-\u2069\u200E\u200F]/g, '');

describe('comparing', () => {
  it('waits for both sides', async () => {
    const { result } = await renderHook(() => useCompared('stock', ['A', undefined]));
    expect(result.current.rows).toBeNull();
    expect(result.current.subjects[0]?.code).toBe('A');
  });

  it('keeps a figure one side lacks, drops one that both lack, and reads the gap the right way', async () => {
    const { result } = await renderHook(() => useCompared('stock', ['A', 'B']));
    const rows = Object.fromEntries((result.current.rows ?? []).map((r) => [bare(r.title), r.values.map(bare)]));
    expect(rows['مضاعف الربحية P/E']).toEqual(['8', expect.not.stringMatching(/\d/)]);
    expect(Object.keys(rows).some((title) => title.includes('PEG'))).toBe(false);
    expect(rows['القيمة العادلة']?.[0]).toContain('أعلى بـ 25%');
    expect(rows['القيمة العادلة']?.[1]).toContain('أقل بـ 20%');
  });

  it('never mixes stocks with funds', async () => {
    const { result } = await renderHook(() => useCompared('fund', ['F', 'F']));
    expect(result.current.subjects.every((s) => s?.kind === 'fund')).toBe(true);
  });
});
