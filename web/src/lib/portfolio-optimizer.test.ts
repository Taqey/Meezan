import { describe, expect, it } from 'vitest';
import {
  buildSingleChampionResult,
  optimizeConstantCorrelationModel,
  optimizeSingleIndexModel,
  parsePriceSeriesFromRows,
  pickSectorChampions,
} from './portfolio-optimizer';

function buildSeries(name: string, sector: string, prices: number[]) {
  const rows = prices.map((p, i) => ({
    Date: `2025-01-${String(i + 1).padStart(2, '0')}`,
    Close: p,
  }));
  return parsePriceSeriesFromRows(name, rows, sector);
}

describe('Quantitative Portfolio Optimizer (TDD)', () => {
  const idx = buildSeries('EGX30', 'Index', [100, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110]);
  const sA = buildSeries('COMI', 'بنوك', [100, 103, 105, 108, 110, 113, 116, 119, 122, 125, 129]);
  const sB = buildSeries('TMGH', 'عقارات', [100, 101.5, 102.5, 104, 105.5, 107, 108.5, 110, 111.5, 113, 115]);
  const sC = buildSeries('SWDY', 'صناعة', [100, 99, 100.5, 99.5, 101, 100, 101.5, 101, 102, 101.5, 102]);

  it('parses Arabic and English column headers accurately', () => {
    const parsed = parsePriceSeriesFromRows('TEST', [
      { التاريخ: '2025-01-02', الإغلاق: '105.5' },
      { التاريخ: '2025-01-01', الإغلاق: '100' },
    ]);
    expect(parsed.points).toHaveLength(2);
    expect(parsed.points[0]).toEqual({ date: '2025-01-01', close: 100 });
    expect(parsed.points[1]).toEqual({ date: '2025-01-02', close: 105.5 });
  });

  it('parses Investing.com Arabic CSV rows with BOM, RTL marks (\\u200F), and comma numbers', () => {
    const parsed = parsePriceSeriesFromRows('EGX30', [
      {
        '\uFEFFتاريخ': '04\u200F/10\u200F/2026',
        'اخر سعر': '53,767.31',
        'سعر الفتح': '53,055.03',
      },
      {
        '\uFEFFتاريخ': '01\u200F/10\u200F/2026',
        'اخر سعر': '53,055.03',
        'سعر الفتح': '51,894.83',
      },
      {
        '\uFEFFتاريخ': '30\u200F/09\u200F/2026',
        'اخر سعر': '51,894.83',
        'سعر الفتح': '52,297.12',
      },
    ]);
    expect(parsed.points).toEqual([
      { date: '2026-09-30', close: 51894.83 },
      { date: '2026-10-01', close: 53055.03 },
      { date: '2026-10-04', close: 53767.31 },
    ]);
  });

  it('computes SIM weights summing to 100% with zero short-selling', () => {
    const res = optimizeSingleIndexModel([sA, sB, sC], idx, 25);
    const totalWeight = res.assets.reduce((a, x) => a + x.weightPct, 0);
    expect(totalWeight).toBeCloseTo(100, 0);
    expect(res.assets.every((a) => a.weightPct >= 0)).toBe(true);
    expect(res.model).toBe('SIM');
  });

  it('computes CCM weights summing to 100% with zero short-selling', () => {
    const res = optimizeConstantCorrelationModel([sA, sB, sC], 25);
    const totalWeight = res.assets.reduce((a, x) => a + x.weightPct, 0);
    expect(totalWeight).toBeCloseTo(100, 0);
    expect(res.assets.every((a) => a.weightPct >= 0)).toBe(true);
    expect(res.model).toBe('CCM');
  });

  it('picks the strongest Sharpe champion per sector', () => {
    const weakBank = buildSeries('WEAK_BANK', 'بنوك', [100, 99, 98, 99, 98, 97, 98, 97, 96, 97, 96]);
    const champs = pickSectorChampions([sA, weakBank, sB], 25);
    expect(champs).toHaveLength(2);
    expect(champs.some((c) => c.name === 'COMI')).toBe(true);
    expect(champs.some((c) => c.name === 'TMGH')).toBe(true);
  });

  it('builds a valid 100% single-champion result when only one sector is selected', () => {
    const resSim = buildSingleChampionResult(sA, idx, 20, 'SIM');
    expect(resSim.model).toBe('SIM');
    expect(resSim.assets).toHaveLength(1);
    expect(resSim.assets[0].weightPct).toBe(100);
    expect(resSim.assets[0].beta).not.toBeNull();

    const resCcm = buildSingleChampionResult(sA, null, 20, 'CCM');
    expect(resCcm.model).toBe('CCM');
    expect(resCcm.assets[0].weightPct).toBe(100);
    expect(resCcm.assets[0].beta).toBeNull();
  });
});
