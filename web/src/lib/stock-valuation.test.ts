import { describe, expect, it } from 'vitest';
import {
  computeStockValuation,
  EMPTY_STOCK_FILTERS,
  filterStocks,
  sortStocks,
  type StockValuationInput,
  type SwsStockMetrics,
} from './stock-valuation';

describe('Stock Valuation & Screener Filters', () => {
  it('prefers PEG Fair Value over Graham Fair Value when both exist, and falls back to Graham', () => {
    const phdc: StockValuationInput = {
      ticker: 'PHDC',
      closingPrice: 11.36,
      peRatio: 7.95,
      pbRatio: 1.4,
    };
    const swsPhdc: SwsStockMetrics = {
      price: 11.36,
      peRatio: 7.95,
      earningsGrowthPct: 54.7,
      pegRatio: 0.145,
    };
    const v1 = computeStockValuation(phdc, swsPhdc);
    expect(v1.listFairValue.source).toBe('PEG');
    expect(v1.listFairValue.value).toBeCloseTo(11.36 / 0.145, 1);

    const grahamOnly: StockValuationInput = {
      ticker: 'TEST',
      closingPrice: 20,
      peRatio: 10,
      pbRatio: 1.0,
    };
    const v2 = computeStockValuation(grahamOnly, null);
    expect(v2.listFairValue.source).toBe('جراهام');
    expect(v2.listFairValue.value).toBeCloseTo(20 * Math.sqrt(22.5 / 10), 2);

    const empty: StockValuationInput = { ticker: 'NONE', closingPrice: 10 };
    expect(computeStockValuation(empty, null).listFairValue.value).toBeNull();
  });

  it('filters stocks by PE, PB, PEG, earnings growth, and undervaluedOnly', () => {
    const stocks: StockValuationInput[] = [
      { ticker: 'PHDC', nameAr: 'بالم هيلز', sectorNameAr: 'عقارات', closingPrice: 11.36, peRatio: 7.95, pbRatio: 1.2, shariahStatus: 'Compliant' },
      { ticker: 'CLHO', nameAr: 'كليوباترا', sectorNameAr: 'رعاية صحية', closingPrice: 14.21, peRatio: 42.61, pbRatio: 4.5, shariahStatus: 'Compliant' },
      { ticker: 'BANK', nameAr: 'بنك', sectorNameAr: 'بنوك', closingPrice: 50, peRatio: 5, pbRatio: 1.1, shariahStatus: 'NonCompliant' },
    ];
    const swsMap: Record<string, SwsStockMetrics> = {
      PHDC: { price: 11.36, peRatio: 7.95, earningsGrowthPct: 54.7, revenueGrowthPct: 42.2, pegRatio: 0.145 },
      CLHO: { price: 14.21, peRatio: 42.61, earningsGrowthPct: 35.4, revenueGrowthPct: 19.1, pegRatio: 1.204 },
    };

    const res = filterStocks(
      stocks,
      swsMap,
      { ...EMPTY_STOCK_FILTERS, maxPe: '15', maxPb: '2', maxPeg: '1', minEarningsGrowth: '20', undervaluedOnly: true },
      '',
      true
    );
    expect(res.map((s) => s.ticker)).toEqual(['PHDC']);
  });

  it('sorts stocks by numeric valuation metrics with nulls always at the bottom', () => {
    const stocks: StockValuationInput[] = [
      { ticker: 'NONE', closingPrice: 10 },
      { ticker: 'CLHO', closingPrice: 14.21, peRatio: 42.61 },
      { ticker: 'PHDC', closingPrice: 11.36, peRatio: 7.95 },
    ];
    const swsMap: Record<string, SwsStockMetrics> = {
      PHDC: { price: 11.36, peRatio: 7.95, earningsGrowthPct: 54.7, pegRatio: 0.145 },
      CLHO: { price: 14.21, peRatio: 42.61, earningsGrowthPct: 35.4, pegRatio: 1.204 },
    };

    const byPegAsc = sortStocks(stocks, swsMap, 'peg', 'asc');
    expect(byPegAsc.map((s) => s.ticker)).toEqual(['PHDC', 'CLHO', 'NONE']);

    const byFvDesc = sortStocks(stocks, swsMap, 'fairValue', 'desc');
    expect(byFvDesc.map((s) => s.ticker)).toEqual(['PHDC', 'CLHO', 'NONE']);
  });

  it('filters stocks by sector and indexTickers set', () => {
    const stocks: StockValuationInput[] = [
      { ticker: 'PHDC', nameAr: 'بالم هيلز', sectorNameAr: 'عقارات' },
      { ticker: 'TMGH', nameAr: 'طلعت مصطفى', sectorNameAr: 'عقارات' },
      { ticker: 'COMI', nameAr: 'التجاري الدولي', sectorNameAr: 'بنوك' },
    ];
    const egx30 = new Set(['TMGH', 'COMI']);

    const bySector = filterStocks(stocks, {}, { ...EMPTY_STOCK_FILTERS, sector: 'عقارات' }, '', false);
    expect(bySector.map((s) => s.ticker)).toEqual(['PHDC', 'TMGH']);

    const byIndex = filterStocks(stocks, {}, { ...EMPTY_STOCK_FILTERS, indexCode: 'EGX30' }, '', false, egx30);
    expect(byIndex.map((s) => s.ticker)).toEqual(['TMGH', 'COMI']);

    const byBoth = filterStocks(
      stocks,
      {},
      { ...EMPTY_STOCK_FILTERS, sector: 'عقارات', indexCode: 'EGX30' },
      '',
      false,
      egx30
    );
    expect(byBoth.map((s) => s.ticker)).toEqual(['TMGH']);
  });

  it('sorts stocks by changePct descending with nulls at the bottom', () => {
    const stocks: StockValuationInput[] = [
      { ticker: 'NONE', changePct: null },
      { ticker: 'NEG', changePct: -1.5 },
      { ticker: 'TOP', changePct: 4.2 },
      { ticker: 'MID', changePct: 0.8 },
    ];
    const sorted = sortStocks(stocks, {}, 'changePct', 'desc');
    expect(sorted.map((s) => s.ticker)).toEqual(['TOP', 'MID', 'NEG', 'NONE']);
  });
});
