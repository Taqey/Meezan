import { useCallback, useMemo, useState } from 'react';
import type { ConstituentLite, IndexRow, StockRow } from '@/components/markets/types';
import { apiFetch, unwrapPagination, type PaginatedOrList } from '@/lib/api';
import { appendUniqueByKey, sliceLocalPages } from '@/lib/infinite-scroll';
import {
  countActiveStockFilters,
  EMPTY_STOCK_FILTERS,
  filterStocks,
  hasActiveStockFilters,
  sortStocks,
  type SortDir,
  type StockFilterState,
  type StockSortField,
  type SwsStockMetrics,
} from '@/lib/stock-valuation';
import { enrichStockWithLive, resolveStockChangePctFromSources, type TvStockQuote } from './markets-helpers';

export function useMarketsStocksTab(params: {
  search: string;
  deferredSearch: string;
  shariahOnly: boolean;
  sortBy: string;
  page: number;
  totalCount: number;
  setTotalCount: (n: number) => void;
  swsMap: Record<string, SwsStockMetrics>;
  tvLiveMap: Record<string, TvStockQuote>;
  sectorContribChangeMap: Record<string, number>;
  dailyChangeMap: Record<string, number>;
  indices: IndexRow[];
  indexConstituentsCache: Record<string, ConstituentLite[]>;
}) {
  const {
    search,
    deferredSearch,
    shariahOnly,
    sortBy,
    page,
    totalCount,
    setTotalCount,
    swsMap,
    tvLiveMap,
    sectorContribChangeMap,
    dailyChangeMap,
    indices,
    indexConstituentsCache,
  } = params;

  const [stocks, setStocks] = useState<StockRow[]>([]);
  const [allStocks, setAllStocks] = useState<StockRow[]>([]);
  const [stockFilters, setStockFilters] = useState<StockFilterState>(EMPTY_STOCK_FILTERS);
  const [stockSort, setStockSort] = useState<{ field: StockSortField; dir: SortDir }>({
    field: 'changePct',
    dir: 'desc',
  });

  const customStockSortActive = true;
  const filtersActive = hasActiveStockFilters(stockFilters);
  const activeFilterCount = countActiveStockFilters(stockFilters);

  const ensureAllStocksLoaded = useCallback(async () => {
    if (allStocks.length > 0) return;
    const pages = await Promise.all([
      apiFetch<{ items: StockRow[] }>('/api/stocks?page=1&pageSize=100').catch(() => ({ items: [] })),
      apiFetch<{ items: StockRow[] }>('/api/stocks?page=2&pageSize=100').catch(() => ({ items: [] })),
      apiFetch<{ items: StockRow[] }>('/api/stocks?page=3&pageSize=100').catch(() => ({ items: [] })),
    ]);
    setAllStocks([...(pages[0].items || []), ...(pages[1].items || []), ...(pages[2].items || [])]);
  }, [allStocks.length]);

  const fetchStocksPage = useCallback(
    async (targetPage: number, isRestoringMultiPage: boolean, isFirstPage: boolean, isActive: () => boolean) => {
      if (customStockSortActive) {
        if (allStocks.length === 0) {
          const pages = await Promise.all([
            apiFetch<{ items: StockRow[] }>('/api/stocks?page=1&pageSize=100').catch(() => ({ items: [] })),
            apiFetch<{ items: StockRow[] }>('/api/stocks?page=2&pageSize=100').catch(() => ({ items: [] })),
            apiFetch<{ items: StockRow[] }>('/api/stocks?page=3&pageSize=100').catch(() => ({ items: [] })),
          ]);
          if (isActive()) {
            setAllStocks([...(pages[0].items || []), ...(pages[1].items || []), ...(pages[2].items || [])]);
          }
        }
        return;
      }

      if (isRestoringMultiPage && stocks.length === 0) {
        const pageNums = Array.from({ length: targetPage }, (_, idx) => idx + 1);
        const results = await Promise.all(
          pageNums.map((p) => {
            const qs = new URLSearchParams({ page: String(p), pageSize: '20' });
            if (search.trim()) qs.set('search', search.trim());
            if (shariahOnly) qs.set('shariahStatus', 'Compliant');
            if (sortBy) qs.set('sortBy', sortBy);
            return apiFetch<PaginatedOrList<StockRow>>(`/api/stocks?${qs}`)
              .then((res) => unwrapPagination<StockRow>(res))
              .catch(() => ({
                items: [] as StockRow[],
                totalItems: 0,
                totalPages: 0,
              }));
          })
        );
        if (isActive()) {
          let merged: StockRow[] = [];
          let maxTotal = 0;
          for (const r of results) {
            merged = appendUniqueByKey(merged, r.items, (s) => s.ticker);
            if (r.totalItems > maxTotal) maxTotal = r.totalItems;
          }
          setStocks(merged);
          setTotalCount(maxTotal);
        }
      } else {
        const qs = new URLSearchParams({ page: String(targetPage), pageSize: '20' });
        if (search.trim()) qs.set('search', search.trim());
        if (shariahOnly) qs.set('shariahStatus', 'Compliant');
        if (sortBy) qs.set('sortBy', sortBy);
        const raw = await apiFetch<PaginatedOrList<StockRow>>(`/api/stocks?${qs}`);
        const res = unwrapPagination<StockRow>(raw);
        if (isActive()) {
          const incoming = res.items;
          setStocks((prev) =>
            isFirstPage ? incoming : appendUniqueByKey(prev, incoming, (s) => s.ticker)
          );
          setTotalCount(res.totalItems);
        }
      }
    },
    [customStockSortActive, allStocks.length, stocks.length, search, shariahOnly, sortBy, setTotalCount]
  );

  const resolveStockChangePct = useCallback(
    (s: { ticker: string; changePct?: number | null }): number | null =>
      resolveStockChangePctFromSources(s, tvLiveMap, sectorContribChangeMap, dailyChangeMap),
    [tvLiveMap, sectorContribChangeMap, dailyChangeMap]
  );

  const enrichedAllStocks = useMemo(
    () => allStocks.map((s) => enrichStockWithLive(s, tvLiveMap, sectorContribChangeMap, dailyChangeMap)),
    [allStocks, tvLiveMap, sectorContribChangeMap, dailyChangeMap]
  );

  const activeIndexTickers = useMemo(() => {
    const code = stockFilters.indexCode.trim();
    if (!code) return null;
    const list = indexConstituentsCache[code];
    if (!list) return null;
    return new Set(list.map((c) => c.ticker.toUpperCase()));
  }, [stockFilters.indexCode, indexConstituentsCache]);

  const filteredAllStocks = useMemo(() => {
    if (!customStockSortActive) return [];
    const filtered = filterStocks(
      enrichedAllStocks,
      swsMap,
      stockFilters,
      deferredSearch,
      shariahOnly,
      activeIndexTickers
    );
    return sortStocks(filtered, swsMap, stockSort.field, stockSort.dir);
  }, [customStockSortActive, enrichedAllStocks, swsMap, stockFilters, deferredSearch, shariahOnly, activeIndexTickers, stockSort]);

  const stocksInfinite = useMemo(() => {
    if (!customStockSortActive) {
      return { displayed: stocks, hasMore: stocks.length < totalCount };
    }
    return sliceLocalPages(filteredAllStocks, page, 20);
  }, [customStockSortActive, stocks, totalCount, filteredAllStocks, page]);

  const stockByTickerMap = useMemo(() => {
    const map = new Map<string, StockRow>();
    const src = enrichedAllStocks.length > 0 ? enrichedAllStocks : stocks;
    for (const s of src) map.set(s.ticker.toUpperCase(), s);
    return map;
  }, [enrichedAllStocks, stocks]);

  const stockSectorFilterOptions = useMemo(() => {
    const counts = new Map<string, number>();
    const src = enrichedAllStocks.length > 0 ? enrichedAllStocks : stocks;
    for (const s of src) {
      const key = s.sectorNameAr || 'عام';
      counts.set(key, (counts.get(key) ?? 0) + 1);
    }
    return Array.from(counts.entries())
      .map(([label, count]) => ({ label, count }))
      .sort((a, b) => b.count - a.count);
  }, [enrichedAllStocks, stocks]);

  const stockIndexFilterOptions = useMemo(
    () =>
      indices.map((idx) => ({
        code: idx.code,
        label: idx.nameAr || idx.code,
        count: idx.constituentsCount ?? idx.constituentCount ?? idx.stockCount,
      })),
    [indices]
  );

  const stockSectorOptions = useMemo(() => {
    const src = allStocks.length > 0 ? allStocks : stocks;
    const set = new Set<string>();
    for (const s of src) set.add(s.sectorNameAr || 'عام');
    return Array.from(set).sort((a, b) => a.localeCompare(b, 'ar'));
  }, [allStocks, stocks]);

  return {
    stocks,
    setStocks,
    allStocks,
    stockFilters,
    setStockFilters,
    stockSort,
    setStockSort,
    customStockSortActive,
    filtersActive,
    activeFilterCount,
    ensureAllStocksLoaded,
    fetchStocksPage,
    resolveStockChangePct,
    enrichedAllStocks,
    filteredAllStocks,
    stocksInfinite,
    displayedStocks: stocksInfinite.displayed,
    stockByTickerMap,
    stockSectorFilterOptions,
    stockIndexFilterOptions,
    stockSectorOptions,
  };
}
