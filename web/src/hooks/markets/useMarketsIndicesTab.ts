import { useCallback, useMemo, useState } from 'react';
import type {
  ConstituentLite,
  IndexRow,
  MarketSnapshotItem,
  StockRow,
} from '@/components/markets/types';
import { formatMarketCap } from '@/components/markets/types';
import { apiFetch, unwrapPaginationItems, type PaginatedOrList } from '@/lib/api';
import type { SortDir } from '@/lib/stock-valuation';
import type { TreemapItem } from '@/lib/treemap';
import type { TvIndexQuote } from './markets-helpers';

export function useMarketsIndicesTab(params: {
  search: string;
  tvIndicesMap: Record<string, TvIndexQuote>;
  setTotalCount: (n: number) => void;
}) {
  const { search, tvIndicesMap, setTotalCount } = params;

  const [indices, setIndices] = useState<IndexRow[]>([]);
  const [indexSort, setIndexSort] = useState<{
    field: 'name' | 'code' | 'value' | 'changePct' | 'count';
    dir: SortDir;
  }>({ field: 'changePct', dir: 'desc' });
  const [indexConstituentsCache, setIndexConstituentsCache] = useState<Record<string, ConstituentLite[]>>({});
  const [loadingIndexCode, setLoadingIndexCode] = useState<string | null>(null);
  const [indicesView, setIndicesView] = useState<'treemap' | 'table'>('treemap');
  const [selectedTreemapIndex, setSelectedTreemapIndex] = useState<IndexRow | null>(null);

  const ensureIndicesList = useCallback(async () => {
    if (indices.length > 0) return;
    try {
      const raw = await apiFetch<PaginatedOrList<IndexRow>>('/api/indices');
      const list = unwrapPaginationItems<IndexRow>(raw);
      if (list.length > 0) {
        setIndices(list.filter((i) => !i.code.toLowerCase().includes('sectoral')));
      }
    } catch {
      // ignore
    }
  }, [indices.length]);

  const ensureIndexConstituents = useCallback(
    async (code: string) => {
      if (!code || indexConstituentsCache[code]) return;
      setLoadingIndexCode(code);
      try {
        const res = await apiFetch<{ items?: ConstituentLite[] }>(
          `/api/indices/${encodeURIComponent(code)}/constituents?page=1&pageSize=100`
        );
        setIndexConstituentsCache((prev) => ({
          ...prev,
          [code]: Array.isArray(res?.items) ? res.items : [],
        }));
      } catch {
        setIndexConstituentsCache((prev) => ({ ...prev, [code]: [] }));
      } finally {
        setLoadingIndexCode((cur) => (cur === code ? null : cur));
      }
    },
    [indexConstituentsCache]
  );

  const fetchIndicesTab = useCallback(
    async (isActive: () => boolean) => {
      const [rawList, rawSnapshots] = await Promise.all([
        apiFetch<PaginatedOrList<IndexRow>>('/api/indices'),
        apiFetch<PaginatedOrList<MarketSnapshotItem>>('/api/market-snapshots').catch(() => [] as MarketSnapshotItem[]),
      ]);
      if (!isActive()) return;
      const list = unwrapPaginationItems<IndexRow>(rawList);
      const snapshots = unwrapPaginationItems<MarketSnapshotItem>(rawSnapshots);
      const norm = (v: string) => v.replace(/\s+/g, '').toLowerCase();
      const snapMap = new Map(snapshots.map((s) => [norm(s.code), s]));
      const enriched = list
        .filter((idx) => {
          const code = idx.code.replace(/\s+/g, '').toUpperCase();
          return !code.includes('SECTORAL') && code !== 'EGX30TR';
        })
        .map((idx) => {
          const snap = snapMap.get(norm(idx.code));
          const tv = tvIndicesMap[idx.code.replace(/\s+/g, '').toUpperCase()];
          return {
            ...idx,
            lastValue: snap?.value ?? idx.lastValue ?? tv?.value ?? null,
            changePct: snap?.changePct ?? idx.changePct ?? tv?.changePct ?? null,
          };
        });
      const q = search.trim().toLowerCase();
      const filtered = q
        ? enriched.filter((i) => i.code.toLowerCase().includes(q) || (i.nameAr || '').toLowerCase().includes(q))
        : enriched;
      setIndices(filtered);
      setTotalCount(filtered.length);
    },
    [search, tvIndicesMap, setTotalCount]
  );

  const sortedIndices = useMemo(() => {
    if (!indexSort.field) return indices;
    const mult = indexSort.dir === 'asc' ? 1 : -1;
    const f = indexSort.field;
    return [...indices].sort((a, b) => {
      if (f === 'name') return (a.nameAr || '').localeCompare(b.nameAr || '', 'ar') * mult;
      if (f === 'code') return a.code.localeCompare(b.code) * mult;
      const va =
        f === 'value'
          ? a.lastValue ?? null
          : f === 'changePct'
          ? a.changePct ?? null
          : a.constituentsCount ?? a.constituentCount ?? a.stockCount ?? null;
      const vb =
        f === 'value'
          ? b.lastValue ?? null
          : f === 'changePct'
          ? b.changePct ?? null
          : b.constituentsCount ?? b.constituentCount ?? b.stockCount ?? null;
      if (va == null && vb == null) return 0;
      if (va == null) return 1;
      if (vb == null) return -1;
      return (va - vb) * mult;
    });
  }, [indices, indexSort]);

  const indexTreemapItems = useMemo<TreemapItem<IndexRow>[]>(() => {
    return sortedIndices.map((idx) => {
      const count = idx.constituentsCount ?? idx.constituentCount ?? idx.stockCount ?? 1;
      return {
        id: `idx-${idx.code}`,
        label: idx.nameAr || idx.code,
        sublabel: idx.code,
        value: Math.max(1, count),
        changePct: idx.changePct ?? null,
        badge: `${count} سهم`,
        meta: idx,
      };
    });
  }, [sortedIndices]);

  const buildIndexDrilldownItems = useCallback(
    (
      stockByTickerMap: Map<string, StockRow>,
      resolveStockChangePct: (s: { ticker: string; changePct?: number | null }) => number | null
    ): TreemapItem<ConstituentLite>[] => {
      if (!selectedTreemapIndex) return [];
      const list = indexConstituentsCache[selectedTreemapIndex.code] ?? [];
      const q = search.trim().toLowerCase();
      return list
        .filter((c) => {
          if (!q) return true;
          return `${c.ticker} ${c.nameAr || ''}`.toLowerCase().includes(q);
        })
        .map((c) => {
          const matched = stockByTickerMap.get(c.ticker.toUpperCase());
          const changePct =
            c.changePct ?? resolveStockChangePct({ ticker: c.ticker, changePct: matched?.changePct });
          const price = c.closingPrice ?? c.closePrice ?? matched?.closingPrice ?? null;
          const capVal =
            c.marketCap != null && c.marketCap > 0
              ? c.marketCap
              : matched?.marketCap != null && matched.marketCap > 0
              ? matched.marketCap
              : c.weight != null && c.weight > 0
              ? c.weight
              : 1;
          const capLabel = formatMarketCap(c.marketCap ?? matched?.marketCap);
          return {
            id: `idx-stk-${selectedTreemapIndex.code}-${c.ticker}`,
            label: c.nameAr || matched?.nameAr || c.ticker,
            sublabel: c.ticker,
            value: capVal,
            changePct,
            badge:
              c.weight != null
                ? `${capLabel ? `${capLabel} • ` : ''}الوزن ${c.weight.toFixed(1)}%`
                : capLabel
                ? capLabel
                : price != null
                ? `${price.toFixed(2)} ج.م`
                : undefined,
            href: `/markets/stocks/${c.ticker}`,
            meta: c,
          };
        })
        .sort((a, b) => (b.changePct ?? -999) - (a.changePct ?? -999));
    },
    [selectedTreemapIndex, indexConstituentsCache, search]
  );

  return {
    indices,
    indexSort,
    setIndexSort,
    indexConstituentsCache,
    loadingIndexCode,
    indicesView,
    setIndicesView,
    selectedTreemapIndex,
    setSelectedTreemapIndex,
    ensureIndicesList,
    ensureIndexConstituents,
    fetchIndicesTab,
    sortedIndices,
    indexTreemapItems,
    buildIndexDrilldownItems,
  };
}
