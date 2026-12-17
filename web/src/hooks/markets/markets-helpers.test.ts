import { describe, expect, it, vi, beforeEach } from 'vitest';
import {
  loadMarketsNavSnapshot,
  MARKETS_NAV_STATE_KEY,
  MARKETS_NAV_TTL_MS,
  saveMarketsNavSnapshot,
} from './marketsNavPersistence';
import {
  enrichStockWithLive,
  mergeFundsWithLive,
  parseSectorContribChangeMap,
} from './markets-helpers';
import type { MarketsNavSnapshot, StockRow } from '../../components/markets/types';
import { EMPTY_STOCK_FILTERS } from '../../lib/stock-valuation';

describe('marketsNavPersistence', () => {
  const store = new Map<string, string>();

  beforeEach(() => {
    store.clear();
    vi.stubGlobal('sessionStorage', {
      getItem: (k: string) => store.get(k) ?? null,
      setItem: (k: string, v: string) => {
        store.set(k, v);
      },
      removeItem: (k: string) => {
        store.delete(k);
      },
    });
  });

  it('saves and loads a valid snapshot within TTL', () => {
    const snap: MarketsNavSnapshot = {
      tab: 'stocks',
      page: 2,
      scrollY: 320,
      search: 'COMI',
      shariahOnly: true,
      sortBy: 'changePct',
      fundShariahMode: 'all',
      selectedCategories: [],
      selectedEntity: null,
      stockFilters: EMPTY_STOCK_FILTERS,
      fundSort: { field: 'return1Y', dir: 'desc' },
      stockSort: { field: 'changePct', dir: 'desc' },
      indexSort: { field: 'changePct', dir: 'desc' },
      sectorSort: { field: 'count', dir: 'desc' },
      sectorsView: 'treemap',
      indicesView: 'table',
      savedAt: 1_000_000,
    };
    saveMarketsNavSnapshot(snap);
    const loaded = loadMarketsNavSnapshot(1_000_000 + 5_000);
    expect(loaded?.tab).toBe('stocks');
    expect(loaded?.page).toBe(2);
    expect(loaded?.scrollY).toBe(320);
  });

  it('returns null when snapshot TTL has expired or JSON is malformed', () => {
    store.set(
      MARKETS_NAV_STATE_KEY,
      JSON.stringify({ tab: 'funds', savedAt: 1_000 })
    );
    expect(loadMarketsNavSnapshot(1_000 + MARKETS_NAV_TTL_MS + 1)).toBeNull();

    store.set(MARKETS_NAV_STATE_KEY, '{broken');
    expect(loadMarketsNavSnapshot(2_000)).toBeNull();
  });
});

describe('markets-helpers', () => {
  it('merges backend funds with sndukLiveMap overrides without dropping existing fields', () => {
    const merged = mergeFundsWithLive(
      [
        {
          id: 1,
          slug: 'az-gold',
          nameAr: 'AZ Gold',
          currentPrice: 10,
          dailyChange: 0.5,
          return1Y: 20,
          isIslamic: true,
        },
      ],
      [],
      {
        'az-gold': { currentPrice: 11.2, return1Y: 24 },
      }
    );
    expect(merged).toHaveLength(1);
    expect(merged[0].currentPrice).toBe(11.2);
    expect(merged[0].dailyChange).toBe(0.5);
    expect(merged[0].return1Y).toBe(24);
  });

  it('parses sector topContributorsJson and enriches stock live quotes with backend priority', () => {
    const sectorMap = parseSectorContribChangeMap([
      {
        id: 1,
        nameAr: 'بنوك',
        topContributorsJson: JSON.stringify([{ Stock: 'comi', Change: 1.75 }]),
      },
      { id: 2, nameAr: 'عقارات', topContributorsJson: 'invalid-json' },
    ]);
    expect(sectorMap['COMI']).toBe(1.75);

    const stock: StockRow = {
      ticker: 'COMI',
      nameAr: 'البنك التجاري الدولي',
      closingPrice: 80,
      changePct: null,
    };
    const enriched = enrichStockWithLive(
      stock,
      { COMI: { price: 79, changePct: 2.1, marketCap: 200e9, pe: 8.5, pb: 2.1 } },
      sectorMap,
      { COMI: 0.5 }
    );
    expect(enriched.closingPrice).toBe(80); // backend price wins over tv fallback
    expect(enriched.changePct).toBe(2.1); // tv fallback used when backend changePct is null
    expect(enriched.marketCap).toBe(200e9);
  });
});
