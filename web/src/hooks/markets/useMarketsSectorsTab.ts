import { useCallback, useMemo, useState } from 'react';
import type { SectorRow, StockRow } from '@/components/markets/types';
import { formatMarketCap } from '@/components/markets/types';
import { apiFetch, unwrapPaginationItems, type PaginatedOrList } from '@/lib/api';
import type { SortDir } from '@/lib/stock-valuation';
import type { TreemapItem } from '@/lib/treemap';
import { parseSectorContribChangeMap } from './markets-helpers';

export function useMarketsSectorsTab(params: {
  search: string;
  setTotalCount: (n: number) => void;
}) {
  const { search, setTotalCount } = params;

  const [sectors, setSectors] = useState<SectorRow[]>([]);
  const [sectorSort, setSectorSort] = useState<{
    field: 'name' | 'count' | 'compliance';
    dir: SortDir;
  }>({ field: 'count', dir: 'desc' });
  const [sectorsView, setSectorsView] = useState<'treemap' | 'table'>('treemap');
  const [selectedTreemapSector, setSelectedTreemapSector] = useState<string | null>(null);

  const ensureSectorsList = useCallback(async () => {
    if (sectors.length > 0) return;
    try {
      const raw = await apiFetch<PaginatedOrList<SectorRow>>('/api/sectors');
      const list = unwrapPaginationItems<SectorRow>(raw);
      if (list.length > 0) setSectors(list);
    } catch {
      // ignore
    }
  }, [sectors.length]);

  const fetchSectorsTab = useCallback(
    async (isActive: () => boolean) => {
      const raw = await apiFetch<PaginatedOrList<SectorRow>>('/api/sectors');
      if (!isActive()) return;
      const list = unwrapPaginationItems<SectorRow>(raw);
      const q = search.trim().toLowerCase();
      const filtered = q ? list.filter((s) => (s.nameAr || '').toLowerCase().includes(q)) : list;
      setSectors(filtered);
      setTotalCount(filtered.length);
    },
    [search, setTotalCount]
  );

  const sectorContribChangeMap = useMemo(() => parseSectorContribChangeMap(sectors), [sectors]);

  const sortedSectors = useMemo(() => {
    const mult = sectorSort.dir === 'asc' ? 1 : -1;
    const f = sectorSort.field;
    return [...sectors].sort((a, b) => {
      if (f === 'name') return (a.nameAr || '').localeCompare(b.nameAr || '', 'ar') * mult;
      const va =
        f === 'count'
          ? a.stocksCount ?? a.stockCount ?? null
          : a.complianceRatePct ?? a.shariahCompliancePct ?? null;
      const vb =
        f === 'count'
          ? b.stocksCount ?? b.stockCount ?? null
          : b.complianceRatePct ?? b.shariahCompliancePct ?? null;
      if (va == null && vb == null) return 0;
      if (va == null) return 1;
      if (vb == null) return -1;
      return (va - vb) * mult;
    });
  }, [sectors, sectorSort]);

  const buildSectorTreemapItems = useCallback(
    (enrichedAllStocks: StockRow[]): TreemapItem<SectorRow>[] => {
      const agg = new Map<string, { sum: number; count: number }>();
      for (const s of enrichedAllStocks) {
        if (s.changePct == null || !Number.isFinite(s.changePct)) continue;
        const key = s.sectorNameAr || 'عام';
        const cur = agg.get(key) ?? { sum: 0, count: 0 };
        cur.sum += s.changePct;
        cur.count += 1;
        agg.set(key, cur);
      }
      return sortedSectors.map((sec) => {
        const count = sec.stocksCount ?? sec.stockCount ?? 0;
        const compliance = sec.complianceRatePct ?? sec.shariahCompliancePct;
        const stat = agg.get(sec.nameAr);
        const avgChange =
          sec.averageChangePct ?? (stat && stat.count > 0 ? stat.sum / stat.count : null);
        const capLabel = formatMarketCap(sec.marketCapTotal);
        return {
          id: `sec-${sec.id}`,
          label: sec.nameAr,
          value:
            sec.marketCapTotal != null && sec.marketCapTotal > 0
              ? sec.marketCapTotal
              : Math.max(1, count),
          changePct: avgChange,
          badge: `${capLabel ? `${capLabel} • ` : ''}${count} سهم${compliance != null ? ` • ${compliance}% شرعي` : ''}`,
          meta: sec,
        };
      });
    },
    [sortedSectors]
  );

  const buildSectorDrilldownItems = useCallback(
    (enrichedAllStocks: StockRow[]): TreemapItem<StockRow>[] => {
      if (!selectedTreemapSector) return [];
      const q = search.trim().toLowerCase();
      return enrichedAllStocks
        .filter((s) => (s.sectorNameAr || 'عام') === selectedTreemapSector)
        .filter((s) => {
          if (!q) return true;
          return `${s.ticker} ${s.nameAr || ''} ${s.nameEn || ''}`.toLowerCase().includes(q);
        })
        .sort((a, b) => (b.changePct ?? -999) - (a.changePct ?? -999))
        .map((s) => {
          const price = s.closingPrice ?? s.closePrice ?? s.lastPrice ?? null;
          const capVal =
            s.marketCap != null && s.marketCap > 0
              ? s.marketCap
              : s.weight != null && s.weight > 0
              ? s.weight
              : 1;
          const capLabel = formatMarketCap(s.marketCap);
          return {
            id: `sec-stk-${s.ticker}`,
            label: s.nameAr || s.nameEn || s.ticker,
            sublabel: s.ticker,
            value: capVal,
            changePct: s.changePct ?? null,
            badge: capLabel
              ? `${capLabel}${price != null ? ` • ${price.toFixed(2)} ج.م` : ''}`
              : price != null
              ? `${price.toFixed(2)} ج.م`
              : undefined,
            href: `/markets/stocks/${s.ticker}`,
            meta: s,
          };
        });
    },
    [selectedTreemapSector, search]
  );

  return {
    sectors,
    sectorSort,
    setSectorSort,
    sectorsView,
    setSectorsView,
    selectedTreemapSector,
    setSelectedTreemapSector,
    ensureSectorsList,
    fetchSectorsTab,
    sectorContribChangeMap,
    sortedSectors,
    buildSectorTreemapItems,
    buildSectorDrilldownItems,
  };
}
