'use client';

import React, { useEffect, useMemo, useState } from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import {
  ArrowDown,
  ArrowUp,
  ArrowUpDown,
  BarChart3,
  CheckSquare,
  ChevronLeft,
  ChevronRight,
  Heart,
  Layers,
  PieChart,
  Search,
  ShieldCheck,
  SlidersHorizontal,
  TrendingUp,
  X,
} from 'lucide-react';
import { apiFetch } from '@/lib/api';
import { matchStartaFund, type StartaFundSnapshot } from '@/lib/fund-description';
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
}

interface MarketSnapshotItem {
  kind: string;
  code: string;
  value?: number | null;
  changePct?: number | null;
}

const FAV_KEY = 'meezan_fav_symbols';

export default function MarketsPage() {
  const [tab, setTab] = useState<MarketTab>('funds');
  const [search, setSearch] = useState('');
  const [shariahOnly, setShariahOnly] = useState(false);
  const [sortBy, setSortBy] = useState('return1Y');
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(false);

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
  const [showFilters, setShowFilters] = useState(false);
  const [stockFilters, setStockFilters] = useState<StockFilterState>(EMPTY_STOCK_FILTERS);

  const [fundSort, setFundSort] = useState<{ field: 'name' | 'price' | 'return1Y'; dir: SortDir }>({
    field: 'return1Y',
    dir: 'desc',
  });
  const [stockSort, setStockSort] = useState<{ field: StockSortField | null; dir: SortDir }>({
    field: null,
    dir: 'desc',
  });
  const [indexSort, setIndexSort] = useState<{
    field: 'name' | 'code' | 'value' | 'changePct' | 'count' | null;
    dir: SortDir;
  }>({ field: null, dir: 'desc' });
  const [sectorSort, setSectorSort] = useState<{
    field: 'name' | 'count' | 'compliance';
    dir: SortDir;
  }>({ field: 'count', dir: 'desc' });

  const filtersActive = hasActiveStockFilters(stockFilters);
  const activeFilterCount = countActiveStockFilters(stockFilters);
  const customFundSortActive = fundSort.field !== 'return1Y' || fundSort.dir !== 'desc' || startaFunds.length > 0;
  const customStockSortActive = filtersActive || stockSort.field !== null;

  useEffect(() => {
    try {
      const raw = localStorage.getItem(FAV_KEY);
      if (raw) setFavs(JSON.parse(raw));
    } catch {
      // ignore
    }
    fetch('/data/egx-growth-peg.json')
      .then((r) => (r.ok ? r.json() : null))
      .then((d: { stocks?: Record<string, SwsStockMetrics> } | null) => {
        if (!d?.stocks) return;
        const map: Record<string, SwsStockMetrics> = {};
        for (const [k, v] of Object.entries(d.stocks)) {
          map[k.toUpperCase()] = v;
        }
        setSwsMap(map);
      })
      .catch(() => {});
    fetch('/data/starta-funds.json')
      .then((r) => (r.ok ? r.json() : null))
      .then((d: { funds?: StartaFundSnapshot[] } | null) => {
        if (Array.isArray(d?.funds)) setStartaFunds(d.funds);
      })
      .catch(() => {});
  }, []);

  useEffect(() => {
    let active = true;
    (async () => {
      setLoading(true);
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
              setFunds(res.items || []);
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
          } else {
            const qs = new URLSearchParams({ page: String(page), pageSize: '20' });
            if (search.trim()) qs.set('search', search.trim());
            if (shariahOnly) qs.set('shariahStatus', 'Compliant');
            if (sortBy) qs.set('sortBy', sortBy);
            const res = await apiFetch<{ items: StockRow[]; totalCount: number }>(`/api/stocks?${qs}`);
            if (active) {
              setStocks(res.items || []);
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
            const enriched = (Array.isArray(list) ? list : []).map((idx) => {
              const snap = snapMap.get(norm(idx.code));
              return {
                ...idx,
                lastValue: idx.lastValue ?? snap?.value ?? null,
                changePct: idx.changePct ?? snap?.changePct ?? null,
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
        // ignore
      } finally {
        if (active) setLoading(false);
      }
    })();
    return () => {
      active = false;
    };
  }, [tab, search, shariahOnly, sortBy, page, customFundSortActive, customStockSortActive, allFunds.length, allStocks.length]);

  const filteredAndSortedFunds = useMemo(() => {
    if (!customFundSortActive) return [];
    const q = search.trim().toLowerCase();
    const filtered = allFunds.filter((f) => {
      if (shariahOnly && !f.isIslamic) return false;
      if (q) {
        const hay = `${f.displayName || ''} ${f.nameAr || ''} ${f.nameEn || ''} ${f.assetManagerName || ''} ${f.assetManagerNameAr || ''}`.toLowerCase();
        if (!hay.includes(q)) return false;
      }
      return true;
    });
    const mult = fundSort.dir === 'asc' ? 1 : -1;
    return [...filtered].sort((a, b) => {
      if (fundSort.field === 'name') {
        return (a.displayName || a.nameAr).localeCompare(b.displayName || b.nameAr, 'ar') * mult;
      }
      const ma = matchStartaFund(a, startaFunds);
      const mb = matchStartaFund(b, startaFunds);
      const va =
        fundSort.field === 'price'
          ? ma?.latestNav != null && ma.latestNav > 0
            ? ma.latestNav
            : a.currentPrice != null && a.currentPrice > 0
            ? a.currentPrice
            : null
          : ma?.returnYtd ?? ma?.return1Y ?? a.return1Y ?? null;
      const vb =
        fundSort.field === 'price'
          ? mb?.latestNav != null && mb.latestNav > 0
            ? mb.latestNav
            : b.currentPrice != null && b.currentPrice > 0
            ? b.currentPrice
            : null
          : mb?.returnYtd ?? mb?.return1Y ?? b.return1Y ?? null;
      if (va == null && vb == null) return 0;
      if (va == null) return 1;
      if (vb == null) return -1;
      return (va - vb) * mult;
    });
  }, [customFundSortActive, allFunds, search, shariahOnly, fundSort, startaFunds]);

  const displayedFunds = useMemo(() => {
    if (!customFundSortActive) return funds;
    const start = (page - 1) * 20;
    return filteredAndSortedFunds.slice(start, start + 20);
  }, [customFundSortActive, funds, filteredAndSortedFunds, page]);

  const filteredAllStocks = useMemo(() => {
    if (!customStockSortActive) return [];
    const filtered = filterStocks(allStocks, swsMap, stockFilters, search, shariahOnly);
    return stockSort.field ? sortStocks(filtered, swsMap, stockSort.field, stockSort.dir) : filtered;
  }, [customStockSortActive, allStocks, swsMap, stockFilters, search, shariahOnly, stockSort]);

  const displayedStocks = useMemo(() => {
    if (!customStockSortActive) return stocks;
    const start = (page - 1) * 20;
    return filteredAllStocks.slice(start, start + 20);
  }, [customStockSortActive, stocks, filteredAllStocks, page]);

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
      : totalCount;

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

  const totalPages = Math.max(1, Math.ceil(effectiveTotalCount / 20));

  return (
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
      <div className="flex flex-col lg:flex-row lg:items-center justify-between gap-3 mb-5">
        <div className="inline-flex flex-wrap gap-1 p-1 rounded-2xl bg-[var(--surface)] border border-[var(--border)]">
          {(
            [
              { id: 'funds', label: 'الصناديق', icon: PieChart },
              { id: 'stocks', label: 'الأسهم', icon: TrendingUp },
              { id: 'indices', label: 'المؤشرات', icon: BarChart3 },
              { id: 'sectors', label: 'القطاعات', icon: Layers },
            ] as const
          ).map((t) => {
            const Icon = t.icon;
            const active = tab === t.id;
            return (
              <button
                key={t.id}
                type="button"
                onClick={() => {
                  setTab(t.id);
                  setPage(1);
                  setSortBy(t.id === 'funds' ? 'return1Y' : 'changePct');
                }}
                className={`relative inline-flex items-center gap-1.5 px-4 py-2 rounded-xl text-[13.5px] font-bold cursor-pointer ${
                  active ? 'text-[var(--accent-fg)]' : 'text-[var(--ink-secondary)]'
                }`}
              >
                {active && (
                  <motion.span
                    layoutId="markets-tab-pill"
                    transition={{ type: 'spring', stiffness: 380, damping: 30 }}
                    className="absolute inset-0 rounded-xl bg-[var(--accent)]"
                  />
                )}
                <Icon className="w-4 h-4 relative z-10" />
                <span className="relative z-10">{t.label}</span>
              </button>
            );
          })}
        </div>

        <div className="flex flex-wrap items-center gap-2.5">
          <div className="flex items-center gap-2 px-3.5 py-2 rounded-xl bg-[var(--surface)] border border-[var(--border)] min-w-[220px]">
            <Search className="w-4 h-4 text-[var(--ink-muted)]" />
            <input
              type="search"
              value={search}
              onChange={(e) => {
                setSearch(e.target.value);
                setPage(1);
              }}
              placeholder="ابحث بالاسم أو الكود..."
              className="w-full bg-transparent outline-none text-[13.5px]"
            />
          </div>

          {(tab === 'funds' || tab === 'stocks') && (
            <button
              type="button"
              onClick={() => {
                setShariahOnly((v) => !v);
                setPage(1);
              }}
              className={`inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl border text-[13px] font-bold cursor-pointer ${
                shariahOnly
                  ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
                  : 'border-[var(--border)] bg-[var(--surface)] text-[var(--ink-secondary)]'
              }`}
            >
              <ShieldCheck className="w-4 h-4" />
              <span>متوافق شرعياً فقط</span>
            </button>
          )}

          {tab === 'funds' && (
            <div className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl border border-[var(--border)] bg-[var(--surface)] text-[12.5px]">
              <span className="text-[var(--ink-muted)] font-bold">ترتيب:</span>
              <select
                value={fundSort.field}
                onChange={(e) => {
                  setFundSort((p) => ({ ...p, field: e.target.value as 'name' | 'price' | 'return1Y' }));
                  setPage(1);
                }}
                className="bg-transparent font-bold text-[var(--ink)] outline-none cursor-pointer"
              >
                <option value="return1Y">عائد العام الحالي</option>
                <option value="price">سعر الوثيقة</option>
                <option value="name">الاسم</option>
              </select>
              <button
                type="button"
                onClick={() => {
                  setFundSort((p) => ({ ...p, dir: p.dir === 'desc' ? 'asc' : 'desc' }));
                  setPage(1);
                }}
                className="p-1 rounded-lg hover:bg-[var(--surface-subtle)] cursor-pointer text-[var(--accent)]"
                title={fundSort.dir === 'desc' ? 'تنازلي' : 'تصاعدي'}
              >
                {fundSort.dir === 'desc' ? <ArrowDown className="w-3.5 h-3.5" /> : <ArrowUp className="w-3.5 h-3.5" />}
              </button>
            </div>
          )}

          {tab === 'stocks' && (
            <>
              <div className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl border border-[var(--border)] bg-[var(--surface)] text-[12.5px]">
                <span className="text-[var(--ink-muted)] font-bold">ترتيب:</span>
                <select
                  value={stockSort.field ?? ''}
                  onChange={(e) => {
                    const v = e.target.value as StockSortField | '';
                    setStockSort((p) => ({ ...p, field: v ? v : null }));
                    setPage(1);
                  }}
                  className="bg-transparent font-bold text-[var(--ink)] outline-none cursor-pointer"
                >
                  <option value="">الافتراضي</option>
                  <option value="fairValue">القيمة العادلة</option>
                  <option value="price">السعر</option>
                  <option value="pe">P/E</option>
                  <option value="peg">PEG</option>
                  <option value="earningsGrowth">نمو الأرباح %</option>
                  <option value="sector">القطاع</option>
                  <option value="name">الاسم</option>
                </select>
                {stockSort.field && (
                  <button
                    type="button"
                    onClick={() => {
                      setStockSort((p) => ({ ...p, dir: p.dir === 'desc' ? 'asc' : 'desc' }));
                      setPage(1);
                    }}
                    className="p-1 rounded-lg hover:bg-[var(--surface-subtle)] cursor-pointer text-[var(--accent)]"
                    title={stockSort.dir === 'desc' ? 'تنازلي' : 'تصاعدي'}
                  >
                    {stockSort.dir === 'desc' ? <ArrowDown className="w-3.5 h-3.5" /> : <ArrowUp className="w-3.5 h-3.5" />}
                  </button>
                )}
              </div>

              <button
                type="button"
                onClick={() => {
                  setShowFilters((v) => !v);
                  if (allStocks.length === 0) {
                    Promise.all([
                      apiFetch<{ items: StockRow[] }>('/api/stocks?page=1&pageSize=100').catch(() => ({ items: [] })),
                      apiFetch<{ items: StockRow[] }>('/api/stocks?page=2&pageSize=100').catch(() => ({ items: [] })),
                      apiFetch<{ items: StockRow[] }>('/api/stocks?page=3&pageSize=100').catch(() => ({ items: [] })),
                    ]).then((pages) => {
                      setAllStocks([...(pages[0].items || []), ...(pages[1].items || []), ...(pages[2].items || [])]);
                    });
                  }
                }}
                className={`inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl border text-[13px] font-bold cursor-pointer ${
                  showFilters || filtersActive
                    ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
                    : 'border-[var(--border)] bg-[var(--surface)] text-[var(--ink-secondary)]'
                }`}
              >
                <SlidersHorizontal className="w-4 h-4" />
                <span>فلاتر متقدمة</span>
                {activeFilterCount > 0 && (
                  <span className="px-1.5 py-0.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[11px] num-ltr">
                    {activeFilterCount}
                  </span>
                )}
              </button>
            </>
          )}
        </div>
      </div>

      {/* Advanced Stock Screener Panel */}
      {tab === 'stocks' && showFilters && (
        <div className="mb-5 rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-5 shadow-sm">
          <div className="flex flex-wrap items-center justify-between gap-2 mb-4">
            <div className="flex flex-wrap items-center gap-2">
              <strong className="text-[13.5px]">فلاتر سريعة:</strong>
              <button
                type="button"
                onClick={() => {
                  setStockFilters({ ...EMPTY_STOCK_FILTERS, maxPe: '10', maxPb: '1.5' });
                  setPage(1);
                }}
                className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--bg)] border border-[var(--border)] hover:border-[var(--accent)] cursor-pointer"
              >
                أسهم قيمة (P/E ≤ 10, P/B ≤ 1.5)
              </button>
              <button
                type="button"
                onClick={() => {
                  setStockFilters({ ...EMPTY_STOCK_FILTERS, maxPeg: '1' });
                  setPage(1);
                }}
                className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--bg)] border border-[var(--border)] hover:border-[var(--accent)] cursor-pointer"
              >
                نمو بسعر عادل (PEG ≤ 1)
              </button>
              <button
                type="button"
                onClick={() => {
                  setStockFilters({ ...EMPTY_STOCK_FILTERS, minEarningsGrowth: '20' });
                  setPage(1);
                }}
                className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--bg)] border border-[var(--border)] hover:border-[var(--accent)] cursor-pointer"
              >
                نمو قوي (أرباح ≥ 20%)
              </button>
              <button
                type="button"
                onClick={() => {
                  setStockFilters({ ...EMPTY_STOCK_FILTERS, undervaluedOnly: true });
                  setPage(1);
                }}
                className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--bg)] border border-[var(--border)] hover:border-[var(--accent)] cursor-pointer"
              >
                أقل من القيمة العادلة
              </button>
            </div>
            {filtersActive && (
              <button
                type="button"
                onClick={() => {
                  setStockFilters(EMPTY_STOCK_FILTERS);
                  setPage(1);
                }}
                className="text-[12.5px] font-bold text-[var(--bad)] inline-flex items-center gap-1 cursor-pointer"
              >
                <X className="w-3.5 h-3.5" />
                <span>إعادة ضبط</span>
              </button>
            )}
          </div>

          <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3">
            <label className="flex flex-col gap-1 text-[12px] text-[var(--ink-muted)] font-bold">
              <span>أقصى P/E</span>
              <input
                type="number"
                step="0.5"
                placeholder="مثال: 12"
                value={stockFilters.maxPe}
                onChange={(e) => {
                  setStockFilters((p) => ({ ...p, maxPe: e.target.value }));
                  setPage(1);
                }}
                className="num-ltr px-3 py-2 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[var(--ink)] text-[13px] outline-none"
              />
            </label>
            <label className="flex flex-col gap-1 text-[12px] text-[var(--ink-muted)] font-bold">
              <span>أقصى P/B</span>
              <input
                type="number"
                step="0.1"
                placeholder="مثال: 1.5"
                value={stockFilters.maxPb}
                onChange={(e) => {
                  setStockFilters((p) => ({ ...p, maxPb: e.target.value }));
                  setPage(1);
                }}
                className="num-ltr px-3 py-2 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[var(--ink)] text-[13px] outline-none"
              />
            </label>
            <label className="flex flex-col gap-1 text-[12px] text-[var(--ink-muted)] font-bold">
              <span>أقصى PEG</span>
              <input
                type="number"
                step="0.1"
                placeholder="مثال: 1"
                value={stockFilters.maxPeg}
                onChange={(e) => {
                  setStockFilters((p) => ({ ...p, maxPeg: e.target.value }));
                  setPage(1);
                }}
                className="num-ltr px-3 py-2 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[var(--ink)] text-[13px] outline-none"
              />
            </label>
            <label className="flex flex-col gap-1 text-[12px] text-[var(--ink-muted)] font-bold">
              <span>أدنى نمو أرباح %</span>
              <input
                type="number"
                step="1"
                placeholder="مثال: 15"
                value={stockFilters.minEarningsGrowth}
                onChange={(e) => {
                  setStockFilters((p) => ({ ...p, minEarningsGrowth: e.target.value }));
                  setPage(1);
                }}
                className="num-ltr px-3 py-2 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[var(--ink)] text-[13px] outline-none"
              />
            </label>
            <label className="flex flex-col gap-1 text-[12px] text-[var(--ink-muted)] font-bold">
              <span>أدنى نمو إيرادات %</span>
              <input
                type="number"
                step="1"
                placeholder="مثال: 10"
                value={stockFilters.minRevenueGrowth}
                onChange={(e) => {
                  setStockFilters((p) => ({ ...p, minRevenueGrowth: e.target.value }));
                  setPage(1);
                }}
                className="num-ltr px-3 py-2 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[var(--ink)] text-[13px] outline-none"
              />
            </label>
            <label className="flex flex-col gap-1 text-[12px] text-[var(--ink-muted)] font-bold">
              <span>القطاع</span>
              <select
                value={stockFilters.sector}
                onChange={(e) => {
                  setStockFilters((p) => ({ ...p, sector: e.target.value }));
                  setPage(1);
                }}
                className="px-3 py-2 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[var(--ink)] text-[13px] outline-none"
              >
                <option value="">كل القطاعات</option>
                {stockSectorOptions.map((sec) => (
                  <option key={sec} value={sec}>{sec}</option>
                ))}
              </select>
            </label>
          </div>

          <label className="mt-3 inline-flex items-center gap-2 text-[13px] font-bold cursor-pointer">
            <input
              type="checkbox"
              checked={stockFilters.undervaluedOnly}
              onChange={(e) => {
                setStockFilters((p) => ({ ...p, undervaluedOnly: e.target.checked }));
                setPage(1);
              }}
              className="accent-[var(--accent)] w-4 h-4"
            />
            <span>أقل من القيمة العادلة فقط (السهم يتداول بخصم عن قيمته العادلة)</span>
          </label>
        </div>
      )}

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
              const effRet = matched?.returnYtd ?? matched?.return1Y ?? cf.return1Y ?? null;
              return (
                <div key={cf.id} className="p-4 rounded-xl bg-[var(--bg)] border border-[var(--border)]">
                  <strong className="block text-[14px] mb-2">{cf.nameAr}</strong>
                  <div className="text-[12.5px] flex justify-between py-1 border-b border-[var(--border)]">
                    <span className="text-[var(--ink-muted)]">عائد العام الحالي</span>
                    <strong className="num-ltr text-[var(--good)]">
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

      <div className="text-[12.5px] text-[var(--ink-muted)] mb-3">
        {loading ? 'جاري التحميل...' : `عرض ${effectiveTotalCount.toLocaleString('en-US')} نتيجة`}
      </div>

      {/* TABLES */}
      <div className={`rounded-2xl bg-[var(--surface)] border border-[var(--border)] shadow-sm ${tab === 'funds' ? 'overflow-hidden sm:overflow-x-auto' : 'overflow-x-auto'}`}>
        {tab === 'funds' && (
          <table className="w-full table-fixed sm:table-auto border-collapse text-[12.5px] sm:text-[13.5px]">
            <thead>
              <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[11px] sm:text-[12px] text-[var(--ink-muted)]">
                <th className="w-10 sm:w-auto py-2.5 px-1 sm:py-3 sm:px-4 text-center">مقارنة</th>
                <SortableTh
                  label="الصندوق ومدير الأصول"
                  active={fundSort.field === 'name'}
                  dir={fundSort.dir}
                  onClick={() => {
                    setFundSort((p) => ({ field: 'name', dir: p.field === 'name' && p.dir === 'asc' ? 'desc' : 'asc' }));
                    setPage(1);
                  }}
                />
                <th className="py-3 px-4 text-start hidden sm:table-cell">النوع</th>
                <th className="w-[60px] sm:w-auto py-2.5 px-1 sm:py-3 sm:px-4 text-center sm:text-start">الشرعية</th>
                <SortableTh
                  label="سعر الوثيقة"
                  active={fundSort.field === 'price'}
                  dir={fundSort.dir}
                  className="hidden md:table-cell"
                  onClick={() => {
                    setFundSort((p) => ({ field: 'price', dir: p.field === 'price' && p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  }}
                />
                <SortableTh
                  label="العام الحالي"
                  active={fundSort.field === 'return1Y'}
                  dir={fundSort.dir}
                  className="w-[76px] sm:w-auto"
                  onClick={() => {
                    setFundSort((p) => ({ field: 'return1Y', dir: p.field === 'return1Y' && p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  }}
                />
                <th className="py-3 px-4 hidden sm:table-cell"></th>
              </tr>
            </thead>
            <tbody>
              {loading && displayedFunds.length === 0
                ? [0, 1, 2, 3, 4, 5].map((i) => (
                    <tr key={`sk-${i}`} className="border-b border-[var(--border)] last:border-b-0">
                      <td className="py-3 px-2 text-center">
                        <div className="w-4 h-4 mx-auto rounded bg-[var(--surface-subtle)] animate-pulse" />
                      </td>
                      <td className="py-3 px-2 sm:px-4">
                        <div className="flex items-center gap-2.5">
                          <div className="w-8 h-8 sm:w-9 sm:h-9 rounded-xl bg-[var(--surface-subtle)] animate-pulse shrink-0" />
                          <div className="flex flex-col gap-1.5 flex-1">
                            <div className="h-3.5 w-36 max-w-full rounded bg-[var(--surface-subtle)] animate-pulse" />
                            <div className="h-3 w-24 rounded bg-[var(--surface-subtle)] animate-pulse" />
                          </div>
                        </div>
                      </td>
                      <td className="py-3 px-4 hidden sm:table-cell">
                        <div className="h-6 w-20 rounded-full bg-[var(--surface-subtle)] animate-pulse" />
                      </td>
                      <td className="py-3 px-2 sm:px-4">
                        <div className="h-6 w-14 rounded-full bg-[var(--surface-subtle)] animate-pulse mx-auto sm:mx-0" />
                      </td>
                      <td className="py-3 px-4 hidden md:table-cell">
                        <div className="h-4 w-14 rounded bg-[var(--surface-subtle)] animate-pulse" />
                      </td>
                      <td className="py-3 px-2 sm:px-4">
                        <div className="h-4 w-14 rounded bg-[var(--surface-subtle)] animate-pulse ms-auto sm:ms-0" />
                      </td>
                      <td className="py-3 px-4 hidden sm:table-cell"></td>
                    </tr>
                  ))
                : displayedFunds.map((f) => {
                const selected = compareIds.some((x) => x.id === f.id);
                const matched = matchStartaFund(f, startaFunds);
                const effPrice =
                  matched?.latestNav != null && matched.latestNav > 0
                    ? matched.latestNav
                    : f.currentPrice != null && f.currentPrice > 0
                    ? f.currentPrice
                    : null;
                const effReturnYtd = matched?.returnYtd ?? matched?.return1Y ?? f.return1Y ?? null;
                const effLogo = f.logoUrl || matched?.logoUrl || null;
                return (
                  <tr key={f.id} className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]">
                    <td className="py-2.5 px-1 sm:py-3 sm:px-4 text-center">
                      <button
                        type="button"
                        onClick={() => toggleCompare(f)}
                        className={`p-1.5 rounded-lg cursor-pointer ${
                          selected ? 'bg-[var(--accent)] text-[var(--accent-fg)]' : 'text-[var(--ink-muted)]'
                        }`}
                        aria-label="أضف للمقارنة"
                      >
                        <CheckSquare className="w-4 h-4" />
                      </button>
                    </td>
                    <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
                      <Link href={`/markets/funds/${f.slug}`} className="no-underline flex items-center gap-2 sm:gap-3 min-w-0">
                        {effLogo ? (
                          <img
                            src={effLogo}
                            alt={f.displayName || f.nameAr}
                            className="w-8 h-8 sm:w-9 sm:h-9 rounded-xl object-cover bg-[var(--bg)] border border-[var(--border)] shrink-0"
                          />
                        ) : (
                          <span className="w-8 h-8 sm:w-9 sm:h-9 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] font-extrabold text-[12px] sm:text-[13px] grid place-items-center shrink-0">
                            {(f.displayName || f.nameAr || 'ص').slice(0, 1)}
                          </span>
                        )}
                        <div className="flex flex-col min-w-0">
                          <strong className="text-[var(--ink)] text-[12.5px] sm:text-[13.5px] leading-snug line-clamp-2">{f.displayName || f.nameAr}</strong>
                          <small className="text-[11px] sm:text-[12px] text-[var(--ink-muted)] truncate">{f.assetManagerName || f.assetManagerNameAr}</small>
                        </div>
                      </Link>
                    </td>
                    <td className="py-3 px-4 hidden sm:table-cell">
                      <span className="px-2.5 py-1 rounded-full text-[11.5px] font-bold bg-[var(--surface-subtle)]">
                        {f.typeNameAr || 'عام'}
                      </span>
                    </td>
                    <td className="py-2.5 px-1 sm:py-3 sm:px-4 text-center sm:text-start">
                      <span className={`px-2 py-0.5 sm:px-2.5 sm:py-1 rounded-full text-[10.5px] sm:text-[11.5px] font-bold whitespace-nowrap ${f.isIslamic ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--surface-subtle)]'}`}>
                        {f.isIslamic ? 'شرعي' : 'تقليدي'}
                      </span>
                    </td>
                    <td className="py-3 px-4 text-start font-bold hidden md:table-cell">
                      <span className="num-ltr">{effPrice != null ? effPrice.toFixed(2) : '—'}</span>
                    </td>
                    <td className={`py-2.5 px-1.5 sm:py-3 sm:px-4 text-end sm:text-start font-extrabold whitespace-nowrap ${effReturnYtd != null && effReturnYtd < 0 ? 'text-[var(--bad)]' : 'text-[var(--good)]'}`}>
                      <span className="num-ltr">{effReturnYtd != null ? `${effReturnYtd >= 0 ? '+' : ''}${effReturnYtd.toFixed(2)}%` : '—'}</span>
                    </td>
                    <td className="py-3 px-4 text-end hidden sm:table-cell">
                      <Link href={`/markets/funds/${f.slug}`} className="inline-grid place-items-center w-8 h-8 rounded-lg text-[var(--ink-muted)] hover:text-[var(--accent)]">
                        <ChevronLeft className="w-4 h-4" />
                      </Link>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        )}

        {tab === 'stocks' && (
          <table className="w-full border-collapse text-[13.5px]">
            <thead>
              <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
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
                  className="hidden sm:table-cell"
                  onClick={() => {
                    setStockSort((p) => ({ field: 'sector', dir: p.field === 'sector' && p.dir === 'asc' ? 'desc' : 'asc' }));
                    setPage(1);
                  }}
                />
                <th className="py-3 px-4 text-start">الشرعية</th>
                <SortableTh
                  label="السعر"
                  active={stockSort.field === 'price'}
                  dir={stockSort.dir}
                  onClick={() => {
                    setStockSort((p) => ({ field: 'price', dir: p.field === 'price' && p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  }}
                />
                <SortableTh
                  label="القيمة العادلة"
                  active={stockSort.field === 'fairValue'}
                  dir={stockSort.dir}
                  onClick={() => {
                    setStockSort((p) => ({ field: 'fairValue', dir: p.field === 'fairValue' && p.dir === 'desc' ? 'asc' : 'desc' }));
                    setPage(1);
                  }}
                />
                <th className="py-3 px-4"></th>
              </tr>
            </thead>
            <tbody>
              {displayedStocks.map((s) => {
                const val = computeStockValuation(s, swsMap[s.ticker.toUpperCase()]);
                const price = val.price;
                const fv = val.listFairValue.value;
                const fvSource = val.listFairValue.source;
                const isUndervalued = fv != null && price != null && fv > price;
                const hasBoard = SHARIAH_BOARD_FROZEN_TICKERS.includes((s.ticker || '').toUpperCase());
                const normShariah = (s.shariahStatus || '').toLowerCase().replace(/[-_ ]/g, '');
                const compliant = hasBoard || normShariah === 'compliant';
                const nonCompliant = !hasBoard && (normShariah === 'noncompliant' || normShariah === 'haram');
                const isFav = favs.includes(s.ticker);
                return (
                  <tr key={s.ticker} className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]">
                    <td className="py-3 px-4 text-start">
                      <Link href={`/markets/stocks/${s.ticker}`} className="no-underline flex flex-col items-start">
                        <strong className="text-[var(--ink)]">{s.nameAr || s.nameEn || s.ticker}</strong>
                        <small className="num-ltr text-[12px] text-[var(--ink-muted)]">{s.ticker}</small>
                      </Link>
                    </td>
                    <td className="py-3 px-4 text-start hidden sm:table-cell">{s.sectorNameAr || 'عام'}</td>
                    <td className="py-3 px-4 text-start">
                      <span className={`px-2.5 py-1 rounded-full text-[11.5px] font-bold ${compliant ? 'bg-[var(--good-soft)] text-[var(--good)]' : nonCompliant ? 'bg-[var(--bad-soft)] text-[var(--bad)]' : 'bg-[var(--surface-subtle)]'}`}>
                        {hasBoard ? 'يوجد لجنة شرعية' : compliant ? 'متوافق' : nonCompliant ? 'غير متوافق' : 'قيد المراجعة'}
                      </span>
                    </td>
                    <td className="py-3 px-4 text-start font-extrabold">
                      <span className="num-ltr">{price != null ? price.toFixed(2) : '—'}</span>
                    </td>
                    <td className="py-3 px-4 text-start">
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
                    <td className="py-3 px-4 text-end flex items-center justify-end gap-1">
                      <button
                        type="button"
                        onClick={() => toggleFav(s.ticker)}
                        className={`p-1.5 rounded-lg cursor-pointer ${isFav ? 'text-[var(--bad)]' : 'text-[var(--ink-muted)]'}`}
                        aria-label="المفضلة"
                      >
                        <Heart className="w-4 h-4" />
                      </button>
                      <Link href={`/markets/stocks/${s.ticker}`} className="inline-grid place-items-center w-8 h-8 rounded-lg text-[var(--ink-muted)]">
                        <ChevronLeft className="w-4 h-4" />
                      </Link>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        )}

        {tab === 'indices' && (
          <table className="w-full border-collapse text-[13.5px]">
            <thead>
              <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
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
                  onClick={() => setIndexSort((p) => ({ field: 'code', dir: p.field === 'code' && p.dir === 'asc' ? 'desc' : 'asc' }))}
                />
                <SortableTh
                  label="القيمة"
                  active={indexSort.field === 'value'}
                  dir={indexSort.dir}
                  onClick={() => setIndexSort((p) => ({ field: 'value', dir: p.field === 'value' && p.dir === 'desc' ? 'asc' : 'desc' }))}
                />
                <SortableTh
                  label="التغير %"
                  active={indexSort.field === 'changePct'}
                  dir={indexSort.dir}
                  onClick={() => setIndexSort((p) => ({ field: 'changePct', dir: p.field === 'changePct' && p.dir === 'desc' ? 'asc' : 'desc' }))}
                />
                <SortableTh
                  label="عدد الأسهم"
                  active={indexSort.field === 'count'}
                  dir={indexSort.dir}
                  onClick={() => setIndexSort((p) => ({ field: 'count', dir: p.field === 'count' && p.dir === 'desc' ? 'asc' : 'desc' }))}
                />
                <th className="py-3 px-4"></th>
              </tr>
            </thead>
            <tbody>
              {sortedIndices.map((i) => (
                <tr key={i.code} className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]">
                  <td className="py-3 px-4 text-start font-bold">{i.nameAr}</td>
                  <td className="py-3 px-4 text-start font-extrabold text-[var(--accent)]">
                    <span className="num-ltr">{i.code}</span>
                  </td>
                  <td className="py-3 px-4 text-start">
                    <span className="num-ltr">{i.lastValue != null ? i.lastValue.toLocaleString('en-US', { maximumFractionDigits: 2 }) : '—'}</span>
                  </td>
                  <td className={`py-3 px-4 text-start font-bold ${(i.changePct ?? 0) >= 0 ? 'text-[var(--good)]' : 'text-[var(--bad)]'}`}>
                    <span className="num-ltr">{i.changePct != null ? `${i.changePct >= 0 ? '+' : ''}${i.changePct.toFixed(2)}%` : '—'}</span>
                  </td>
                  <td className="py-3 px-4 text-start">
                    <span className="num-ltr">{i.constituentsCount ?? i.constituentCount ?? i.stockCount ?? '—'}</span>
                  </td>
                  <td className="py-3 px-4 text-end">
                    <Link href={`/markets/indices/${i.code}`} className="inline-grid place-items-center w-8 h-8 rounded-lg text-[var(--ink-muted)]">
                      <ChevronLeft className="w-4 h-4" />
                    </Link>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}

        {tab === 'sectors' && (
          <table className="w-full border-collapse text-[13.5px]">
            <thead>
              <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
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
                  onClick={() => setSectorSort((p) => ({ field: 'count', dir: p.field === 'count' && p.dir === 'desc' ? 'asc' : 'desc' }))}
                />
                <SortableTh
                  label="نسبة التوافق"
                  active={sectorSort.field === 'compliance'}
                  dir={sectorSort.dir}
                  onClick={() => setSectorSort((p) => ({ field: 'compliance', dir: p.field === 'compliance' && p.dir === 'desc' ? 'asc' : 'desc' }))}
                />
              </tr>
            </thead>
            <tbody>
              {sortedSectors.map((sec) => {
                const count = sec.stocksCount ?? sec.stockCount;
                const compliance = sec.complianceRatePct ?? sec.shariahCompliancePct;
                return (
                  <tr key={sec.id} className="border-b border-[var(--border)] last:border-b-0">
                    <td className="py-3 px-4 text-start font-bold">{sec.nameAr}</td>
                    <td className="py-3 px-4 text-start">
                      <span className="num-ltr">{count ?? '—'}</span>
                    </td>
                    <td className="py-3 px-4 text-start">
                      <span className="num-ltr">{compliance != null ? `${compliance}%` : '—'}</span>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        )}
      </div>

      {/* Pagination */}
      {(tab === 'funds' || tab === 'stocks') && totalPages > 1 && (
        <div className="mt-5 flex items-center justify-center gap-3">
          <button
            type="button"
            disabled={page <= 1}
            onClick={() => setPage((p) => p - 1)}
            className="inline-flex items-center gap-1 px-4 py-2 rounded-xl border border-[var(--border)] bg-[var(--surface)] text-[13px] font-bold disabled:opacity-40 cursor-pointer"
          >
            <ChevronRight className="w-4 h-4" />
            <span>السابق</span>
          </button>
          <span className="num-ltr text-[13px] font-bold">
            {page} / {totalPages}
          </span>
          <button
            type="button"
            disabled={page >= totalPages}
            onClick={() => setPage((p) => p + 1)}
            className="inline-flex items-center gap-1 px-4 py-2 rounded-xl border border-[var(--border)] bg-[var(--surface)] text-[13px] font-bold disabled:opacity-40 cursor-pointer"
          >
            <span>التالي</span>
            <ChevronLeft className="w-4 h-4" />
          </button>
        </div>
      )}
    </div>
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
        className={`inline-flex items-center gap-1 font-bold cursor-pointer bg-transparent border-0 p-0 text-inherit hover:text-[var(--ink)] ${
          active ? 'text-[var(--accent)]' : ''
        }`}
      >
        <span>{label}</span>
        {active ? (
          dir === 'asc' ? (
            <ArrowUp className="w-3.5 h-3.5 shrink-0" />
          ) : (
            <ArrowDown className="w-3.5 h-3.5 shrink-0" />
          )
        ) : (
          <ArrowUpDown className="w-3 h-3 opacity-45 shrink-0" />
        )}
      </button>
    </th>
  );
}
