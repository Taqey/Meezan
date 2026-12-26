'use client';

import { useCallback, useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { MapTileDto } from '@meezan/core/contracts/market/MapTileDto';
import type { StockRowDto } from '@meezan/core/contracts/market/StockRowDto';
import type { StockSort } from '@meezan/core/contracts/market/StockSort';
import { getMarketMap } from '../api/getMarketMap';
import { getStocks } from '../api/getStocks';

export type StocksViewMode = 'list' | 'treemap';

export interface StocksListState {
  items: StockRowDto[];
  totalItems: number;
  hasMore: boolean;
  loading: boolean;
  loadingMore: boolean;
  error: string | null;
  shariahOnly: boolean;
  setShariahOnly: (value: boolean) => void;
  sort: StockSort;
  setSort: (value: StockSort) => void;
  viewMode: StocksViewMode;
  setViewMode: (mode: StocksViewMode) => void;
  mapTiles: MapTileDto[];
  mapLoading: boolean;
  loadMore: () => void;
  retry: () => void;
}

const PAGE_SIZE = 30;

export function useStocksList(): StocksListState {
  const [items, setItems] = useState<StockRowDto[]>([]);
  const [totalItems, setTotalItems] = useState(0);
  const [page, setPage] = useState(1);
  const [shariahOnly, setShariahOnlyState] = useState(false);
  const [sort, setSortState] = useState<StockSort>('name');
  const [viewMode, setViewMode] = useState<StocksViewMode>('list');
  const [loading, setLoading] = useState(true);
  const [loadingMore, setLoadingMore] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [mapTiles, setMapTiles] = useState<MapTileDto[]>([]);
  const [mapLoading, setMapLoading] = useState(false);
  const [nonce, setNonce] = useState(0);

  const setShariahOnly = useCallback((value: boolean) => {
    setShariahOnlyState(value);
    setPage(1);
  }, []);

  const setSort = useCallback((value: StockSort) => {
    setSortState(value);
    setPage(1);
  }, []);

  const retry = useCallback(() => {
    setNonce((n) => n + 1);
  }, []);

  useEffect(() => {
    const controller = new AbortController();
    const isFirstPage = page === 1;
    if (isFirstPage) {
      setLoading(true);
    } else {
      setLoadingMore(true);
    }
    setError(null);

    getStocks(
      {
        shariah: shariahOnly ? true : undefined,
        sort,
        page,
        pageSize: PAGE_SIZE,
      },
      controller.signal
    )
      .then((res) => {
        if (controller.signal.aborted) return;
        setTotalItems(res.totalItems);
        setItems((prev) => (isFirstPage ? res.items : [...prev, ...res.items]));
      })
      .catch((err: unknown) => {
        if (controller.signal.aborted) return;
        setError(formatApiError(err, 'تعذّر تحميل قائمة الأسهم', false));
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setLoading(false);
          setLoadingMore(false);
        }
      });

    return () => controller.abort();
  }, [shariahOnly, sort, page, nonce]);

  useEffect(() => {
    if (viewMode !== 'treemap' || mapTiles.length > 0) return;
    const controller = new AbortController();
    setMapLoading(true);

    getMarketMap('sectors', controller.signal)
      .then((tiles) => {
        if (!controller.signal.aborted) setMapTiles(tiles);
      })
      .catch(() => {
        // Treemap falls back to empty state
      })
      .finally(() => {
        if (!controller.signal.aborted) setMapLoading(false);
      });

    return () => controller.abort();
  }, [viewMode, mapTiles.length]);

  const loadMore = useCallback(() => {
    if (!loadingMore && items.length < totalItems) {
      setPage((p) => p + 1);
    }
  }, [loadingMore, items.length, totalItems]);

  return {
    items,
    totalItems,
    hasMore: items.length < totalItems,
    loading,
    loadingMore,
    error,
    shariahOnly,
    setShariahOnly,
    sort,
    setSort,
    viewMode,
    setViewMode,
    mapTiles,
    mapLoading,
    loadMore,
    retry,
  };
}
