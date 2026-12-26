import { describe, expect, it } from 'vitest';
import { buildQueryString } from '../api/buildQueryString';
import { buildTreemapLayout, getTileTone } from '../lib/buildTreemapLayout';
import { formatIndexLabel, sortAndFilterIndices } from '../lib/formatIndexLabel';
import {
  formatChartRangeLabel,
  formatCompactEgp,
  formatPrice,
  formatSignedPct,
  getChangeTone,
} from '../lib/formatMarketNumber';
import { isSectorFund } from '../lib/isSectorFund';

describe('Markets helper utilities', () => {
  it('normalizes index labels (EGX 33 without Shariah) and filters out EGX30TR', () => {
    expect(formatIndexLabel('EGX30')).toBe('EGX 30');
    expect(formatIndexLabel('EGX33', 'EGX 33 الشريعة')).toBe('EGX 33');
    expect(formatIndexLabel('EGX70EWI')).toBe('EGX 70');
    expect(formatIndexLabel('EGX100')).toBe('EGX 100');

    const sorted = sortAndFilterIndices([
      { code: 'EGX100', name: 'EGX 100', stocks: 100, chartRanges: [] },
      { code: 'EGX30TR', name: 'EGX 30 TR', stocks: 30, chartRanges: [] },
      { code: 'EGX33', name: 'EGX 33 الشريعة', stocks: 33, chartRanges: [] },
      { code: 'EGX30', name: 'EGX 30', stocks: 30, chartRanges: [] },
    ]);

    expect(sorted.map((i) => i.code)).toEqual(['EGX30', 'EGX33', 'EGX100']);
  });

  it('detects sector funds reliably for mandatory Shariah disclaimer', () => {
    expect(isSectorFund('sector-consumer')).toBe(true);
    expect(isSectorFund('sector-financial')).toBe(true);
    expect(isSectorFund('صناديق قطاعية - استهلاكي')).toBe(true);
    expect(isSectorFund('equity-passive-egx33')).toBe(false);
    expect(isSectorFund('money-market')).toBe(false);
    expect(isSectorFund(undefined)).toBe(false);
  });

  it('formats market numbers, percentages, compact EGP, and chart ranges', () => {
    expect(formatPrice(1234.5)).toBe('1,234.50');
    expect(formatPrice(undefined)).toBe('—');
    expect(formatSignedPct(2.456)).toBe('+2.46%');
    expect(formatSignedPct(-1.2)).toBe('−1.20%');
    expect(formatCompactEgp(2_500_000_000)).toBe('2.50 مليار');
    expect(formatCompactEgp(45_000_000)).toBe('45.0 مليون');
    expect(getChangeTone(1.5)).toBe('positive');
    expect(getChangeTone(-0.4)).toBe('negative');
    expect(getChangeTone(0)).toBe('neutral');
    expect(formatChartRangeLabel('sixMonths')).toBe('6 شهور');
    expect(formatChartRangeLabel('thisYear')).toBe('السنة دي');
  });

  it('builds clean query strings and treemap layouts', () => {
    expect(
      buildQueryString({
        shariah: true,
        sort: 'rise',
        page: 2,
        q: undefined,
        sectorId: [1, 4],
      })
    ).toBe('?shariah=true&sort=rise&page=2&sectorId=1&sectorId=4');

    const cells = buildTreemapLayout([
      { key: 'banks', name: 'البنوك', size: 600, changePct: 3.1 },
      { key: 'real-estate', name: 'العقارات', size: 400, changePct: -2.8 },
    ]);
    expect(cells).toHaveLength(2);
    expect(cells[0].weightPct).toBe(60);
    expect(cells[0].tone).toBe('strong-up');
    expect(cells[1].tone).toBe('strong-down');
    expect(getTileTone(0.05)).toBe('flat');
  });
});
