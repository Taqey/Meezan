import { useCallback, useMemo, useRef, useState } from 'react';
import type { FundRow } from '@/components/markets/types';
import type { ShariahMode } from '@/components/FundEntityPicker';
import { apiFetch, unwrapPagination, type PaginatedOrList } from '@/lib/api';
import {
  inferStartaFundMeta,
  matchStartaFund,
  type StartaFundSnapshot,
} from '@/lib/fund-description';
import {
  buildFundCategoryTree,
  classifyFundCategoryPath,
  isDroppedStartaDuplicate,
  matchesEntityFilter,
  resolveFundBankLabel,
  resolveFundLogo,
  resolveFundShortName,
  resolveFundYtdReturn,
  type FundCategoryNodeId,
  type FundEntitySelection,
} from '@/lib/fund-display';
import { appendUniqueByKey, computeFundsInfiniteState, sliceLocalPages } from '@/lib/infinite-scroll';
import type { SortDir } from '@/lib/stock-valuation';
import { mergeFundsWithLive, type SndukLiveFundQuote } from './markets-helpers';

export interface EnrichedFundRow {
  fund: FundRow;
  matched: StartaFundSnapshot | null;
  effPrice: number | null;
  effReturn: number | null;
  shortName: string;
  effLogo: string | null;
  categoryPath: FundCategoryNodeId[];
  searchHay: string;
}

