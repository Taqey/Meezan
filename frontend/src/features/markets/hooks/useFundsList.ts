'use client';

import { useCallback, useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { FundCategoryDto } from '@meezan/core/contracts/market/FundCategoryDto';
import type { FundRowDto } from '@meezan/core/contracts/market/FundRowDto';
import type { FundSort } from '@meezan/core/contracts/market/FundSort';
import { getFundCategories } from '../api/getFundCategories';
import { getFunds } from '../api/getFunds';

export interface FundsListState {
  categories: FundCategoryDto[];
  selectedCategory: string | undefined;
  setSelectedCategory: (slug: string | undefined) => void;
  shariahOnly: boolean;
  setShariahOnly: (value: boolean) => void;
  sort: FundSort;
  setSort: (value: FundSort) => void;
  items: FundRowDto[];
  totalItems: number;
  hasMore: boolean;
  loading: boolean;
  loadingMore: boolean;
  error: string | null;
  loadMore: () => void;
  retry: () => void;
}

const PAGE_SIZE = 30;

export function useFundsList(): FundsListState {
  const [categories, setCategories] = useState<FundCategoryDto[]>([]);
  const [selectedCategory, setSelectedCategoryState] = useState<string | undefined>(undefined);
  const [shariahOnly, setShariahOnlyState] = useState(false);
  const [sort, setSortState] = useState<FundSort>('returnYtd');
  const [items, setItems] = useState<FundRowDto[]>([]);
  const [totalItems, setTotalItems] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);
  const [loadingMore, setLoadingMore] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [nonce, setNonce] = useState(0);

  const setSelectedCategory = useCallback((slug: string | undefined) => {
    setSelectedCategoryState(slug);
    setPage(1);
  }, []);

  const setShariahOnly = useCallback((value: boolean) => {
    setShariahOnlyState(value);
    setPage(1);
  }, []);

  const setSort = useCallback((value: FundSort) => {
    setSortState(value);
    setPage(1);
  }, []);

  const retry = useCallback(() => {
    setNonce((n) => n + 1);
  }, []);

  useEffect(() => {
    const controller = new AbortController();
    getFundCategories(controller.signal)
      .then((cats) => {
        if (!controller.signal.aborted) setCategories(cats);
      })
      .catch(() => {
        // Categories are optional if request fails
      });
    return () => controller.abort();
  }, [nonce]);

  useEffect(() => {
    const controller = new AbortController();
    const isFirstPage = page === 1;
    if (isFirstPage) {
      setLoading(true);
    } else {
      setLoadingMore(true);
    }
    setError(null);

    getFunds(
      {
        category: selectedCategory,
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
        setError(formatApiError(err, 'تعذّر تحميل قائمة الصناديق', false));
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setLoading(false);
          setLoadingMore(false);
        }
      });

    return () => controller.abort();
  }, [selectedCategory, shariahOnly, sort, page, nonce]);

  const loadMore = useCallback(() => {
    if (!loadingMore && items.length < totalItems) {
      setPage((p) => p + 1);
    }
  }, [loadingMore, items.length, totalItems]);

  return {
    categories,
    selectedCategory,
    setSelectedCategory,
    shariahOnly,
    setShariahOnly,
    sort,
    setSort,
    items,
    totalItems,
    hasMore: items.length < totalItems,
    loading,
    loadingMore,
    error,
    loadMore,
    retry,
  };
}
