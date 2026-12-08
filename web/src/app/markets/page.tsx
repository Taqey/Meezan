'use client';

import React, { useCallback, useDeferredValue, useEffect, useMemo, useState, useTransition } from 'react';
import Link from 'next/link';
import { AnimatePresence, motion, MotionConfig } from 'framer-motion';
import {
  ArrowUp,
  ArrowUpDown,
  CheckSquare,
  ChevronLeft,
  LayoutGrid,
  Table2,
  X,
} from 'lucide-react';
import { MarketTreemap } from '@/components/MarketTreemap';
import { StockLogo } from '@/components/StockLogo';
import type { TreemapItem } from '@/lib/treemap';
import {
  AnimatedBarChartIcon,
  AnimatedHeartIcon,
  AnimatedLayersIcon,
  AnimatedPieChartIcon,
  AnimatedTrendingUpIcon,
  SortDirectionArrow,
} from '@/components/AnimatedIcons';
import { SearchInput, SortMenu, StockFilterPopover } from '@/components/MarketControls';
import { isOtcStock, resolveEffectiveStockChangePct } from '@/lib/otc-stocks';
import { apiFetch, fetchStaticJson } from '@/lib/api';
import { getUnmatchedStartaFunds, inferStartaFundMeta, matchStartaFund, type StartaFundSnapshot } from '@/lib/fund-description';
import {
  buildFundCategoryTree,
  classifyFundCategoryPath,
  getBankFilterOptions,
  getFundCategoryLabel,
  getManagerFilterOptions,
  isDroppedStartaDuplicate,
  matchesEntityFilter,
  resolveFundBankLabel,
  resolveFundLogo,
  resolveFundShortName,
  resolveFundYtdReturn,
  type FundCategoryNodeId,
  type FundEntitySelection,
} from '@/lib/fund-display';
import { EntityAvatar, FundFilterPopover, FundSortMenu, type ShariahMode } from '@/components/FundEntityPicker';
import { appendUniqueByKey, computeFundsInfiniteState, sliceLocalPages } from '@/lib/infinite-scroll';
import { SHARIAH_BOARD_FROZEN_TICKERS } from '@/lib/shariah-data';
import {
  computeStockValuation,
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

type MarketTab = 'funds' | 'stocks' | 'indices' | 'sectors';

interface FundRow {
  id: number;
  slug: string;
  nameAr: string;
  displayName?: string;
  nameEn?: string;
  assetManagerName?: string;
  assetManagerNameAr?: string;
  typeNameAr?: string;
  logoUrl?: string | null;
  currentPrice?: number | null;
  dailyChange?: number | null;
  return1Y?: number | null;
  managementFee?: number | null;
  riskLevel?: string | number;
  isIslamic?: boolean;
}

interface StockRow {
  ticker: string;
  nameAr?: string;
  nameEn?: string;
  sectorNameAr?: string;
  closingPrice?: number | null;
  closePrice?: number | null;
  lastPrice?: number | null;
  changePct?: number | null;
  fairValue?: number | null;
  peRatio?: number | null;
  pbRatio?: number | null;
  shariahStatus?: string;
  weight?: number | null;
  marketCap?: number | null;
}

interface IndexRow {
  code: string;
  nameAr: string;
  lastValue?: number | null;
  changePct?: number | null;
  shariahCompliancePct?: number | null;
  stockCount?: number;
  constituentCount?: number;
  constituentsCount?: number;
}

interface SectorRow {
  id: number;
  nameAr: string;
  stockCount?: number;
  stocksCount?: number;
  shariahCompliancePct?: number | null;
  complianceRatePct?: number | null;
  averageChangePct?: number | null;
  marketCapTotal?: number | null;
  topContributorsJson?: string | null;
}

interface MarketSnapshotItem {
  kind: string;
  code: string;
  value?: number | null;
  changePct?: number | null;
}

interface ConstituentLite {
  ticker: string;
  nameAr?: string;
  weight?: number | null;
  closingPrice?: number | null;
  closePrice?: number | null;
  changePct?: number | null;
  marketCap?: number | null;
  shariahStatus?: string;
}

function formatMarketCap(val: number | null | undefined): string | null {
  if (val == null || !Number.isFinite(val) || val <= 0) return null;
  if (val >= 1e9) return `${(val / 1e9).toFixed(1)} مليار`;
  if (val >= 1e6) return `${(val / 1e6).toFixed(0)} مليون`;
  return val.toLocaleString('en-US', { maximumFractionDigits: 0 });
}

const FAV_KEY = 'meezan_fav_symbols';
const MARKETS_NAV_STATE_KEY = 'meezan_markets_nav_state_v1';
const MARKETS_NAV_TTL_MS = 30 * 60 * 1000;

interface MarketsNavSnapshot {
  tab: MarketTab;
  page: number;
  scrollY: number;
  search: string;
  shariahOnly: boolean;
  sortBy: string;
  fundShariahMode: ShariahMode;
  selectedCategories: FundCategoryNodeId[];
  selectedEntity: FundEntitySelection;
  stockFilters: StockFilterState;
  fundSort: { field: 'name' | 'price' | 'return1Y' | 'dailyChange'; dir: SortDir };
  stockSort: { field: StockSortField; dir: SortDir };
  indexSort: { field: 'name' | 'code' | 'value' | 'changePct' | 'count'; dir: SortDir };
  sectorSort: { field: 'name' | 'count' | 'compliance'; dir: SortDir };
  sectorsView: 'treemap' | 'table';
  indicesView: 'treemap' | 'table';
  savedAt: number;
}

function FundsTableSkeletonRows({ rows = 8 }: { rows?: number }) {
  return (
    <>
      {Array.from({ length: rows }).map((_, i) => (
        <motion.tr
          key={`fsk-${i}`}
          initial={{ opacity: 0, y: 10 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.26, delay: i * 0.032, ease: [0.16, 1, 0.3, 1] }}
          className="border-b border-[var(--border)] last:border-b-0"
        >
          <td className="py-2.5 px-1 sm:py-3 sm:px-4 text-center">
            <div className="w-4 h-4 mx-auto rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
            <div className="flex items-center gap-2 sm:gap-3">
              <div className="w-10 h-10 sm:w-11 sm:h-11 rounded-xl bg-[var(--surface-subtle)] animate-pulse shrink-0" />
              <div className="flex flex-col gap-1.5 flex-1 min-w-0">
                <div className="h-3.5 w-36 max-w-full rounded bg-[var(--surface-subtle)] animate-pulse" />
                <div className="h-3 w-24 rounded bg-[var(--surface-subtle)] animate-pulse" />
              </div>
            </div>
          </td>
          <td className="py-3 px-4 hidden sm:table-cell">
            <div className="h-6 w-20 rounded-full bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-3 px-4 hidden lg:table-cell">
            <div className="h-4 w-14 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
            <div className="h-4 w-14 rounded bg-[var(--surface-subtle)] animate-pulse ms-auto sm:ms-0" />
          </td>
          <td className="py-3 px-4 hidden md:table-cell">
            <div className="h-4 w-12 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-3 px-4 hidden sm:table-cell">
            <div className="w-4 h-4 ms-auto rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
        </motion.tr>
      ))}
    </>
  );
}

function StocksTableSkeletonRows({ rows = 8 }: { rows?: number }) {
  return (
    <>
      {Array.from({ length: rows }).map((_, i) => (
        <motion.tr
          key={`ssk-${i}`}
          initial={{ opacity: 0, y: 10 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.26, delay: i * 0.032, ease: [0.16, 1, 0.3, 1] }}
          className="border-b border-[var(--border)] last:border-b-0"
        >
          <td className="py-2.5 px-2 sm:py-3 sm:px-4">
            <div className="flex items-center gap-2.5">
              <div className="w-10 h-10 rounded-xl bg-[var(--surface-subtle)] animate-pulse shrink-0" />
              <div className="flex flex-col gap-1.5 min-w-0">
                <div className="h-3.5 w-28 sm:w-32 rounded bg-[var(--surface-subtle)] animate-pulse" />
                <div className="h-3 w-12 rounded bg-[var(--surface-subtle)] animate-pulse" />
              </div>
            </div>
          </td>
          <td className="py-3 px-4 hidden sm:table-cell">
            <div className="h-3.5 w-20 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
            <div className="h-4 w-12 sm:w-14 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
            <div className="h-4 w-11 sm:w-12 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-3 px-4 hidden lg:table-cell">
            <div className="h-4 w-16 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
            <div className="flex justify-end gap-1.5 sm:gap-2">
              <div className="w-5 h-5 rounded bg-[var(--surface-subtle)] animate-pulse" />
              <div className="w-5 h-5 rounded bg-[var(--surface-subtle)] animate-pulse" />
            </div>
          </td>
        </motion.tr>
      ))}
    </>
  );
}

function IndicesTableSkeletonRows({ rows = 6 }: { rows?: number }) {
  return (
    <>
      {Array.from({ length: rows }).map((_, i) => (
        <motion.tr
          key={`isk-${i}`}
          initial={{ opacity: 0, y: 10 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.26, delay: i * 0.032, ease: [0.16, 1, 0.3, 1] }}
          className="border-b border-[var(--border)] last:border-b-0"
        >
          <td className="py-2.5 px-2 sm:py-3 sm:px-4"><div className="h-4 w-28 sm:w-36 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4"><div className="h-4 w-14 sm:w-16 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-3 px-4 hidden lg:table-cell"><div className="h-4 w-20 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4"><div className="h-4 w-12 sm:w-14 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-3 px-4 hidden lg:table-cell"><div className="h-4 w-10 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4"><div className="w-4 h-4 ms-auto rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
        </motion.tr>
      ))}
    </>
  );
}

function SectorsTableSkeletonRows({ rows = 8 }: { rows?: number }) {
  return (
    <>
      {Array.from({ length: rows }).map((_, i) => (
        <motion.tr
          key={`secsk-${i}`}
          initial={{ opacity: 0, y: 10 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.26, delay: i * 0.032, ease: [0.16, 1, 0.3, 1] }}
          className="border-b border-[var(--border)] last:border-b-0"
        >
          <td className="py-2.5 px-2.5 sm:py-3 sm:px-4"><div className="h-4 w-28 sm:w-36 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-2.5 px-2 sm:py-3 sm:px-4"><div className="h-4 w-10 sm:w-12 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-2.5 px-2 sm:py-3 sm:px-4"><div className="h-4 w-14 sm:w-16 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
        </motion.tr>
      ))}
    </>
  );
}

export default function MarketsPage() {
  const [isPending, startTransition] = useTransition();
  const [tab, setTab] = useState<MarketTab>('funds');
  const [hoveredTab, setHoveredTab] = useState<MarketTab | null>(null);
  const [search, setSearch] = useState('');
  const deferredSearch = useDeferredValue(search);
  const [shariahOnly, setShariahOnly] = useState(false);
  const [sortBy, setSortBy] = useState('return1Y');
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(false);
  const [loadingMore, setLoadingMore] = useState(false);
  const [loadMoreError, setLoadMoreError] = useState(false);
  const [retryToken, setRetryToken] = useState(0);
  const [showScrollTop, setShowScrollTop] = useState(false);
  const sentinelRef = React.useRef<HTMLDivElement | null>(null);
  const [stateHydrated, setStateHydrated] = useState(false);
  const pendingRestoreScrollYRef = React.useRef<number | null>(null);
  const initialRestorePagesRef = React.useRef<number>(1);
  const skipFirstFilterResetRef = React.useRef<boolean>(false);

  const [funds, setFunds] = useState<FundRow[]>([]);
  const [allFunds, setAllFunds] = useState<FundRow[]>([]);
  const [stocks, setStocks] = useState<StockRow[]>([]);
  const [allStocks, setAllStocks] = useState<StockRow[]>([]);
  const [indices, setIndices] = useState<IndexRow[]>([]);
  const [sectors, setSectors] = useState<SectorRow[]>([]);
  const [compareIds, setCompareIds] = useState<FundRow[]>([]);
  const [favs, setFavs] = useState<string[]>([]);
  const [swsMap, setSwsMap] = useState<Record<string, SwsStockMetrics>>({});
  const [startaFunds, setStartaFunds] = useState<StartaFundSnapshot[]>([]);
  const [startaOnly, setStartaOnly] = useState<StartaFundSnapshot[]>([]);
  const [fundApiTotal, setFundApiTotal] = useState(0);
  const fundApiTotalRef = React.useRef(0);
  const [stockFilters, setStockFilters] = useState<StockFilterState>(EMPTY_STOCK_FILTERS);
  const [dailyChangeMap, setDailyChangeMap] = useState<Record<string, number>>({});
  const [tvLiveMap, setTvLiveMap] = useState<
    Record<
      string,
      {
        price?: number | null;
        changePct?: number | null;
        marketCap?: number | null;
        pe?: number | null;
        pb?: number | null;
        hasLogo?: boolean;
      }
    >
  >({});
  const [tvIndicesMap, setTvIndicesMap] = useState<
    Record<string, { value?: number | null; changePct?: number | null }>
  >({});
  const [sndukLiveMap, setSndukLiveMap] = useState<
    Record<string, { currentPrice?: number | null; dailyChange?: number | null; return1Y?: number | null }>
  >({});

  const [fundSort, setFundSort] = useState<{ field: 'name' | 'price' | 'return1Y' | 'dailyChange'; dir: SortDir }>({
    field: 'return1Y',
    dir: 'desc',
  });
  const [fundShariahMode, setFundShariahMode] = useState<ShariahMode>('all');
  const [selectedCategories, setSelectedCategories] = useState<FundCategoryNodeId[]>([]);
  const [selectedEntity, setSelectedEntity] = useState<FundEntitySelection>(null);
  const [stockSort, setStockSort] = useState<{ field: StockSortField; dir: SortDir }>({
    field: 'changePct',
    dir: 'desc',
  });
  const [indexSort, setIndexSort] = useState<{
    field: 'name' | 'code' | 'value' | 'changePct' | 'count';
    dir: SortDir;
  }>({ field: 'changePct', dir: 'desc' });
  const [sectorSort, setSectorSort] = useState<{
    field: 'name' | 'count' | 'compliance';
    dir: SortDir;
  }>({ field: 'count', dir: 'desc' });
  const [indexConstituentsCache, setIndexConstituentsCache] = useState<
    Record<string, ConstituentLite[]>
  >({});
  const [loadingIndexCode, setLoadingIndexCode] = useState<string | null>(null);
  const [sectorsView, setSectorsView] = useState<'treemap' | 'table'>('treemap');
  const [selectedTreemapSector, setSelectedTreemapSector] = useState<string | null>(null);
  const [indicesView, setIndicesView] = useState<'treemap' | 'table'>('treemap');
  const [selectedTreemapIndex, setSelectedTreemapIndex] = useState<IndexRow | null>(null);

  const ensureAllStocksLoaded = useCallback(async () => {
    if (allStocks.length > 0) return;
    const pages = await Promise.all([
      apiFetch<{ items: StockRow[] }>('/api/stocks?page=1&pageSize=100').catch(() => ({ items: [] })),
      apiFetch<{ items: StockRow[] }>('/api/stocks?page=2&pageSize=100').catch(() => ({ items: [] })),
      apiFetch<{ items: StockRow[] }>('/api/stocks?page=3&pageSize=100').catch(() => ({ items: [] })),
    ]);
    setAllStocks([...(pages[0].items || []), ...(pages[1].items || []), ...(pages[2].items || [])]);
  }, [allStocks.length]);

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

  const ensureIndicesList = useCallback(async () => {
    if (indices.length > 0) return;
    try {
      const list = await apiFetch<IndexRow[]>('/api/indices');
      if (Array.isArray(list)) {
        setIndices(list.filter((i) => !i.code.toLowerCase().includes('sectoral')));
      }
    } catch {
      // ignore
    }
  }, [indices.length]);

  const filtersActive = hasActiveStockFilters(stockFilters);
  const activeFilterCount = countActiveStockFilters(stockFilters);
  const activeFundFilterCount =
    (fundShariahMode !== 'all' ? 1 : 0) + selectedCategories.length + (selectedEntity ? 1 : 0);
  // Always sort and filter funds client-side across the merged 206-fund dataset so "العام الحالي" and entity filters stay 100% consistent.
  const customFundSortActive = true;
  const customStockSortActive = true;

  useEffect(() => {
    try {
      const raw = sessionStorage.getItem(MARKETS_NAV_STATE_KEY);
      if (raw) {
        const saved = JSON.parse(raw) as Partial<MarketsNavSnapshot>;
        if (saved && typeof saved.savedAt === 'number' && Date.now() - saved.savedAt < MARKETS_NAV_TTL_MS) {
          if (saved.tab) setTab(saved.tab);
          if (typeof saved.page === 'number' && saved.page >= 1) {
            setPage(saved.page);
            initialRestorePagesRef.current = saved.page;
          }
          if (typeof saved.search === 'string') setSearch(saved.search);
          if (typeof saved.shariahOnly === 'boolean') setShariahOnly(saved.shariahOnly);
          if (typeof saved.sortBy === 'string') setSortBy(saved.sortBy);
          if (saved.fundShariahMode) setFundShariahMode(saved.fundShariahMode);
          if (Array.isArray(saved.selectedCategories)) setSelectedCategories(saved.selectedCategories);
          if (saved.selectedEntity !== undefined) setSelectedEntity(saved.selectedEntity);
          if (saved.stockFilters) setStockFilters(saved.stockFilters);
          if (saved.fundSort) setFundSort(saved.fundSort);
          if (saved.stockSort) setStockSort(saved.stockSort);
          if (saved.indexSort) setIndexSort(saved.indexSort);
          if (saved.sectorSort) setSectorSort(saved.sectorSort);
          if (saved.sectorsView) setSectorsView(saved.sectorsView);
          if (saved.indicesView) setIndicesView(saved.indicesView);
          if (typeof saved.scrollY === 'number' && saved.scrollY > 0) {
            pendingRestoreScrollYRef.current = saved.scrollY;
          }
          skipFirstFilterResetRef.current = true;
        }
      }
    } catch {
      // ignore
    } finally {
      setStateHydrated(true);
    }
  }, []);

  useEffect(() => {
    try {
      const raw = localStorage.getItem(FAV_KEY);
      if (raw) setFavs(JSON.parse(raw));
    } catch {
      // ignore
    }
    fetchStaticJson<{ stocks?: Record<string, SwsStockMetrics> }>('/data/egx-growth-peg.json')
      .then((d) => {
        if (!d?.stocks) return;
        const map: Record<string, SwsStockMetrics> = {};
        for (const [k, v] of Object.entries(d.stocks)) {
          map[k.toUpperCase()] = v;
        }
        setSwsMap(map);
      })
      .catch(() => {});
    fetchStaticJson<{ funds?: StartaFundSnapshot[] }>('/data/starta-only-funds.json').then((d) => {
      if (Array.isArray(d?.funds)) setStartaOnly(d.funds);
    });
    fetchStaticJson<{ funds?: StartaFundSnapshot[] }>('/data/starta-funds.json')
      .then((d) => {
        if (Array.isArray(d?.funds)) setStartaFunds(d.funds);
      })
      .catch(() => {});
    fetchStaticJson<{ changes?: Record<string, number> }>('/data/stock-daily-changes.json')
      .then((d) => {
        if (d?.changes) setDailyChangeMap(d.changes);
      })
      .catch(() => {});
    fetchStaticJson<{
      stocks?: Record<
        string,
        {
          price?: number | null;
          changePct?: number | null;
          marketCap?: number | null;
          pe?: number | null;
          pb?: number | null;
          hasLogo?: boolean;
        }
      >;
      indices?: Record<string, { value?: number | null; changePct?: number | null }>;
    }>('/data/tv-live-quotes.json')
      .then((d) => {
        if (d?.stocks) setTvLiveMap(d.stocks);
        if (d?.indices) setTvIndicesMap(d.indices);
      })
      .catch(() => {});
    fetchStaticJson<{
      funds?: Record<string, { currentPrice?: number | null; dailyChange?: number | null; return1Y?: number | null }>;
    }>('/data/snduk-live-funds.json')
      .then((d) => {
        if (d?.funds) setSndukLiveMap(d.funds);
      })
      .catch(() => {});
  }, []);

  const filterKey = `${tab}|${search}|${shariahOnly}|${fundShariahMode}|${selectedCategories.join(',')}|${sortBy}|${selectedEntity ? `${selectedEntity.kind}:${selectedEntity.id}` : ''}|${stockFilters.sector}|${stockFilters.indexCode}|${customFundSortActive}|${customStockSortActive}`;
  const prevFilterKeyRef = React.useRef(filterKey);

  useEffect(() => {
    if (!stateHydrated) return;

    if (skipFirstFilterResetRef.current) {
      skipFirstFilterResetRef.current = false;
      prevFilterKeyRef.current = filterKey;
    } else if (prevFilterKeyRef.current !== filterKey) {
      prevFilterKeyRef.current = filterKey;
      setFunds([]);
      setStocks([]);
      setLoadMoreError(false);
      if (page !== 1) {
        setLoading(true);
        setPage(1);
        return;
      }
    }

    let active = true;
    const isRestoringMultiPage =
      initialRestorePagesRef.current > 1 && page === initialRestorePagesRef.current;
    const isFirstPage = page === 1 || isRestoringMultiPage;
    (async () => {
      if (isFirstPage) {
        setLoading(true);
      } else {
        setLoadingMore(true);
      }
      setLoadMoreError(false);
      try {
        if (tab === 'funds') {
          if (customFundSortActive) {
            if (allFunds.length === 0) {
              const pages = await Promise.all([
                apiFetch<{ items: FundRow[] }>('/api/funds?page=1&pageSize=100').catch(() => ({ items: [] })),
                apiFetch<{ items: FundRow[] }>('/api/funds?page=2&pageSize=100').catch(() => ({ items: [] })),
              ]);
              if (active) {
                setAllFunds([...(pages[0].items || []), ...(pages[1].items || [])]);
              }
            }
          } else if (isRestoringMultiPage && funds.length === 0) {
            const pageNums = Array.from({ length: page }, (_, idx) => idx + 1);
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
                return apiFetch<{ items: FundRow[]; totalCount: number }>(`/api/funds?${qs}`).catch(() => ({
                  items: [],
                  totalCount: 0,
                }));
              })
            );
            if (active) {
              let merged: FundRow[] = [];
              let maxTotal = 0;
              for (const r of results) {
                merged = appendUniqueByKey(merged, r.items || [], (f) => f.slug || f.id);
                if (r.totalCount > maxTotal) maxTotal = r.totalCount;
              }
              setFunds(merged);
              fundApiTotalRef.current = maxTotal;
              setFundApiTotal(maxTotal);
              setTotalCount(maxTotal);
            }
          } else if (page > 1 && page > Math.ceil(fundApiTotalRef.current / 20)) {
            // Beyond the backend pages: the remaining pages are Starta-only funds (already local).
          } else {
            const qs = new URLSearchParams({
              page: String(page),
              pageSize: '20',
              sortBy,
              sortDir: 'desc',
            });
            if (search.trim()) qs.set('search', search.trim());
            if (shariahOnly) qs.set('isIslamic', 'true');
            const res = await apiFetch<{ items: FundRow[]; totalCount: number }>(`/api/funds?${qs}`);
            if (active) {
              const incoming = res.items || [];
              setFunds((prev) =>
                isFirstPage ? incoming : appendUniqueByKey(prev, incoming, (f) => f.slug || f.id)
              );
              fundApiTotalRef.current = res.totalCount || 0;
              setFundApiTotal(res.totalCount || 0);
              setTotalCount(res.totalCount || 0);
            }
          }
        } else if (tab === 'stocks') {
          if (customStockSortActive) {
            if (allStocks.length === 0) {
              const pages = await Promise.all([
                apiFetch<{ items: StockRow[] }>('/api/stocks?page=1&pageSize=100').catch(() => ({ items: [] })),
                apiFetch<{ items: StockRow[] }>('/api/stocks?page=2&pageSize=100').catch(() => ({ items: [] })),
                apiFetch<{ items: StockRow[] }>('/api/stocks?page=3&pageSize=100').catch(() => ({ items: [] })),
              ]);
              if (active) {
                setAllStocks([...(pages[0].items || []), ...(pages[1].items || []), ...(pages[2].items || [])]);
              }
            }
          } else if (isRestoringMultiPage && stocks.length === 0) {
            const pageNums = Array.from({ length: page }, (_, idx) => idx + 1);
            const results = await Promise.all(
              pageNums.map((p) => {
                const qs = new URLSearchParams({ page: String(p), pageSize: '20' });
                if (search.trim()) qs.set('search', search.trim());
                if (shariahOnly) qs.set('shariahStatus', 'Compliant');
                if (sortBy) qs.set('sortBy', sortBy);
                return apiFetch<{ items: StockRow[]; totalCount: number }>(`/api/stocks?${qs}`).catch(() => ({
                  items: [],
                  totalCount: 0,
                }));
              })
            );
            if (active) {
              let merged: StockRow[] = [];
              let maxTotal = 0;
              for (const r of results) {
                merged = appendUniqueByKey(merged, r.items || [], (s) => s.ticker);
                if (r.totalCount > maxTotal) maxTotal = r.totalCount;
              }
              setStocks(merged);
              setTotalCount(maxTotal);
            }
          } else {
            const qs = new URLSearchParams({ page: String(page), pageSize: '20' });
            if (search.trim()) qs.set('search', search.trim());
            if (shariahOnly) qs.set('shariahStatus', 'Compliant');
            if (sortBy) qs.set('sortBy', sortBy);
            const res = await apiFetch<{ items: StockRow[]; totalCount: number }>(`/api/stocks?${qs}`);
            if (active) {
              const incoming = res.items || [];
              setStocks((prev) =>
                isFirstPage ? incoming : appendUniqueByKey(prev, incoming, (s) => s.ticker)
              );
              setTotalCount(res.totalCount || 0);
            }
          }
        } else if (tab === 'indices') {
          const [list, snapshots] = await Promise.all([
            apiFetch<IndexRow[]>('/api/indices'),
            apiFetch<MarketSnapshotItem[]>('/api/market-snapshots').catch(() => [] as MarketSnapshotItem[]),
          ]);
          if (active) {
            const norm = (v: string) => v.replace(/\s+/g, '').toLowerCase();
            const snapMap = new Map(
              (Array.isArray(snapshots) ? snapshots : []).map((s) => [norm(s.code), s])
            );
            const enriched = (Array.isArray(list) ? list : [])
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
          }
        } else {
          const list = await apiFetch<SectorRow[]>('/api/sectors');
          if (active) {
            const q = search.trim().toLowerCase();
            const filtered = q ? list.filter((s) => (s.nameAr || '').toLowerCase().includes(q)) : list;
            setSectors(filtered);
            setTotalCount(filtered.length);
          }
        }
      } catch {
        if (active && !isFirstPage) setLoadMoreError(true);
      } finally {
        if (active) {
          if (isRestoringMultiPage) initialRestorePagesRef.current = 1;
          setLoading(false);
          setLoadingMore(false);
        }
      }
    })();
    return () => {
      active = false;
    };
  }, [stateHydrated, tab, search, shariahOnly, sortBy, page, filterKey, customFundSortActive, customStockSortActive, allFunds.length, allStocks.length, retryToken]);

  const mergedFunds = useMemo(() => {
    const base =
      startaFunds.length === 0
        ? allFunds
        : [
            ...allFunds,
            ...getUnmatchedStartaFunds(allFunds, startaFunds)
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
              }),
          ];
    if (Object.keys(sndukLiveMap).length === 0) return base;
    return base.map((f) => {
      const live = sndukLiveMap[f.slug];
      if (!live) return f;
      return {
        ...f,
        currentPrice: live.currentPrice ?? f.currentPrice,
        dailyChange: live.dailyChange ?? f.dailyChange,
        return1Y: live.return1Y ?? f.return1Y,
      };
    });
  }, [allFunds, startaFunds, sndukLiveMap]);

  interface EnrichedFundRow {
    fund: FundRow;
    matched: StartaFundSnapshot | null;
    effPrice: number | null;
    effReturn: number | null;
    shortName: string;
    effLogo: string | null;
    categoryPath: FundCategoryNodeId[];
    searchHay: string;
  }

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
  }, [customFundSortActive, enrichedFunds, search, fundShariahMode, selectedCategories, selectedEntity, fundSort]);

  // Starta-only funds (not in the backend), filtered locally and appended after the backend pages.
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

  const displayedFunds = fundsInfinite.displayed;

  const ensureSectorsList = useCallback(async () => {
    if (sectors.length > 0) return;
    try {
      const list = await apiFetch<SectorRow[]>('/api/sectors');
      if (Array.isArray(list)) setSectors(list);
    } catch {
      // ignore
    }
  }, [sectors.length]);

  useEffect(() => {
    if (tab === 'stocks') {
      void ensureAllStocksLoaded();
      void ensureIndicesList();
      void ensureSectorsList();
    } else if (tab === 'sectors') {
      void ensureAllStocksLoaded();
    }
  }, [tab, ensureAllStocksLoaded, ensureIndicesList, ensureSectorsList]);

  const sectorContribChangeMap = useMemo(() => {
    const map: Record<string, number> = {};
    for (const sec of sectors) {
      if (!sec.topContributorsJson) continue;
      try {
        const parsed = JSON.parse(sec.topContributorsJson) as Array<{ Stock?: string; Change?: number }>;
        if (!Array.isArray(parsed)) continue;
        for (const item of parsed) {
          if (item.Stock && typeof item.Change === 'number' && Number.isFinite(item.Change)) {
            map[item.Stock.toUpperCase()] = item.Change;
          }
        }
      } catch {
        // ignore malformed json
      }
    }
    return map;
  }, [sectors]);

  const resolveStockChangePct = useCallback(
    (s: { ticker: string; changePct?: number | null }): number | null => {
      const key = s.ticker.toUpperCase();
      const tv = tvLiveMap[key];
      let raw: number | null = null;
      if (s.changePct != null && Number.isFinite(s.changePct)) raw = s.changePct;
      else if (tv?.changePct != null && Number.isFinite(tv.changePct)) raw = tv.changePct;
      else if (sectorContribChangeMap[key] != null) raw = sectorContribChangeMap[key];
      else if (dailyChangeMap[key] != null) raw = dailyChangeMap[key];
      return resolveEffectiveStockChangePct(s.ticker, raw);
    },
    [tvLiveMap, sectorContribChangeMap, dailyChangeMap]
  );

  const enrichedAllStocks = useMemo(
    () =>
      allStocks.map((s) => {
        const tv = tvLiveMap[s.ticker.toUpperCase()];
        return {
          ...s,
          closingPrice: s.closingPrice ?? tv?.price,
          changePct: resolveStockChangePct(s),
          marketCap: s.marketCap ?? tv?.marketCap,
          peRatio: s.peRatio ?? tv?.pe,
          pbRatio: s.pbRatio ?? tv?.pb,
        };
      }),
    [allStocks, tvLiveMap, resolveStockChangePct]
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

  const displayedStocks = stocksInfinite.displayed;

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

  const effectiveTotalCount =
    tab === 'stocks' && customStockSortActive
      ? filteredAllStocks.length
      : tab === 'funds' && customFundSortActive
      ? filteredAndSortedFunds.length
      : tab === 'funds'
      ? fundApiTotal + startaOnlyRows.length
      : totalCount;

  const stockByTickerMap = useMemo(() => {
    const map = new Map<string, StockRow>();
    const src = enrichedAllStocks.length > 0 ? enrichedAllStocks : stocks;
    for (const s of src) map.set(s.ticker.toUpperCase(), s);
    return map;
  }, [enrichedAllStocks, stocks]);

  const sectorTreemapItems = useMemo<TreemapItem<SectorRow>[]>(() => {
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
  }, [sortedSectors, enrichedAllStocks]);

  const sectorDrilldownItems = useMemo<TreemapItem<StockRow>[]>(() => {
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
  }, [selectedTreemapSector, enrichedAllStocks, search]);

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

  const indexDrilldownItems = useMemo<TreemapItem<ConstituentLite>[]>(() => {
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
        const changePct = c.changePct ?? resolveStockChangePct({ ticker: c.ticker, changePct: matched?.changePct });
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
  }, [selectedTreemapIndex, indexConstituentsCache, stockByTickerMap, resolveStockChangePct, search]);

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

  const toggleFav = (ticker: string) => {
    setFavs((prev) => {
      const next = prev.includes(ticker) ? prev.filter((x) => x !== ticker) : [...prev, ticker];
      localStorage.setItem(FAV_KEY, JSON.stringify(next));
      return next;
    });
  };

  const toggleCompare = (fund: FundRow) => {
    setCompareIds((prev) => {
      if (prev.some((x) => x.id === fund.id)) return prev.filter((x) => x.id !== fund.id);
      if (prev.length >= 3) return [...prev.slice(1), fund];
      return [...prev, fund];
    });
  };

  const hasMore =
    tab === 'funds' ? fundsInfinite.hasMore : tab === 'stocks' ? stocksInfinite.hasMore : false;

  const displayedCount =
    tab === 'funds'
      ? displayedFunds.length
      : tab === 'stocks'
      ? displayedStocks.length
      : tab === 'indices'
      ? sortedIndices.length
      : sortedSectors.length;

  useEffect(() => {
    if (!hasMore || loading || loadingMore || loadMoreError) return;
    const el = sentinelRef.current;
    if (!el || typeof IntersectionObserver === 'undefined') return;
    const observer = new IntersectionObserver(
      (entries) => {
        if (entries[0]?.isIntersecting) {
          setPage((p) => p + 1);
        }
      },
      { rootMargin: '400px 0px' }
    );
    observer.observe(el);
    return () => observer.disconnect();
  }, [hasMore, loading, loadingMore, loadMoreError]);

  const persistMarketsNavState = useCallback(
    (scrollOverride?: number) => {
      if (!stateHydrated || typeof window === 'undefined') return;
      try {
        const snapshot: MarketsNavSnapshot = {
          tab,
          page,
          scrollY: typeof scrollOverride === 'number' ? scrollOverride : window.scrollY,
          search,
          shariahOnly,
          sortBy,
          fundShariahMode,
          selectedCategories,
          selectedEntity,
          stockFilters,
          fundSort,
          stockSort,
          indexSort,
          sectorSort,
          sectorsView,
          indicesView,
          savedAt: Date.now(),
        };
        sessionStorage.setItem(MARKETS_NAV_STATE_KEY, JSON.stringify(snapshot));
      } catch {
        // ignore
      }
    },
    [
      stateHydrated,
      tab,
      page,
      search,
      shariahOnly,
      sortBy,
      fundShariahMode,
      selectedCategories,
      selectedEntity,
      stockFilters,
      fundSort,
      stockSort,
      indexSort,
      sectorSort,
      sectorsView,
      indicesView,
    ]
  );

  useEffect(() => {
    persistMarketsNavState();
  }, [persistMarketsNavState]);

  useEffect(() => {
    if (!stateHydrated) return;
    let timer: ReturnType<typeof setTimeout> | null = null;
    const onScroll = () => {
      setShowScrollTop(window.scrollY > 600 && displayedCount >= 40);
      if (timer) clearTimeout(timer);
      timer = setTimeout(() => {
        persistMarketsNavState(window.scrollY);
      }, 120);
    };
    const onCaptureClick = (e: MouseEvent) => {
      const target = e.target as HTMLElement | null;
      const anchor = target?.closest?.('a[href]') as HTMLAnchorElement | null;
      if (!anchor) return;
      const href = anchor.getAttribute('href') || '';
      if (
        href.startsWith('/markets/funds/') ||
        href.startsWith('/markets/stocks/') ||
        href.startsWith('/markets/indices/')
      ) {
        persistMarketsNavState(window.scrollY);
      }
    };
    onScroll();
    window.addEventListener('scroll', onScroll, { passive: true });
    document.addEventListener('click', onCaptureClick, true);
    return () => {
      if (timer) clearTimeout(timer);
      window.removeEventListener('scroll', onScroll);
      document.removeEventListener('click', onCaptureClick, true);
    };
  }, [stateHydrated, displayedCount, persistMarketsNavState]);

  useEffect(() => {
    if (!stateHydrated || loading || displayedCount === 0) return;
    const targetY = pendingRestoreScrollYRef.current;
    if (targetY == null) return;
    let cancelled = false;
    let raf2 = 0;
    const raf1 = requestAnimationFrame(() => {
      raf2 = requestAnimationFrame(() => {
        if (cancelled) return;
        window.scrollTo({ top: targetY, behavior: 'instant' as ScrollBehavior });
        pendingRestoreScrollYRef.current = null;
      });
    });
    return () => {
      cancelled = true;
      cancelAnimationFrame(raf1);
      if (raf2) cancelAnimationFrame(raf2);
    };
  }, [stateHydrated, loading, displayedCount, tab]);

  return (
    <MotionConfig reducedMotion="user">
    <div className="max-w-[1240px] mx-auto px-4 sm:px-6 py-9">
      <header className="mb-7">
        <h1 className="text-[clamp(26px,3.2vw,36px)] font-extrabold m-0 mb-2">
          محطة الأسواق المصرية
        </h1>
        <p className="text-[15px] text-[var(--ink-secondary)] m-0">
          قارن الصناديق جنباً إلى جنب، وتابع الأسهم والقيمة العادلة والتوافق الشرعي والمؤشرات والقطاعات.
        </p>
      </header>

      {/* Toolbar */}
      <div className="flex flex-col xl:flex-row xl:items-start justify-between gap-2.5 mb-3">
        <div className="grid grid-cols-4 w-full xl:w-auto xl:inline-flex shrink-0 gap-1 p-1 rounded-2xl bg-[var(--surface)] border border-[var(--border)]">
          {(
            [
              { id: 'funds', label: 'الصناديق', icon: AnimatedPieChartIcon },
              { id: 'stocks', label: 'الأسهم', icon: AnimatedTrendingUpIcon },
              { id: 'indices', label: 'المؤشرات', icon: AnimatedBarChartIcon },
              { id: 'sectors', label: 'القطاعات', icon: AnimatedLayersIcon },
            ] as const
          ).map((t) => {
            const Icon = t.icon;
            const active = tab === t.id;
            const hovered = hoveredTab === t.id;
            return (
              <button
                key={t.id}
                type="button"
                onMouseEnter={() => setHoveredTab(t.id)}
                onMouseLeave={() => setHoveredTab(null)}
                onClick={() => {
                  if (t.id !== tab) setLoading(true);
                  setTab(t.id);
                  setPage(1);
                  setSortBy(t.id === 'funds' ? 'return1Y' : 'changePct');
                }}
                className={`relative inline-flex items-center justify-center gap-1 sm:gap-1.5 px-1 sm:px-3.5 md:px-4 py-2 rounded-xl text-[10.5px] min-[375px]:text-[11.5px] sm:text-[13.5px] font-bold whitespace-nowrap cursor-pointer ${
                  active ? 'text-[var(--accent-fg)]' : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                }`}
              >
                {active && (
                  <motion.span
                    layoutId="markets-tab-pill"
                    transition={{ duration: 0.22, ease: [0.16, 1, 0.3, 1] }}
                    className="absolute inset-0 rounded-xl bg-[var(--accent)]"
                  />
                )}
                <Icon
                  hovered={hovered}
                  active={active}
                  className="w-3.5 h-3.5 sm:w-4 sm:h-4 shrink-0 relative z-10"
                />
                <span className="relative z-10">{t.label}</span>
              </button>
            );
          })}
        </div>

        <div className="flex flex-wrap items-center gap-2 w-full xl:w-auto xl:flex-1 xl:justify-end">
          <SearchInput
            value={search}
            onChange={(val) => {
              setSearch(val);
              setPage(1);
            }}
            placeholder="ابحث بالاسم أو الكود..."
            className="flex-1 min-w-[200px] xl:flex-initial xl:w-[230px] xl:focus-within:w-[285px]"
          />

        {tab === 'funds' && (
            <>
              <FundFilterPopover
                shariahMode={fundShariahMode}
                onChangeShariah={(mode) => {
                  startTransition(() => {
                    setFundShariahMode(mode);
                    setPage(1);
                  });
                }}
                selectedCategories={selectedCategories}
                onToggleCategory={(id) => {
                  startTransition(() => {
                    setSelectedCategories((prev) =>
                      prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]
                    );
                    setPage(1);
                  });
                }}
                categoryTree={fundCategoryTree}
                selectedEntity={selectedEntity}
                onChangeEntity={(next) => {
                  startTransition(() => {
                    setSelectedEntity(next);
                    setPage(1);
                  });
                }}
                banks={getBankFilterOptions()}
                managers={getManagerFilterOptions()}
                onResetAll={() => {
                  startTransition(() => {
                    setFundShariahMode('all');
                    setSelectedCategories([]);
                    setSelectedEntity(null);
                    setPage(1);
                  });
                }}
              />

              <FundSortMenu
                field={fundSort.field}
                dir={fundSort.dir}
                onChangeField={(field) => {
                  startTransition(() => {
                    setFundSort((p) => ({ ...p, field }));
                    setPage(1);
                  });
                }}
                onToggleDir={() => {
                  startTransition(() => {
                    setFundSort((p) => ({ ...p, dir: p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  });
                }}
              />
            </>
          )}

          {tab === 'stocks' && (
            <>
              <StockFilterPopover
                shariahOnly={shariahOnly}
                onToggleShariah={(next) => {
                  startTransition(() => {
                    setShariahOnly(next);
                    setPage(1);
                  });
                }}
                filters={stockFilters}
                onChangeFilters={(updater) => {
                  void ensureAllStocksLoaded();
                  startTransition(() => {
                    setStockFilters((prev) => {
                      const next = updater(prev);
                      if (next.indexCode && next.indexCode !== prev.indexCode) {
                        void ensureIndexConstituents(next.indexCode);
                      }
                      return next;
                    });
                    setPage(1);
                  });
                }}
                sectors={stockSectorFilterOptions}
                indices={stockIndexFilterOptions}
                onResetAll={() => {
                  startTransition(() => {
                    setShariahOnly(false);
                    setStockFilters(EMPTY_STOCK_FILTERS);
                    setPage(1);
                  });
                }}
                onOpenLoadData={() => {
                  void ensureAllStocksLoaded();
                  void ensureIndicesList();
                  void ensureSectorsList();
                }}
              />

              <SortMenu
                field={stockSort.field}
                dir={stockSort.dir}
                options={[
                  { value: 'changePct', label: 'الأعلى صعوداً' },
                  { value: 'fairValue', label: 'القيمة العادلة' },
                  { value: 'price', label: 'السعر' },
                  { value: 'pe', label: 'P/E' },
                  { value: 'peg', label: 'PEG' },
                  { value: 'earningsGrowth', label: 'نمو الأرباح %' },
                  { value: 'sector', label: 'القطاع' },
                  { value: 'name', label: 'الاسم' },
                ]}
                onChangeField={(field) => {
                  startTransition(() => {
                    setStockSort((p) => ({ ...p, field }));
                    setPage(1);
                  });
                }}
                onToggleDir={() => {
                  startTransition(() => {
                    setStockSort((p) => ({ ...p, dir: p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  });
                }}
              />
            </>
          )}

          {tab === 'indices' && indicesView === 'table' && (
            <SortMenu
              field={indexSort.field}
              dir={indexSort.dir}
              options={[
                { value: 'changePct', label: 'الأعلى صعوداً' },
                { value: 'value', label: 'القيمة' },
                { value: 'count', label: 'عدد الأسهم' },
                { value: 'name', label: 'الاسم' },
                { value: 'code', label: 'الرمز' },
              ]}
              onChangeField={(field) => setIndexSort((p) => ({ ...p, field }))}
              onToggleDir={() => setIndexSort((p) => ({ ...p, dir: p.dir === 'desc' ? 'asc' : 'desc' }))}
            />
          )}

          {tab === 'sectors' && sectorsView === 'table' && (
            <SortMenu
              field={sectorSort.field}
              dir={sectorSort.dir}
              options={[
                { value: 'count', label: 'عدد الأسهم' },
                { value: 'compliance', label: 'نسبة التوافق' },
                { value: 'name', label: 'الاسم' },
              ]}
              onChangeField={(field) => setSectorSort((p) => ({ ...p, field }))}
              onToggleDir={() => setSectorSort((p) => ({ ...p, dir: p.dir === 'desc' ? 'asc' : 'desc' }))}
            />
          )}

          {(tab === 'sectors' || tab === 'indices') && (
            <div className="h-[40px] inline-flex items-center gap-1 p-1 rounded-xl border border-[var(--border)] bg-[var(--surface)]">
              <button
                type="button"
                onClick={() => {
                  if (tab === 'sectors') setSectorsView('treemap');
                  else setIndicesView('treemap');
                }}
                className={`inline-flex items-center gap-1.5 px-2.5 py-1 rounded-lg text-[12px] font-bold cursor-pointer transition-colors ${
                  (tab === 'sectors' ? sectorsView : indicesView) === 'treemap'
                    ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                    : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                }`}
              >
                <LayoutGrid className="w-3.5 h-3.5" />
                <span>خريطة حرارية</span>
              </button>
              <button
                type="button"
                onClick={() => {
                  if (tab === 'sectors') setSectorsView('table');
                  else setIndicesView('table');
                }}
                className={`inline-flex items-center gap-1.5 px-2.5 py-1 rounded-lg text-[12px] font-bold cursor-pointer transition-colors ${
                  (tab === 'sectors' ? sectorsView : indicesView) === 'table'
                    ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                    : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                }`}
              >
                <Table2 className="w-3.5 h-3.5" />
                <span>جدول</span>
              </button>
            </div>
          )}
        </div>
      </div>

      {/* Fund Comparator Bar */}
      {compareIds.length > 0 && (
        <div className="mb-5 rounded-2xl bg-[var(--surface)] border border-[var(--accent)] p-5 shadow-sm">
          <div className="flex items-center justify-between mb-3">
            <strong className="text-[14.5px] text-[var(--accent)]">
              مقارنة الصناديق ({compareIds.length} / 3)
            </strong>
            <button
              type="button"
              onClick={() => setCompareIds([])}
              className="text-[12.5px] font-bold text-[var(--bad)] inline-flex items-center gap-1 cursor-pointer"
            >
              <X className="w-3.5 h-3.5" />
              <span>مسح المقارنة</span>
            </button>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
            {compareIds.map((cf) => {
              const matched = matchStartaFund(cf, startaFunds);
              const effRet = resolveFundYtdReturn(cf, matched);
              const shortName = resolveFundShortName(cf);
              return (
                <div key={cf.id} className="p-4 rounded-xl bg-[var(--bg)] border border-[var(--border)]">
                  <strong className="block text-[14px] mb-2">{shortName}</strong>
                  <div className="text-[12.5px] flex justify-between py-1 border-b border-[var(--border)]">
                    <span className="text-[var(--ink-muted)]">عائد العام الحالي</span>
                    <strong className={`num-ltr ${effRet != null && effRet < 0 ? 'text-[var(--bad)]' : 'text-[var(--good)]'}`}>
                      {effRet != null ? `${effRet.toFixed(2)}%` : '—'}
                    </strong>
                  </div>
                <div className="text-[12.5px] flex justify-between py-1 border-b border-[var(--border)]">
                  <span className="text-[var(--ink-muted)]">المصاريف الإدارية</span>
                  <strong className="num-ltr">{cf.managementFee != null ? `${cf.managementFee}%` : '—'}</strong>
                </div>
                  <div className="text-[12.5px] flex justify-between py-1">
                    <span className="text-[var(--ink-muted)]">الشرعية</span>
                    <strong>{cf.isIslamic ? 'متوافق شرعياً' : 'تقليدي'}</strong>
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      )}

      {/* Zero-CLS Reserved Meta + Active Filter Chips Strip */}
      <div className="min-h-[40px] mb-3 flex flex-wrap items-center justify-between gap-2">
        <div className="text-[12.5px] text-[var(--ink-muted)]">
          {loading
            ? 'جاري التحميل...'
            : displayedCount < effectiveTotalCount
            ? `عرض ${displayedCount.toLocaleString('en-US')} من ${effectiveTotalCount.toLocaleString('en-US')} نتيجة`
            : `عرض ${effectiveTotalCount.toLocaleString('en-US')} نتيجة`}
        </div>

        {tab === 'stocks' && (
          <div className="flex flex-wrap items-center gap-1.5">
            <AnimatePresence mode="popLayout">
              {shariahOnly && (
                <motion.button
                  key="chip-stk-shariah"
                  type="button"
                  initial={{ opacity: 0, scale: 0.92 }}
                  animate={{ opacity: 1, scale: 1 }}
                  exit={{ opacity: 0, scale: 0.92 }}
                  transition={{ duration: 0.15 }}
                  onClick={() => {
                    setShariahOnly(false);
                    setPage(1);
                  }}
                  className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
                >
                  <span>متوافق شرعياً فقط</span>
                  <X className="w-3.5 h-3.5" />
                </motion.button>
              )}
              {stockFilters.sector && (
                <motion.button
                  key="chip-stk-sector"
                  type="button"
                  initial={{ opacity: 0, scale: 0.92 }}
                  animate={{ opacity: 1, scale: 1 }}
                  exit={{ opacity: 0, scale: 0.92 }}
                  transition={{ duration: 0.15 }}
                  onClick={() => {
                    startTransition(() => {
                      setStockFilters((p) => ({ ...p, sector: '' }));
                      setPage(1);
                    });
                  }}
                  className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
                >
                  <span>القطاع: {stockFilters.sector}</span>
                  <X className="w-3.5 h-3.5" />
                </motion.button>
              )}
              {stockFilters.indexCode && (
                <motion.button
                  key="chip-stk-index"
                  type="button"
                  initial={{ opacity: 0, scale: 0.92 }}
                  animate={{ opacity: 1, scale: 1 }}
                  exit={{ opacity: 0, scale: 0.92 }}
                  transition={{ duration: 0.15 }}
                  onClick={() => {
                    startTransition(() => {
                      setStockFilters((p) => ({ ...p, indexCode: '' }));
                      setPage(1);
                    });
                  }}
                  className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
                >
                  <span>المؤشر: {stockFilters.indexCode}</span>
                  <X className="w-3.5 h-3.5" />
                </motion.button>
              )}
            </AnimatePresence>
          </div>
        )}

        {tab === 'funds' && (
          <div className="flex flex-wrap items-center gap-1.5">
            <AnimatePresence mode="popLayout">
              {fundShariahMode !== 'all' && (
                <motion.button
                  key="chip-shariah"
                  type="button"
                  initial={{ opacity: 0, scale: 0.92 }}
                  animate={{ opacity: 1, scale: 1 }}
                  exit={{ opacity: 0, scale: 0.92 }}
                  transition={{ duration: 0.15 }}
                  onClick={() => {
                    startTransition(() => {
                      setFundShariahMode('all');
                      setPage(1);
                    });
                  }}
                  className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
                >
                  <span>{fundShariahMode === 'islamic' ? 'شرعي فقط' : 'تقليدي فقط'}</span>
                  <X className="w-3.5 h-3.5" />
                </motion.button>
              )}

              {selectedCategories.map((catId) => (
                <motion.button
                  key={`chip-cat-${catId}`}
                  type="button"
                  initial={{ opacity: 0, scale: 0.92 }}
                  animate={{ opacity: 1, scale: 1 }}
                  exit={{ opacity: 0, scale: 0.92 }}
                  transition={{ duration: 0.15 }}
                  onClick={() => {
                    startTransition(() => {
                      setSelectedCategories((prev) => prev.filter((x) => x !== catId));
                      setPage(1);
                    });
                  }}
                  className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
                >
                  <span>{getFundCategoryLabel(catId)}</span>
                  <X className="w-3.5 h-3.5" />
                </motion.button>
              ))}

              {selectedEntity && (() => {
                const list =
                  selectedEntity.kind === 'bank' ? getBankFilterOptions() : getManagerFilterOptions();
                const opt = list.find((item) => item.id === selectedEntity.id);
                if (!opt) return null;
                return (
                  <motion.button
                    key={`chip-ent-${selectedEntity.kind}-${selectedEntity.id}`}
                    type="button"
                    initial={{ opacity: 0, scale: 0.92 }}
                    animate={{ opacity: 1, scale: 1 }}
                    exit={{ opacity: 0, scale: 0.92 }}
                    transition={{ duration: 0.15 }}
                    onClick={() => {
                      startTransition(() => {
                        setSelectedEntity(null);
                        setPage(1);
                      });
                    }}
                    className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
                  >
                    <EntityAvatar logoPath={opt.logoPath} label={opt.label} size={16} />
                    <span>{opt.label}</span>
                    <X className="w-3.5 h-3.5" />
                  </motion.button>
                );
              })()}

              {activeFundFilterCount > 0 && (
                <motion.button
                  key="chip-clear-all"
                  type="button"
                  initial={{ opacity: 0 }}
                  animate={{ opacity: 1 }}
                  exit={{ opacity: 0 }}
                  transition={{ duration: 0.15 }}
                  onClick={() => {
                    startTransition(() => {
                      setFundShariahMode('all');
                      setSelectedCategories([]);
                      setSelectedEntity(null);
                      setPage(1);
                    });
                  }}
                  className="text-[12px] font-bold text-[var(--ink-muted)] hover:text-[var(--bad)] px-2 py-1 cursor-pointer transition-colors"
                >
                  مسح الكل
                </motion.button>
              )}
            </AnimatePresence>
          </div>
        )}
      </div>

      {/* TABLES */}
      <div className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] shadow-sm overflow-hidden">
        {tab === 'funds' && (
          <table className="w-full table-fixed border-collapse text-[12.5px] sm:text-[13.5px]">
            <thead>
              <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[11px] sm:text-[12px] text-[var(--ink-muted)]">
                <th className="w-10 sm:w-[68px] py-2.5 px-1 sm:py-3 sm:px-4 text-center">مقارنة</th>
                <SortableTh
                  label="الصندوق ومدير الأصول"
                  active={fundSort.field === 'name'}
                  dir={fundSort.dir}
                  onClick={() => {
                    setFundSort((p) => ({ field: 'name', dir: p.field === 'name' && p.dir === 'asc' ? 'desc' : 'asc' }));
                    setPage(1);
                  }}
                />
                <th className="py-3 px-4 text-start hidden sm:table-cell sm:w-[210px]">النوع</th>
                <SortableTh
                  label="سعر الوثيقة"
                  active={fundSort.field === 'price'}
                  dir={fundSort.dir}
                  className="hidden lg:table-cell lg:w-[125px]"
                  onClick={() => {
                    setFundSort((p) => ({ field: 'price', dir: p.field === 'price' && p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  }}
                />
                <SortableTh
                  label="العام الحالي"
                  active={fundSort.field === 'return1Y'}
                  dir={fundSort.dir}
                  className="w-[84px] sm:w-[125px]"
                  onClick={() => {
                    setFundSort((p) => ({ field: 'return1Y', dir: p.field === 'return1Y' && p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  }}
                />
                <SortableTh
                  label="التغير اليومي"
                  active={fundSort.field === 'dailyChange'}
                  dir={fundSort.dir}
                  className="hidden md:table-cell md:w-[125px]"
                  onClick={() => {
                    setFundSort((p) => ({ field: 'dailyChange', dir: p.field === 'dailyChange' && p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  }}
                />
                <th className="py-3 px-4 hidden sm:table-cell sm:w-[44px]"></th>
              </tr>
            </thead>
            <motion.tbody
              key={`funds-${loading || isPending ? 'sk' : 'data'}-${fundShariahMode}-${selectedCategories.join(',')}-${selectedEntity ? `${selectedEntity.kind}:${selectedEntity.id}` : ''}-${fundSort.field}:${fundSort.dir}-${search.trim()}`}
              initial={{ opacity: 0, y: 14, scale: 0.995 }}
              animate={{ opacity: 1, y: 0, scale: 1 }}
              transition={{ duration: 0.32, ease: [0.16, 1, 0.3, 1] }}
            >
              {(loading || isPending)
                ? <FundsTableSkeletonRows rows={8} />
                : displayedFunds.map((f) => {
                const selected = compareIds.some((x) => x.id === f.id);
                const pre = enrichedBySlug.get(f.slug);
                const effPrice = pre?.effPrice ?? (f.currentPrice != null && f.currentPrice > 0 ? f.currentPrice : null);
                const effReturn = pre?.effReturn ?? f.return1Y ?? null;
                const displayName = pre?.shortName ?? resolveFundShortName(f);
                const effLogo = pre?.effLogo ?? resolveFundLogo(f);
                return (
                  <tr key={f.id} style={{ contentVisibility: 'auto', containIntrinsicSize: 'auto 64px' }} className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]">
                    <td className="py-2.5 px-1 sm:py-3 sm:px-4 text-center">
                      <button
                        type="button"
                        onClick={() => toggleCompare(f)}
                        className={`p-1.5 rounded-lg cursor-pointer hover:scale-110 active:scale-90 transition-all ${
                          selected ? 'bg-[var(--accent)] text-[var(--accent-fg)]' : 'text-[var(--ink-muted)] hover:text-[var(--ink)]'
                        }`}
                        aria-label="أضف للمقارنة"
                      >
                        <CheckSquare className="w-4 h-4" />
                      </button>
                    </td>
                    <td className="py-2.5 px-1.5 sm:py-3 sm:px-4 min-w-0">
                      <Link href={`/markets/funds/${f.slug}`} className="no-underline flex items-center gap-2.5 sm:gap-3 min-w-0">
                        {effLogo ? (
                          <img
                            src={effLogo}
                            alt={displayName}
                            width={44}
                            height={44}
                            loading="lazy"
                            decoding="async"
                            className="w-10 h-10 sm:w-11 sm:h-11 rounded-xl object-cover bg-[var(--bg)] border border-[var(--border)] shrink-0"
                          />
                        ) : (
                          <span className="w-10 h-10 sm:w-11 sm:h-11 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] font-extrabold text-[13px] sm:text-[14px] grid place-items-center shrink-0">
                            {(displayName || 'ص').slice(0, 1)}
                          </span>
                        )}
                        <div className="flex flex-col min-w-0">
                          <div className="flex items-center gap-1.5 min-w-0">
                            <strong className="text-[var(--ink)] text-[12.5px] sm:text-[13.5px] leading-snug truncate">{displayName}</strong>
                            {f.isIslamic && (
                              <span className="inline-flex items-center shrink-0 px-1.5 py-0.5 rounded-md text-[10px] font-bold bg-[var(--good-soft)] text-[var(--good)]">
                                شرعي
                              </span>
                            )}
                          </div>
                          <small className="text-[11px] sm:text-[12px] text-[var(--ink-muted)] truncate">{f.assetManagerName || f.assetManagerNameAr}</small>
                        </div>
                      </Link>
                    </td>
                    <td className="py-3 px-4 hidden sm:table-cell">
                      <span className="inline-block whitespace-nowrap px-2.5 py-1 rounded-full text-[11.5px] font-bold bg-[var(--surface-subtle)]">
                        {f.typeNameAr || 'عام'}
                      </span>
                    </td>
                    <td className="py-3 px-4 text-start font-bold hidden lg:table-cell">
                      <span className="num-ltr">{effPrice != null ? effPrice.toFixed(2) : '—'}</span>
                    </td>
                    <td className={`py-2.5 px-1.5 sm:py-3 sm:px-4 text-end sm:text-start font-extrabold whitespace-nowrap ${effReturn != null && effReturn < 0 ? 'text-[var(--bad)]' : 'text-[var(--good)]'}`}>
                      <span className="num-ltr">{effReturn != null ? `${effReturn >= 0 ? '+' : ''}${effReturn.toFixed(2)}%` : '—'}</span>
                    </td>
                    <td
                      className={`py-3 px-4 text-start font-bold whitespace-nowrap hidden md:table-cell ${
                        f.dailyChange != null && f.dailyChange > 0
                          ? 'text-[var(--good)]'
                          : f.dailyChange != null && f.dailyChange < 0
                          ? 'text-[var(--bad)]'
                          : 'text-[var(--ink-muted)]'
                      }`}
                    >
                      <span className="num-ltr">
                        {f.dailyChange != null
                          ? `${f.dailyChange > 0 ? '+' : ''}${f.dailyChange.toFixed(2)}%`
                          : '—'}
                      </span>
                    </td>
                    <td className="py-3 px-4 text-end hidden sm:table-cell">
                      <Link href={`/markets/funds/${f.slug}`} className="inline-grid place-items-center w-8 h-8 rounded-lg text-[var(--ink-muted)] hover:text-[var(--accent)]">
                        <ChevronLeft className="w-4 h-4" />
                      </Link>
                    </td>
                  </tr>
                );
              })}
            </motion.tbody>
          </table>
        )}

        {tab === 'stocks' && (
          <table className="w-full table-fixed border-collapse text-[12px] sm:text-[13.5px]">
            <thead>
              <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[11px] sm:text-[12px] text-[var(--ink-muted)]">
                <SortableTh
                  label="السهم"
                  active={stockSort.field === 'name'}
                  dir={stockSort.dir}
                  onClick={() => {
                    setStockSort((p) => ({ field: 'name', dir: p.field === 'name' && p.dir === 'asc' ? 'desc' : 'asc' }));
                    setPage(1);
                  }}
                />
                <SortableTh
                  label="القطاع"
                  active={stockSort.field === 'sector'}
                  dir={stockSort.dir}
                  className="hidden sm:table-cell sm:w-[200px] lg:w-[230px]"
                  onClick={() => {
                    setStockSort((p) => ({ field: 'sector', dir: p.field === 'sector' && p.dir === 'asc' ? 'desc' : 'asc' }));
                    setPage(1);
                  }}
                />
                <SortableTh
                  label="السعر"
                  active={stockSort.field === 'price'}
                  dir={stockSort.dir}
                  className="w-[72px] sm:w-[110px]"
                  onClick={() => {
                    setStockSort((p) => ({ field: 'price', dir: p.field === 'price' && p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  }}
                />
                <SortableTh
                  label="التغير %"
                  active={stockSort.field === 'changePct'}
                  dir={stockSort.dir}
                  className="w-[72px] sm:w-[110px]"
                  onClick={() => {
                    setStockSort((p) => ({ field: 'changePct', dir: p.field === 'changePct' && p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  }}
                />
                <SortableTh
                  label="القيمة العادلة"
                  active={stockSort.field === 'fairValue'}
                  dir={stockSort.dir}
                  className="hidden lg:table-cell lg:w-[180px]"
                  onClick={() => {
                    setStockSort((p) => ({ field: 'fairValue', dir: p.field === 'fairValue' && p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  }}
                />
                <th className="w-[68px] sm:w-[88px] py-2.5 px-1.5 sm:py-3 sm:px-4"></th>
              </tr>
            </thead>
            <motion.tbody
              key={`stocks-${loading || isPending || (Boolean(stockFilters.indexCode) && loadingIndexCode === stockFilters.indexCode) ? 'sk' : 'data'}-${shariahOnly}-${stockSort.field ?? 'def'}:${stockSort.dir}-${JSON.stringify(stockFilters)}-${search.trim()}`}
              initial={{ opacity: 0, y: 14, scale: 0.995 }}
              animate={{ opacity: 1, y: 0, scale: 1 }}
              transition={{ duration: 0.32, ease: [0.16, 1, 0.3, 1] }}
            >
              {(loading || isPending || (Boolean(stockFilters.indexCode) && loadingIndexCode === stockFilters.indexCode)) && <StocksTableSkeletonRows rows={8} />}
              {!loading && !isPending && !(Boolean(stockFilters.indexCode) && loadingIndexCode === stockFilters.indexCode) && displayedStocks.map((s) => {
                const val = computeStockValuation(s, swsMap[s.ticker.toUpperCase()]);
                const price = val.price;
                const fv = val.listFairValue.value;
                const fvSource = val.listFairValue.source;
                const isUndervalued = fv != null && price != null && fv > price;
                const hasBoard = SHARIAH_BOARD_FROZEN_TICKERS.includes((s.ticker || '').toUpperCase());
                const normShariah = (s.shariahStatus || '').toLowerCase().replace(/[-_ ]/g, '');
                const compliant = hasBoard || normShariah === 'compliant';
                const isFav = favs.includes(s.ticker);
                return (
                  <tr key={s.ticker} style={{ contentVisibility: 'auto', containIntrinsicSize: 'auto 64px' }} className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]">
                    <td className="py-2.5 px-2 sm:py-3 sm:px-4 text-start min-w-0">
                      <Link href={`/markets/stocks/${s.ticker}`} className="no-underline flex items-center gap-2.5 sm:gap-3 min-w-0">
                        <StockLogo
                          ticker={s.ticker}
                          hasLogo={tvLiveMap[s.ticker.toUpperCase()]?.hasLogo ?? true}
                          size={40}
                        />
                        <div className="flex flex-col items-start min-w-0">
                          <div className="flex items-center gap-1.5 min-w-0 max-w-full">
                            <strong className="text-[var(--ink)] truncate">{s.nameAr || s.nameEn || s.ticker}</strong>
                            {isOtcStock(s.ticker) && (
                              <span
                                title="خارج المقصورة (OTC) — التداول الإثنين والأربعاء فقط"
                                className="inline-flex items-center shrink-0 px-1.5 py-0.5 rounded-md text-[10px] font-bold bg-[var(--warn-soft)] text-[var(--warn)]"
                              >
                                خارج المقصورة
                              </span>
                            )}
                            {compliant && (
                              <span className="inline-flex items-center shrink-0 px-1.5 py-0.5 rounded-md text-[10px] font-bold bg-[var(--good-soft)] text-[var(--good)]">
                                {hasBoard ? 'لجنة شرعية' : 'شرعي'}
                              </span>
                            )}
                          </div>
                          <small className="num-ltr text-[11px] sm:text-[12px] text-[var(--ink-muted)]">{s.ticker}</small>
                        </div>
                      </Link>
                    </td>
                    <td className="py-3 px-4 text-start hidden sm:table-cell truncate">{s.sectorNameAr || 'عام'}</td>
                    <td className="py-2.5 px-1.5 sm:py-3 sm:px-4 text-start font-extrabold whitespace-nowrap">
                      <span className="num-ltr">{price != null ? price.toFixed(2) : '—'}</span>
                    </td>
                    <td
                      className={`py-2.5 px-1.5 sm:py-3 sm:px-4 text-start font-extrabold whitespace-nowrap ${
                        s.changePct != null && s.changePct > 0
                          ? 'text-[var(--good)]'
                          : s.changePct != null && s.changePct < 0
                          ? 'text-[var(--bad)]'
                          : 'text-[var(--ink-muted)]'
                      }`}
                    >
                      <span className="num-ltr">
                        {s.changePct != null
                          ? `${s.changePct > 0 ? '+' : ''}${s.changePct.toFixed(2)}%`
                          : '—'}
                      </span>
                    </td>
                    <td className="py-3 px-4 text-start hidden lg:table-cell">
                      {fv != null ? (
                        <div className="inline-flex items-center gap-1.5">
                          <span className={`num-ltr font-extrabold ${isUndervalued ? 'text-[var(--good)]' : ''}`}>
                            {fv.toFixed(2)}
                          </span>
                          {fvSource && (
                            <span className="px-1.5 py-0.5 rounded text-[10px] font-bold bg-[var(--surface-subtle)] text-[var(--ink-muted)]">
                              {fvSource}
                            </span>
                          )}
                        </div>
                      ) : (
                        <span className="num-ltr">—</span>
                      )}
                    </td>
                    <td className="py-2.5 px-1 sm:py-3 sm:px-4 text-end">
                      <div className="flex items-center justify-end gap-0.5 sm:gap-1">
                        <button
                          type="button"
                          onClick={() => toggleFav(s.ticker)}
                          className={`p-1 sm:p-1.5 rounded-lg cursor-pointer hover:scale-110 active:scale-90 transition-all ${
                            isFav ? 'text-[var(--bad)]' : 'text-[var(--ink-muted)] hover:text-[var(--bad)]'
                          }`}
                          aria-label="المفضلة"
                        >
                          <AnimatedHeartIcon filled={isFav} className="w-4 h-4" />
                        </button>
                        <Link href={`/markets/stocks/${s.ticker}`} className="inline-grid place-items-center w-7 h-7 sm:w-8 sm:h-8 rounded-lg text-[var(--ink-muted)]">
                          <ChevronLeft className="w-4 h-4" />
                        </Link>
                      </div>
                    </td>
                  </tr>
                );
              })}
            </motion.tbody>
          </table>
        )}

        {tab === 'indices' && indicesView === 'treemap' && (
          selectedTreemapIndex ? (
            <MarketTreemap
              loading={loadingIndexCode === selectedTreemapIndex.code}
              items={indexDrilldownItems}
              layoutKey={`idx-drill-${selectedTreemapIndex.code}-${indexDrilldownItems.length}-${search.trim()}`}
              breadcrumbs={[
                {
                  label: 'كل المؤشرات',
                  onClick: () => setSelectedTreemapIndex(null),
                },
                { label: selectedTreemapIndex.nameAr || selectedTreemapIndex.code },
              ]}
              title={`خريطة أسهم ${selectedTreemapIndex.nameAr || selectedTreemapIndex.code}`}
              subtitle="حجم كل مربع يمثل وزن السهم في المؤشر، واللون يمثل نسبة التغير اليومي"
              emptyMessage="لا توجد أسهم مطابقة داخل هذا المؤشر."
              headerAction={
                <div className="flex flex-wrap items-center gap-2">
                  <button
                    type="button"
                    onClick={() => {
                      const code = selectedTreemapIndex.code;
                      void ensureAllStocksLoaded();
                      void ensureIndexConstituents(code);
                      setTab('stocks');
                      setStockFilters({ ...EMPTY_STOCK_FILTERS, indexCode: code });
                      setPage(1);
                    }}
                    className="px-3 py-1.5 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-90"
                  >
                    عرض في جدول الأسهم
                  </button>
                  <Link
                    href={`/markets/indices/${encodeURIComponent(selectedTreemapIndex.code)}`}
                    className="px-3 py-1.5 rounded-xl bg-[var(--bg)] text-[var(--ink)] border border-[var(--border)] text-[12px] font-bold no-underline hover:border-[var(--accent)]"
                  >
                    صفحة المؤشر
                  </Link>
                </div>
              }
            />
          ) : (
            <MarketTreemap
              loading={loading}
              items={indexTreemapItems}
              layoutKey={`indices-map-${indexTreemapItems.length}-${search.trim()}`}
              title="الخريطة الحرارية لمؤشرات البورصة المصرية"
              subtitle="اضغط على أي مؤشر لعرض الخريطة الحرارية للأسهم المكونة له"
              onSelectItem={(item) => {
                if (!item.meta) return;
                void ensureAllStocksLoaded();
                void ensureIndexConstituents(item.meta.code);
                setSelectedTreemapIndex(item.meta);
              }}
            />
          )
        )}

        {tab === 'indices' && indicesView === 'table' && (
          <table className="w-full table-fixed lg:table-auto border-collapse text-[12px] sm:text-[13.5px]">
            <thead>
              <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[11px] sm:text-[12px] text-[var(--ink-muted)]">
                <SortableTh
                  label="المؤشر"
                  active={indexSort.field === 'name'}
                  dir={indexSort.dir}
                  onClick={() => setIndexSort((p) => ({ field: 'name', dir: p.field === 'name' && p.dir === 'asc' ? 'desc' : 'asc' }))}
                />
                <SortableTh
                  label="الرمز"
                  active={indexSort.field === 'code'}
                  dir={indexSort.dir}
                  className="w-[74px] sm:w-auto"
                  onClick={() => setIndexSort((p) => ({ field: 'code', dir: p.field === 'code' && p.dir === 'asc' ? 'desc' : 'asc' }))}
                />
                <SortableTh
                  label="القيمة"
                  active={indexSort.field === 'value'}
                  dir={indexSort.dir}
                  className="hidden lg:table-cell"
                  onClick={() => setIndexSort((p) => ({ field: 'value', dir: p.field === 'value' && p.dir === 'desc' ? 'asc' : 'desc' }))}
                />
                <SortableTh
                  label="التغير %"
                  active={indexSort.field === 'changePct'}
                  dir={indexSort.dir}
                  className="w-[68px] sm:w-auto"
                  onClick={() => setIndexSort((p) => ({ field: 'changePct', dir: p.field === 'changePct' && p.dir === 'desc' ? 'asc' : 'desc' }))}
                />
                <SortableTh
                  label="عدد الأسهم"
                  active={indexSort.field === 'count'}
                  dir={indexSort.dir}
                  className="hidden lg:table-cell"
                  onClick={() => setIndexSort((p) => ({ field: 'count', dir: p.field === 'count' && p.dir === 'desc' ? 'asc' : 'desc' }))}
                />
                <th className="w-[38px] sm:w-auto py-2.5 px-1 sm:py-3 sm:px-4"></th>
              </tr>
            </thead>
            <motion.tbody
              key={`indices-${loading || isPending ? 'sk' : 'data'}-${indexSort.field ?? 'def'}:${indexSort.dir}-${search.trim()}`}
              initial={{ opacity: 0, y: 14, scale: 0.995 }}
              animate={{ opacity: 1, y: 0, scale: 1 }}
              transition={{ duration: 0.32, ease: [0.16, 1, 0.3, 1] }}
            >
              {(loading || isPending) && <IndicesTableSkeletonRows rows={6} />}
              {!loading && !isPending && sortedIndices.map((i) => (
                <tr key={i.code} className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]">
                  <td className="py-2.5 px-2 sm:py-3 sm:px-4 text-start font-bold truncate">{i.nameAr}</td>
                  <td className="py-2.5 px-1.5 sm:py-3 sm:px-4 text-start font-extrabold text-[var(--accent)] truncate">
                    <span className="num-ltr">{i.code}</span>
                  </td>
                  <td className="py-3 px-4 text-start hidden lg:table-cell">
                    <span className="num-ltr">{i.lastValue != null ? i.lastValue.toLocaleString('en-US', { maximumFractionDigits: 2 }) : '—'}</span>
                  </td>
                  <td className={`py-2.5 px-1.5 sm:py-3 sm:px-4 text-start font-bold whitespace-nowrap ${(i.changePct ?? 0) >= 0 ? 'text-[var(--good)]' : 'text-[var(--bad)]'}`}>
                    <span className="num-ltr">{i.changePct != null ? `${i.changePct >= 0 ? '+' : ''}${i.changePct.toFixed(2)}%` : '—'}</span>
                  </td>
                  <td className="py-3 px-4 text-start hidden lg:table-cell">
                    <span className="num-ltr">{i.constituentsCount ?? i.constituentCount ?? i.stockCount ?? '—'}</span>
                  </td>
                  <td className="py-2.5 px-1 sm:py-3 sm:px-4 text-end">
                    <Link href={`/markets/indices/${encodeURIComponent(i.code)}`} className="inline-grid place-items-center w-7 h-7 sm:w-8 sm:h-8 rounded-lg text-[var(--ink-muted)]">
                      <ChevronLeft className="w-4 h-4" />
                    </Link>
                  </td>
                </tr>
              ))}
            </motion.tbody>
          </table>
        )}

        {tab === 'sectors' && sectorsView === 'treemap' && (
          selectedTreemapSector ? (
            <MarketTreemap
              loading={allStocks.length === 0}
              items={sectorDrilldownItems}
              layoutKey={`sec-drill-${selectedTreemapSector}-${sectorDrilldownItems.length}-${search.trim()}`}
              breadcrumbs={[
                {
                  label: 'كل القطاعات',
                  onClick: () => setSelectedTreemapSector(null),
                },
                { label: selectedTreemapSector },
              ]}
              title={`خريطة أسهم قطاع ${selectedTreemapSector}`}
              subtitle="اضغط على أي سهم لفتح صفحته التحليلية الكاملة"
              emptyMessage="لا توجد أسهم مطابقة داخل هذا القطاع."
              headerAction={
                <button
                  type="button"
                  onClick={() => {
                    const secName = selectedTreemapSector;
                    void ensureAllStocksLoaded();
                    setTab('stocks');
                    setStockFilters({ ...EMPTY_STOCK_FILTERS, sector: secName });
                    setPage(1);
                  }}
                  className="px-3 py-1.5 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-90"
                >
                  عرض في جدول الأسهم
                </button>
              }
            />
          ) : (
            <MarketTreemap
              loading={loading}
              items={sectorTreemapItems}
              layoutKey={`sectors-map-${sectorTreemapItems.length}-${search.trim()}`}
              title="الخريطة الحرارية لقطاعات البورصة المصرية"
              subtitle="اضغط على أي قطاع لفتح الخريطة الحرارية للأسهم المدرجة به"
              onSelectItem={(item) => {
                void ensureAllStocksLoaded();
                setSelectedTreemapSector(item.label);
              }}
            />
          )
        )}

        {tab === 'sectors' && sectorsView === 'table' && (
          <table className="w-full table-fixed lg:table-auto border-collapse text-[12px] sm:text-[13.5px]">
            <thead>
              <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[11px] sm:text-[12px] text-[var(--ink-muted)]">
                <SortableTh
                  label="القطاع"
                  active={sectorSort.field === 'name'}
                  dir={sectorSort.dir}
                  onClick={() => setSectorSort((p) => ({ field: 'name', dir: p.field === 'name' && p.dir === 'asc' ? 'desc' : 'asc' }))}
                />
                <SortableTh
                  label="عدد الأسهم"
                  active={sectorSort.field === 'count'}
                  dir={sectorSort.dir}
                  className="w-[78px] sm:w-auto"
                  onClick={() => setSectorSort((p) => ({ field: 'count', dir: p.field === 'count' && p.dir === 'desc' ? 'asc' : 'desc' }))}
                />
                <SortableTh
                  label="نسبة التوافق"
                  active={sectorSort.field === 'compliance'}
                  dir={sectorSort.dir}
                  className="w-[82px] sm:w-auto"
                  onClick={() => setSectorSort((p) => ({ field: 'compliance', dir: p.field === 'compliance' && p.dir === 'desc' ? 'asc' : 'desc' }))}
                />
              </tr>
            </thead>
            <motion.tbody
              key={`sectors-${loading || isPending ? 'sk' : 'data'}-${sectorSort.field}:${sectorSort.dir}-${search.trim()}`}
              initial={{ opacity: 0, y: 14, scale: 0.995 }}
              animate={{ opacity: 1, y: 0, scale: 1 }}
              transition={{ duration: 0.32, ease: [0.16, 1, 0.3, 1] }}
            >
              {(loading || isPending) && <SectorsTableSkeletonRows rows={8} />}
              {!loading && !isPending && sortedSectors.map((sec) => {
                const count = sec.stocksCount ?? sec.stockCount;
                const compliance = sec.complianceRatePct ?? sec.shariahCompliancePct;
                return (
                  <tr
                    key={sec.id}
                    onClick={() => {
                      void ensureAllStocksLoaded();
                      setSelectedTreemapSector(sec.nameAr);
                      setSectorsView('treemap');
                    }}
                    className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)] cursor-pointer transition-colors"
                  >
                    <td className="py-2.5 px-2.5 sm:py-3 sm:px-4 text-start font-bold truncate">{sec.nameAr}</td>
                    <td className="py-2.5 px-2 sm:py-3 sm:px-4 text-start">
                      <span className="num-ltr">{count ?? '—'}</span>
                    </td>
                    <td className="py-2.5 px-2 sm:py-3 sm:px-4 text-start">
                      <span className="num-ltr">{compliance != null ? `${compliance}%` : '—'}</span>
                    </td>
                  </tr>
                );
              })}
            </motion.tbody>
          </table>
        )}
      </div>

      {/* Infinite scroll sentinel & status */}
      {(tab === 'funds' || tab === 'stocks') && (
        <div className="mt-5 flex flex-col items-center gap-3">
          {loadingMore && (
            <div className="w-full rounded-2xl bg-[var(--surface)] border border-[var(--border)] overflow-hidden">
              <table className="w-full table-fixed sm:table-auto border-collapse">
                <tbody>
                  {tab === 'funds' ? <FundsTableSkeletonRows rows={3} /> : <StocksTableSkeletonRows rows={3} />}
                </tbody>
              </table>
            </div>
          )}
          {loadMoreError && (
            <div className="flex items-center gap-3 px-4 py-2.5 rounded-xl bg-[var(--surface)] border border-[var(--border)] text-[13px]">
              <span className="text-[var(--ink-secondary)]">تعذر تحميل المزيد من النتائج.</span>
              <button
                type="button"
                onClick={() => {
                  setLoadMoreError(false);
                  setRetryToken((t) => t + 1);
                }}
                className="px-3 py-1 rounded-lg bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer border-0"
              >
                إعادة المحاولة
              </button>
            </div>
          )}
          {!loading && !loadingMore && !hasMore && displayedCount > 20 && (
            <span className="text-[12.5px] text-[var(--ink-muted)]">تم عرض جميع النتائج</span>
          )}
          <div ref={sentinelRef} className="h-2 w-full" aria-hidden="true" />
        </div>
      )}

      <AnimatePresence>
        {showScrollTop && (
          <motion.button
            type="button"
            initial={{ opacity: 0, y: 12 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: 12 }}
            transition={{ duration: 0.18, ease: [0.16, 1, 0.3, 1] }}
            onClick={() => window.scrollTo({ top: 0, behavior: 'smooth' })}
            aria-label="العودة لأعلى الصفحة"
            className="group fixed bottom-6 start-6 z-40 inline-flex items-center gap-1.5 px-4 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[13px] font-bold shadow-lg border-0 cursor-pointer hover:opacity-95"
          >
            <ArrowUp className="w-4 h-4 transition-transform duration-200 group-hover:-translate-y-1" />
            <span>لأعلى</span>
          </motion.button>
        )}
      </AnimatePresence>
    </div>
    </MotionConfig>
  );
}

function SortableTh({
  label,
  active,
  dir,
  onClick,
  className = '',
}: {
  label: string;
  active: boolean;
  dir: SortDir;
  onClick: () => void;
  className?: string;
}) {
  return (
    <th className={`py-2.5 px-1.5 sm:py-3 sm:px-4 text-start ${className}`}>
      <button
        type="button"
        onClick={onClick}
        className={`group inline-flex items-center gap-1 font-bold cursor-pointer bg-transparent border-0 p-0 text-inherit hover:text-[var(--ink)] ${
          active ? 'text-[var(--accent)]' : ''
        }`}
      >
        <span>{label}</span>
        {active ? (
          <SortDirectionArrow dir={dir} className="w-3.5 h-3.5" />
        ) : (
          <ArrowUpDown className="w-3 h-3 opacity-45 shrink-0 transition-transform duration-200 group-hover:scale-110" />
        )}
      </button>
    </th>
  );
}