export function useMarketsFundsTab(params: {
  search: string;
  deferredSearch: string;
  shariahOnly: boolean;
  sortBy: string;
  page: number;
  startaFunds: StartaFundSnapshot[];
  startaOnly: StartaFundSnapshot[];
  sndukLiveMap: Record<string, SndukLiveFundQuote>;
  setTotalCount: (n: number) => void;
}) {
  const { search, deferredSearch, shariahOnly, sortBy, page, startaFunds, startaOnly, sndukLiveMap, setTotalCount } = params;

  const [funds, setFunds] = useState<FundRow[]>([]);
  const [allFunds, setAllFunds] = useState<FundRow[]>([]);
  const [compareIds, setCompareIds] = useState<FundRow[]>([]);
  const [fundApiTotal, setFundApiTotal] = useState(0);
  const fundApiTotalRef = useRef(0);
  const [fundSort, setFundSort] = useState<{ field: 'name' | 'price' | 'return1Y' | 'dailyChange'; dir: SortDir }>({
    field: 'return1Y',
    dir: 'desc',
  });
  const [fundShariahMode, setFundShariahMode] = useState<ShariahMode>('all');
  const [selectedCategories, setSelectedCategories] = useState<FundCategoryNodeId[]>([]);
  const [selectedEntity, setSelectedEntity] = useState<FundEntitySelection>(null);

  const customFundSortActive = true;
  const activeFundFilterCount =
    (fundShariahMode !== 'all' ? 1 : 0) + selectedCategories.length + (selectedEntity ? 1 : 0);

  const fetchFundsPage = useCallback(
    async (targetPage: number, isRestoringMultiPage: boolean, isFirstPage: boolean, isActive: () => boolean) => {
      if (customFundSortActive) {
        if (allFunds.length === 0) {
          const pages = await Promise.all([
            apiFetch<{ items: FundRow[] }>('/api/funds?page=1&pageSize=100').catch(() => ({ items: [] })),
            apiFetch<{ items: FundRow[] }>('/api/funds?page=2&pageSize=100').catch(() => ({ items: [] })),
          ]);
          if (isActive()) {
            setAllFunds([...(pages[0].items || []), ...(pages[1].items || [])]);
          }
        }
        return;
      }

      if (isRestoringMultiPage && funds.length === 0) {
        const pageNums = Array.from({ length: targetPage }, (_, idx) => idx + 1);
        const results = await Promise.all(
          pageNums.map((p) => {
            const qs = new URLSearchParams({
              page: String(p),
              pageSize: '20',
              sortBy,
              sortDir: 'desc',
            });
            if (search.trim()) qs.set('search', search.trim());
            if (shariahOnly) qs.set('isIslamic', 'true');
            return apiFetch<PaginatedOrList<FundRow>>(`/api/funds?${qs}`)
              .then((res) => unwrapPagination<FundRow>(res))
              .catch(() => ({
                items: [] as FundRow[],
                totalItems: 0,
                totalPages: 0,
              }));
          })
        );
        if (isActive()) {
          let merged: FundRow[] = [];
          let maxTotal = 0;
          for (const r of results) {
            merged = appendUniqueByKey(merged, r.items, (f) => f.slug || f.id);
            if (r.totalItems > maxTotal) maxTotal = r.totalItems;
          }
          setFunds(merged);
          fundApiTotalRef.current = maxTotal;
          setFundApiTotal(maxTotal);
          setTotalCount(maxTotal);
        }
      } else if (targetPage > 1 && targetPage > Math.ceil(fundApiTotalRef.current / 20)) {
        // Beyond the backend pages: the remaining pages are Starta-only funds (already local).
      } else {
        const qs = new URLSearchParams({
          page: String(targetPage),
          pageSize: '20',
          sortBy,
          sortDir: 'desc',
        });
        if (search.trim()) qs.set('search', search.trim());
        if (shariahOnly) qs.set('isIslamic', 'true');
        const raw = await apiFetch<PaginatedOrList<FundRow>>(`/api/funds?${qs}`);
        const res = unwrapPagination<FundRow>(raw);
        if (isActive()) {
          const incoming = res.items;
          setFunds((prev) =>
            isFirstPage ? incoming : appendUniqueByKey(prev, incoming, (f) => f.slug || f.id)
          );
          fundApiTotalRef.current = res.totalItems;
          setFundApiTotal(res.totalItems);
          setTotalCount(res.totalItems);
        }
      }
    },
    [customFundSortActive, allFunds.length, funds.length, search, shariahOnly, sortBy, setTotalCount]
  );

  const mergedFunds = useMemo(
    () => mergeFundsWithLive(allFunds, startaFunds, sndukLiveMap),
    [allFunds, startaFunds, sndukLiveMap]
  );

  const enrichedFunds = useMemo<EnrichedFundRow[]>(() => {
    return mergedFunds.map((fund) => {
      const matched = matchStartaFund(fund, startaFunds);
      const effPrice =
        matched?.latestNav != null && matched.latestNav > 0
          ? matched.latestNav
          : fund.currentPrice != null && fund.currentPrice > 0
          ? fund.currentPrice
          : null;
      const effReturn = resolveFundYtdReturn(fund, matched);
      const shortName = resolveFundShortName(fund);
      const effLogo = resolveFundLogo(fund);
      const bankLabel = resolveFundBankLabel(fund.slug) || '';
      const categoryPath = classifyFundCategoryPath(fund);
      const searchHay = `${shortName} ${fund.displayName || ''} ${fund.nameAr || ''} ${fund.nameEn || ''} ${fund.assetManagerName || ''} ${fund.assetManagerNameAr || ''} ${bankLabel}`.toLowerCase();
      return { fund, matched, effPrice, effReturn, shortName, effLogo, categoryPath, searchHay };
    });
  }, [mergedFunds, startaFunds]);

  const enrichedBySlug = useMemo(() => {
    const map = new Map<string, EnrichedFundRow>();
    for (const item of enrichedFunds) {
      map.set(item.fund.slug, item);
    }
    return map;
  }, [enrichedFunds]);

  const fundCategoryTree = useMemo(() => buildFundCategoryTree(mergedFunds), [mergedFunds]);

  const filteredAndSortedFunds = useMemo(() => {
    if (!customFundSortActive) return [];
    const q = deferredSearch.trim().toLowerCase();
    const filtered = enrichedFunds.filter((item) => {
      const f = item.fund;
      if (fundShariahMode === 'islamic' && !f.isIslamic) return false;
      if (fundShariahMode === 'conventional' && f.isIslamic) return false;
      if (
        selectedCategories.length > 0 &&
        !item.categoryPath.some((id) => selectedCategories.includes(id))
      ) {
        return false;
      }
      if (selectedEntity && !matchesEntityFilter(f, selectedEntity)) return false;
      if (q && !item.searchHay.includes(q)) return false;
      return true;
    });
    const mult = fundSort.dir === 'asc' ? 1 : -1;
    return [...filtered]
      .sort((a, b) => {
        if (fundSort.field === 'name') {
          return a.shortName.localeCompare(b.shortName, 'ar') * mult;
        }
        const va =
          fundSort.field === 'price'
            ? a.effPrice
            : fundSort.field === 'dailyChange'
            ? a.fund.dailyChange ?? null
            : a.effReturn;
        const vb =
          fundSort.field === 'price'
            ? b.effPrice
            : fundSort.field === 'dailyChange'
            ? b.fund.dailyChange ?? null
            : b.effReturn;
        if (va == null && vb == null) return 0;
        if (va == null) return 1;
        if (vb == null) return -1;
        return (va - vb) * mult;
      })
      .map((item) => item.fund);
  }, [customFundSortActive, enrichedFunds, deferredSearch, fundShariahMode, selectedCategories, selectedEntity, fundSort]);

  const startaOnlyRows = useMemo(() => {
    if (customFundSortActive || startaOnly.length === 0) return [] as FundRow[];
    const q = search.trim().toLowerCase();
    return startaOnly
      .filter((s) => !isDroppedStartaDuplicate(s.slug))
      .map((s, i): FundRow => {
        const meta = inferStartaFundMeta(s);
        return {
          id: -(i + 1),
          slug: s.slug,
          nameAr: s.nameAr,
          displayName: s.nameAr,
          nameEn: s.nameEn,
          assetManagerNameAr: s.managerAr,
          typeNameAr: meta.typeNameAr,
          logoUrl: s.logoUrl,
          currentPrice: s.latestNav,
          return1Y: s.return1Y,
          isIslamic: meta.isIslamic,
        };
      })
      .filter((f) => {
        if (shariahOnly && !f.isIslamic) return false;
        if (q) {
          const shortName = resolveFundShortName(f);
          const hay = `${shortName} ${f.nameAr || ''} ${f.nameEn || ''} ${f.assetManagerNameAr || ''}`.toLowerCase();
          if (!hay.includes(q)) return false;
        }
        return true;
      })
      .sort((a, b) => (b.return1Y ?? -Infinity) - (a.return1Y ?? -Infinity));
  }, [customFundSortActive, startaOnly, search, shariahOnly]);

  const fundsInfinite = useMemo(() => {
    if (!customFundSortActive) {
      return computeFundsInfiniteState({
        apiItems: funds,
        apiTotal: fundApiTotal,
        startaOnlyItems: startaOnlyRows,
        page,
        pageSize: 20,
      });
    }
    const sliced = sliceLocalPages(filteredAndSortedFunds, page, 20);
    return { ...sliced, totalCount: filteredAndSortedFunds.length };
  }, [customFundSortActive, funds, fundApiTotal, startaOnlyRows, filteredAndSortedFunds, page]);

  const toggleCompare = useCallback((fund: FundRow) => {
    setCompareIds((prev) => {
      if (prev.some((x) => x.id === fund.id)) return prev.filter((x) => x.id !== fund.id);
      if (prev.length >= 3) return [...prev.slice(1), fund];
      return [...prev, fund];
    });
  }, []);

  return {
    funds,
    setFunds,
    allFunds,
    compareIds,
    setCompareIds,
    toggleCompare,
    fundApiTotal,
    fundSort,
    setFundSort,
    fundShariahMode,
    setFundShariahMode,
    selectedCategories,
    setSelectedCategories,
    selectedEntity,
    setSelectedEntity,
    customFundSortActive,
    activeFundFilterCount,
    mergedFunds,
    enrichedBySlug,
    fundCategoryTree,
    filteredAndSortedFunds,
    startaOnlyRows,
    fundsInfinite,
    displayedFunds: fundsInfinite.displayed,
    fetchFundsPage,
  };
}
