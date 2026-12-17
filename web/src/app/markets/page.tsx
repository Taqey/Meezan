'use client';

import React, { useDeferredValue, useEffect, useMemo, useRef, useState, useTransition } from 'react';
import { AnimatePresence, motion, MotionConfig } from 'framer-motion';
import { ArrowUp } from 'lucide-react';
import type { MarketTab } from '@/components/markets/types';
import { MarketsActiveFilterChips } from '@/components/markets/MarketsActiveFilterChips';
import { MarketsInfiniteStatus } from '@/components/markets/MarketsInfiniteStatus';
import { FundComparatorBar } from '@/components/markets/tabs/FundComparatorBar';
import { MarketsTabHeader } from '@/components/markets/tabs/MarketsTabHeader';
import { MarketsFundsTable } from '@/components/markets/MarketsFundsTable';
import { MarketsStocksTable } from '@/components/markets/MarketsStocksTable';
import { MarketsIndicesTabSection } from '@/components/markets/tabs/MarketsIndicesTabSection';
import { MarketsSectorsTabSection } from '@/components/markets/tabs/MarketsSectorsTabSection';
import { useMarketsFavorites } from '@/hooks/markets/useMarketsFavorites';
import { useMarketsLiveQuotes } from '@/hooks/markets/useMarketsLiveQuotes';
import { useMarketsNavState } from '@/hooks/markets/useMarketsNavState';
import { useMarketsFundsTab } from '@/hooks/markets/useMarketsFundsTab';
import { useMarketsIndicesTab } from '@/hooks/markets/useMarketsIndicesTab';
import { useMarketsSectorsTab } from '@/hooks/markets/useMarketsSectorsTab';
import { useMarketsStocksTab } from '@/hooks/markets/useMarketsStocksTab';
import { EMPTY_STOCK_FILTERS } from '@/lib/stock-valuation';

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
  const sentinelRef = useRef<HTMLDivElement | null>(null);

  const { favs, toggleFav } = useMarketsFavorites();
  const liveQuotes = useMarketsLiveQuotes();

  const fundsTab = useMarketsFundsTab({
    search,
    deferredSearch,
    shariahOnly,
    sortBy,
    page,
    startaFunds: liveQuotes.startaFunds,
    startaOnly: liveQuotes.startaOnly,
    sndukLiveMap: liveQuotes.sndukLiveMap,
    setTotalCount,
  });

  const indicesTab = useMarketsIndicesTab({
    search,
    tvIndicesMap: liveQuotes.tvIndicesMap,
    setTotalCount,
  });

  const sectorsTab = useMarketsSectorsTab({
    search,
    setTotalCount,
  });

  const stocksTab = useMarketsStocksTab({
    search,
    deferredSearch,
    shariahOnly,
    sortBy,
    page,
    totalCount,
    setTotalCount,
    swsMap: liveQuotes.swsMap,
    tvLiveMap: liveQuotes.tvLiveMap,
    sectorContribChangeMap: sectorsTab.sectorContribChangeMap,
    dailyChangeMap: liveQuotes.dailyChangeMap,
    indices: indicesTab.indices,
    indexConstituentsCache: indicesTab.indexConstituentsCache,
  });

  const effectiveTotalCount =
    tab === 'stocks' && stocksTab.customStockSortActive
      ? stocksTab.filteredAllStocks.length
      : tab === 'funds' && fundsTab.customFundSortActive
      ? fundsTab.filteredAndSortedFunds.length
      : tab === 'funds'
      ? fundsTab.fundApiTotal + fundsTab.startaOnlyRows.length
      : totalCount;

  const hasMore =
    tab === 'funds'
      ? fundsTab.fundsInfinite.hasMore
      : tab === 'stocks'
      ? stocksTab.stocksInfinite.hasMore
      : false;

  const displayedCount =
    tab === 'funds'
      ? fundsTab.displayedFunds.length
      : tab === 'stocks'
      ? stocksTab.displayedStocks.length
      : tab === 'indices'
      ? indicesTab.sortedIndices.length
      : sectorsTab.sortedSectors.length;

  const navState = useMarketsNavState(
    {
      tab,
      page,
      search,
      shariahOnly,
      sortBy,
      fundShariahMode: fundsTab.fundShariahMode,
      selectedCategories: fundsTab.selectedCategories,
      selectedEntity: fundsTab.selectedEntity,
      stockFilters: stocksTab.stockFilters,
      fundSort: fundsTab.fundSort,
      stockSort: stocksTab.stockSort,
      indexSort: indicesTab.indexSort,
      sectorSort: sectorsTab.sectorSort,
      sectorsView: sectorsTab.sectorsView,
      indicesView: indicesTab.indicesView,
    },
    displayedCount,
    loading,
    {
      setTab,
      setPage,
      setSearch,
      setShariahOnly,
      setSortBy,
      setFundShariahMode: fundsTab.setFundShariahMode,
      setSelectedCategories: fundsTab.setSelectedCategories,
      setSelectedEntity: fundsTab.setSelectedEntity,
      setStockFilters: stocksTab.setStockFilters,
      setFundSort: fundsTab.setFundSort,
      setStockSort: stocksTab.setStockSort,
      setIndexSort: indicesTab.setIndexSort,
      setSectorSort: sectorsTab.setSectorSort,
      setSectorsView: sectorsTab.setSectorsView,
      setIndicesView: indicesTab.setIndicesView,
    }
  );

  const filterKey = `${tab}|${search}|${shariahOnly}|${fundsTab.fundShariahMode}|${fundsTab.selectedCategories.join(',')}|${sortBy}|${fundsTab.selectedEntity ? `${fundsTab.selectedEntity.kind}:${fundsTab.selectedEntity.id}` : ''}|${stocksTab.stockFilters.sector}|${stocksTab.stockFilters.indexCode}|${fundsTab.customFundSortActive}|${stocksTab.customStockSortActive}`;
  const prevFilterKeyRef = useRef(filterKey);

  useEffect(() => {
    if (!navState.stateHydrated) return;

    if (navState.consumeSkipFirstFilterReset()) {
      prevFilterKeyRef.current = filterKey;
    } else if (prevFilterKeyRef.current !== filterKey) {
      prevFilterKeyRef.current = filterKey;
      fundsTab.setFunds([]);
      stocksTab.setStocks([]);
      setLoadMoreError(false);
      if (page !== 1) {
        setLoading(true);
        setPage(1);
        return;
      }
    }

    let active = true;
    const isRestoringMultiPage =
      navState.getInitialRestorePages() > 1 && page === navState.getInitialRestorePages();
    const isFirstPage = page === 1 || isRestoringMultiPage;
    (async () => {
      if (isFirstPage) setLoading(true);
      else setLoadingMore(true);
      setLoadMoreError(false);
      try {
        if (tab === 'funds') {
          await fundsTab.fetchFundsPage(page, isRestoringMultiPage, isFirstPage, () => active);
        } else if (tab === 'stocks') {
          await stocksTab.fetchStocksPage(page, isRestoringMultiPage, isFirstPage, () => active);
        } else if (tab === 'indices') {
          await indicesTab.fetchIndicesTab(() => active);
        } else {
          await sectorsTab.fetchSectorsTab(() => active);
        }
      } catch {
        if (active && !isFirstPage) setLoadMoreError(true);
      } finally {
        if (active) {
          if (isRestoringMultiPage) navState.resetInitialRestorePages();
          setLoading(false);
          setLoadingMore(false);
        }
      }
    })();
    return () => {
      active = false;
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [
    navState.stateHydrated,
    tab,
    search,
    shariahOnly,
    sortBy,
    page,
    filterKey,
    fundsTab.allFunds.length,
    stocksTab.allStocks.length,
    retryToken,
  ]);

  useEffect(() => {
    if (tab === 'stocks') {
      void stocksTab.ensureAllStocksLoaded();
      void indicesTab.ensureIndicesList();
      void sectorsTab.ensureSectorsList();
    } else if (tab === 'sectors') {
      void stocksTab.ensureAllStocksLoaded();
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [tab, stocksTab.ensureAllStocksLoaded, indicesTab.ensureIndicesList, sectorsTab.ensureSectorsList]);

  useEffect(() => {
    if (!hasMore || loading || loadingMore || loadMoreError) return;
    const el = sentinelRef.current;
    if (!el || typeof IntersectionObserver === 'undefined') return;
    const observer = new IntersectionObserver(
      (entries) => {
        if (entries[0]?.isIntersecting) setPage((p) => p + 1);
      },
      { rootMargin: '400px 0px' }
    );
    observer.observe(el);
    return () => observer.disconnect();
  }, [hasMore, loading, loadingMore, loadMoreError]);

  const sectorTreemapItems = useMemo(
    () => sectorsTab.buildSectorTreemapItems(stocksTab.enrichedAllStocks),
    [sectorsTab, stocksTab.enrichedAllStocks]
  );
  const sectorDrilldownItems = useMemo(
    () => sectorsTab.buildSectorDrilldownItems(stocksTab.enrichedAllStocks),
    [sectorsTab, stocksTab.enrichedAllStocks]
  );
  const indexDrilldownItems = useMemo(
    () =>
      indicesTab.buildIndexDrilldownItems(
        stocksTab.stockByTickerMap,
        stocksTab.resolveStockChangePct
      ),
    [indicesTab, stocksTab.stockByTickerMap, stocksTab.resolveStockChangePct]
  );

  return (
    <MotionConfig reducedMotion="user">
      <div className="max-w-[1240px] mx-auto px-4 sm:px-6 py-9">
        <MarketsTabHeader
          tab={tab}
          hoveredTab={hoveredTab}
          onHoverTab={setHoveredTab}
          onSelectTab={(t) => {
            if (t !== tab) setLoading(true);
            setTab(t);
            setPage(1);
            setSortBy(t === 'funds' ? 'return1Y' : 'changePct');
          }}
          search={search}
          onSearchChange={setSearch}
          startTransition={startTransition}
          setPage={setPage}
          fundShariahMode={fundsTab.fundShariahMode}
          onChangeFundShariah={fundsTab.setFundShariahMode}
          selectedCategories={fundsTab.selectedCategories}
          onToggleFundCategory={(id) =>
            fundsTab.setSelectedCategories((prev) =>
              prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]
            )
          }
          fundCategoryTree={fundsTab.fundCategoryTree}
          selectedEntity={fundsTab.selectedEntity}
          onChangeFundEntity={fundsTab.setSelectedEntity}
          onResetFundFilters={() => {
            fundsTab.setFundShariahMode('all');
            fundsTab.setSelectedCategories([]);
            fundsTab.setSelectedEntity(null);
          }}
          fundSort={fundsTab.fundSort}
          onChangeFundSortField={(field) => fundsTab.setFundSort((p) => ({ ...p, field }))}
          onToggleFundSortDir={() =>
            fundsTab.setFundSort((p) => ({ ...p, dir: p.dir === 'desc' ? 'asc' : 'desc' }))
          }
          shariahOnly={shariahOnly}
          onToggleShariahOnly={setShariahOnly}
          stockFilters={stocksTab.stockFilters}
          onChangeStockFilters={(updater) => {
            void stocksTab.ensureAllStocksLoaded();
            stocksTab.setStockFilters((prev) => {
              const next = updater(prev);
              if (next.indexCode && next.indexCode !== prev.indexCode) {
                void indicesTab.ensureIndexConstituents(next.indexCode);
              }
              return next;
            });
          }}
          stockSectorFilterOptions={stocksTab.stockSectorFilterOptions}
          stockIndexFilterOptions={stocksTab.stockIndexFilterOptions}
          onResetStockFilters={() => setShariahOnly(false)}
          onOpenStockFilterData={() => {
            void stocksTab.ensureAllStocksLoaded();
            void indicesTab.ensureIndicesList();
            void sectorsTab.ensureSectorsList();
          }}
          stockSort={stocksTab.stockSort}
          onChangeStockSortField={(field) => stocksTab.setStockSort((p) => ({ ...p, field }))}
          onToggleStockSortDir={() =>
            stocksTab.setStockSort((p) => ({ ...p, dir: p.dir === 'desc' ? 'asc' : 'desc' }))
          }
          indexSort={indicesTab.indexSort}
          onChangeIndexSortField={(field) => indicesTab.setIndexSort((p) => ({ ...p, field }))}
          onToggleIndexSortDir={() =>
            indicesTab.setIndexSort((p) => ({ ...p, dir: p.dir === 'desc' ? 'asc' : 'desc' }))
          }
          sectorSort={sectorsTab.sectorSort}
          onChangeSectorSortField={(field) => sectorsTab.setSectorSort((p) => ({ ...p, field }))}
          onToggleSectorSortDir={() =>
            sectorsTab.setSectorSort((p) => ({ ...p, dir: p.dir === 'desc' ? 'asc' : 'desc' }))
          }
          sectorsView={sectorsTab.sectorsView}
          onChangeSectorsView={sectorsTab.setSectorsView}
          indicesView={indicesTab.indicesView}
          onChangeIndicesView={indicesTab.setIndicesView}
        />

        <FundComparatorBar
          compareIds={fundsTab.compareIds}
          startaFunds={liveQuotes.startaFunds}
          onClear={() => fundsTab.setCompareIds([])}
        />

        <div className="min-h-[40px] mb-3 flex flex-wrap items-center justify-between gap-2">
          <div className="text-[12.5px] text-[var(--ink-muted)]">
            {loading
              ? 'جاري التحميل...'
              : displayedCount < effectiveTotalCount
              ? `عرض ${displayedCount.toLocaleString('en-US')} من ${effectiveTotalCount.toLocaleString('en-US')} نتيجة`
              : `عرض ${effectiveTotalCount.toLocaleString('en-US')} نتيجة`}
          </div>

          <MarketsActiveFilterChips
            tab={tab}
            shariahOnly={shariahOnly}
            stockFilters={stocksTab.stockFilters}
            fundShariahMode={fundsTab.fundShariahMode}
            selectedCategories={fundsTab.selectedCategories}
            selectedEntity={fundsTab.selectedEntity}
            activeFundFilterCount={fundsTab.activeFundFilterCount}
            onClearStockShariah={() => {
              startTransition(() => {
                setShariahOnly(false);
                setPage(1);
              });
            }}
            onClearStockSector={() => {
              startTransition(() => {
                stocksTab.setStockFilters((p) => ({ ...p, sector: '' }));
                setPage(1);
              });
            }}
            onClearStockIndex={() => {
              startTransition(() => {
                stocksTab.setStockFilters((p) => ({ ...p, indexCode: '' }));
                setPage(1);
              });
            }}
            onClearFundShariah={() => {
              startTransition(() => {
                fundsTab.setFundShariahMode('all');
                setPage(1);
              });
            }}
            onRemoveFundCategory={(catId) => {
              startTransition(() => {
                fundsTab.setSelectedCategories((prev) => prev.filter((x) => x !== catId));
                setPage(1);
              });
            }}
            onClearFundEntity={() => {
              startTransition(() => {
                fundsTab.setSelectedEntity(null);
                setPage(1);
              });
            }}
            onClearAllFundFilters={() => {
              startTransition(() => {
                fundsTab.setFundShariahMode('all');
                fundsTab.setSelectedCategories([]);
                fundsTab.setSelectedEntity(null);
                setPage(1);
              });
            }}
          />
        </div>

        <div className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] shadow-sm overflow-hidden">
          {tab === 'funds' && (
            <MarketsFundsTable
              funds={fundsTab.displayedFunds}
              loading={loading}
              isPending={isPending}
              motionKey={`funds-${loading || isPending ? 'sk' : 'data'}-${fundsTab.fundShariahMode}-${fundsTab.selectedCategories.join(',')}-${fundsTab.selectedEntity ? `${fundsTab.selectedEntity.kind}:${fundsTab.selectedEntity.id}` : ''}-${fundsTab.fundSort.field}:${fundsTab.fundSort.dir}-${search.trim()}`}
              fundSort={fundsTab.fundSort}
              onSortChange={(field, defaultDir) => {
                fundsTab.setFundSort((p) => ({
                  field,
                  dir: p.field === field ? (p.dir === 'asc' ? 'desc' : 'asc') : defaultDir,
                }));
                setPage(1);
              }}
              compareIds={fundsTab.compareIds}
              onToggleCompare={fundsTab.toggleCompare}
              enrichedBySlug={fundsTab.enrichedBySlug}
            />
          )}

          {tab === 'stocks' && (
            <MarketsStocksTable
              stocks={stocksTab.displayedStocks}
              isBusy={
                loading ||
                isPending ||
                (Boolean(stocksTab.stockFilters.indexCode) &&
                  indicesTab.loadingIndexCode === stocksTab.stockFilters.indexCode)
              }
              motionKey={`stocks-${
                loading ||
                isPending ||
                (Boolean(stocksTab.stockFilters.indexCode) &&
                  indicesTab.loadingIndexCode === stocksTab.stockFilters.indexCode)
                  ? 'sk'
                  : 'data'
              }-${shariahOnly}-${stocksTab.stockSort.field ?? 'def'}:${stocksTab.stockSort.dir}-${JSON.stringify(stocksTab.stockFilters)}-${search.trim()}`}
              stockSort={stocksTab.stockSort}
              onSortChange={(field, defaultDir) => {
                stocksTab.setStockSort((p) => ({
                  field,
                  dir: p.field === field ? (p.dir === 'asc' ? 'desc' : 'asc') : defaultDir,
                }));
                setPage(1);
              }}
              swsMap={liveQuotes.swsMap}
              tvLiveMap={liveQuotes.tvLiveMap}
              favs={favs}
              onToggleFav={toggleFav}
            />
          )}

          {tab === 'indices' && (
            <MarketsIndicesTabSection
              view={indicesTab.indicesView}
              loading={loading}
              isPending={isPending}
              search={search}
              selectedTreemapIndex={indicesTab.selectedTreemapIndex}
              onSelectTreemapIndex={indicesTab.setSelectedTreemapIndex}
              indexTreemapItems={indicesTab.indexTreemapItems}
              indexDrilldownItems={indexDrilldownItems}
              loadingIndexCode={indicesTab.loadingIndexCode}
              onEnsureIndexData={(code) => {
                void stocksTab.ensureAllStocksLoaded();
                void indicesTab.ensureIndexConstituents(code);
              }}
              onOpenIndexInStocks={(code) => {
                void stocksTab.ensureAllStocksLoaded();
                void indicesTab.ensureIndexConstituents(code);
                setTab('stocks');
                stocksTab.setStockFilters({ ...EMPTY_STOCK_FILTERS, indexCode: code });
                setPage(1);
              }}
              sortedIndices={indicesTab.sortedIndices}
              indexSort={indicesTab.indexSort}
              onIndexSortChange={(field, defaultDir) => {
                indicesTab.setIndexSort((p) => ({
                  field,
                  dir: p.field === field ? (p.dir === 'asc' ? 'desc' : 'asc') : defaultDir,
                }));
              }}
            />
          )}

          {tab === 'sectors' && (
            <MarketsSectorsTabSection
              view={sectorsTab.sectorsView}
              loading={loading}
              isPending={isPending}
              search={search}
              selectedTreemapSector={sectorsTab.selectedTreemapSector}
              onSelectTreemapSector={sectorsTab.setSelectedTreemapSector}
              allStocksLoaded={stocksTab.allStocks.length > 0}
              sectorTreemapItems={sectorTreemapItems}
              sectorDrilldownItems={sectorDrilldownItems}
              onEnsureAllStocks={() => {
                void stocksTab.ensureAllStocksLoaded();
              }}
              onOpenSectorInStocks={(secName) => {
                void stocksTab.ensureAllStocksLoaded();
                setTab('stocks');
                stocksTab.setStockFilters({ ...EMPTY_STOCK_FILTERS, sector: secName });
                setPage(1);
              }}
              onSwitchToTreemap={(secName) => {
                void stocksTab.ensureAllStocksLoaded();
                sectorsTab.setSelectedTreemapSector(secName);
                sectorsTab.setSectorsView('treemap');
              }}
              sortedSectors={sectorsTab.sortedSectors}
              sectorSort={sectorsTab.sectorSort}
              onSectorSortChange={(field, defaultDir) => {
                sectorsTab.setSectorSort((p) => ({
                  field,
                  dir: p.field === field ? (p.dir === 'asc' ? 'desc' : 'asc') : defaultDir,
                }));
              }}
            />
          )}
        </div>

        {(tab === 'funds' || tab === 'stocks') && (
          <MarketsInfiniteStatus
            tab={tab}
            loading={loading}
            loadingMore={loadingMore}
            loadMoreError={loadMoreError}
            hasMore={hasMore}
            displayedCount={displayedCount}
            sentinelRef={sentinelRef}
            onRetry={() => {
              setLoadMoreError(false);
              setRetryToken((t) => t + 1);
            }}
          />
        )}

        <AnimatePresence>
          {navState.showScrollTop && (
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
