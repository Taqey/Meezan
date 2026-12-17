import { useCallback, useEffect, useRef, useState } from 'react';
import type { MarketsNavSnapshot, MarketTab } from '@/components/markets/types';
import type { ShariahMode } from '@/components/FundEntityPicker';
import type { FundCategoryNodeId, FundEntitySelection } from '@/lib/fund-display';
import type { SortDir, StockFilterState, StockSortField } from '@/lib/stock-valuation';
import { loadMarketsNavSnapshot, saveMarketsNavSnapshot } from './marketsNavPersistence';

export interface MarketsNavHydrationTargets {
  setTab: (tab: MarketTab) => void;
  setPage: (page: number) => void;
  setSearch: (search: string) => void;
  setShariahOnly: (val: boolean) => void;
  setSortBy: (val: string) => void;
  setFundShariahMode: (mode: ShariahMode) => void;
  setSelectedCategories: (cats: FundCategoryNodeId[]) => void;
  setSelectedEntity: (entity: FundEntitySelection) => void;
  setStockFilters: (filters: StockFilterState) => void;
  setFundSort: (sort: { field: 'name' | 'price' | 'return1Y' | 'dailyChange'; dir: SortDir }) => void;
  setStockSort: (sort: { field: StockSortField; dir: SortDir }) => void;
  setIndexSort: (sort: { field: 'name' | 'code' | 'value' | 'changePct' | 'count'; dir: SortDir }) => void;
  setSectorSort: (sort: { field: 'name' | 'count' | 'compliance'; dir: SortDir }) => void;
  setSectorsView: (view: 'treemap' | 'table') => void;
  setIndicesView: (view: 'treemap' | 'table') => void;
}

export function useMarketsNavState(
  snapshotData: Omit<MarketsNavSnapshot, 'scrollY' | 'savedAt'>,
  displayedCount: number,
  loading: boolean,
  targets: MarketsNavHydrationTargets
) {
  const [stateHydrated, setStateHydrated] = useState(false);
  const [showScrollTop, setShowScrollTop] = useState(false);
  const pendingRestoreScrollYRef = useRef<number | null>(null);
  const initialRestorePagesRef = useRef<number>(1);
  const skipFirstFilterResetRef = useRef<boolean>(false);

  useEffect(() => {
    const saved = loadMarketsNavSnapshot();
    if (saved) {
      if (saved.tab) targets.setTab(saved.tab);
      if (typeof saved.page === 'number' && saved.page >= 1) {
        targets.setPage(saved.page);
        initialRestorePagesRef.current = saved.page;
      }
      if (typeof saved.search === 'string') targets.setSearch(saved.search);
      if (typeof saved.shariahOnly === 'boolean') targets.setShariahOnly(saved.shariahOnly);
      if (typeof saved.sortBy === 'string') targets.setSortBy(saved.sortBy);
      if (saved.fundShariahMode) targets.setFundShariahMode(saved.fundShariahMode);
      if (Array.isArray(saved.selectedCategories)) targets.setSelectedCategories(saved.selectedCategories);
      if (saved.selectedEntity !== undefined) targets.setSelectedEntity(saved.selectedEntity);
      if (saved.stockFilters) targets.setStockFilters(saved.stockFilters);
      if (saved.fundSort) targets.setFundSort(saved.fundSort);
      if (saved.stockSort) targets.setStockSort(saved.stockSort);
      if (saved.indexSort) targets.setIndexSort(saved.indexSort);
      if (saved.sectorSort) targets.setSectorSort(saved.sectorSort);
      if (saved.sectorsView) targets.setSectorsView(saved.sectorsView);
      if (saved.indicesView) targets.setIndicesView(saved.indicesView);
      if (typeof saved.scrollY === 'number' && saved.scrollY > 0) {
        pendingRestoreScrollYRef.current = saved.scrollY;
      }
      skipFirstFilterResetRef.current = true;
    }
    setStateHydrated(true);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const persistMarketsNavState = useCallback(
    (scrollOverride?: number) => {
      if (!stateHydrated || typeof window === 'undefined') return;
      saveMarketsNavSnapshot({
        ...snapshotData,
        scrollY: typeof scrollOverride === 'number' ? scrollOverride : window.scrollY,
        savedAt: Date.now(),
      });
    },
    [stateHydrated, snapshotData]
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
  }, [stateHydrated, loading, displayedCount, snapshotData.tab]);

  const consumeSkipFirstFilterReset = useCallback(() => {
    if (!skipFirstFilterResetRef.current) return false;
    skipFirstFilterResetRef.current = false;
    return true;
  }, []);

  const getInitialRestorePages = useCallback(() => initialRestorePagesRef.current, []);

  const resetInitialRestorePages = useCallback(() => {
    initialRestorePagesRef.current = 1;
  }, []);

  return {
    stateHydrated,
    showScrollTop,
    consumeSkipFirstFilterReset,
    getInitialRestorePages,
    resetInitialRestorePages,
  };
}
