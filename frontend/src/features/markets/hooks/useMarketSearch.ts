'use client';

import { useEffect, useState } from 'react';
import type { SearchDto } from '@meezan/core/contracts/market/SearchDto';
import { searchMarket } from '../api/searchMarket';

export interface MarketSearchState {
  query: string;
  setQuery: (value: string) => void;
  results: SearchDto | null;
  loading: boolean;
  clear: () => void;
}

export function useMarketSearch(): MarketSearchState {
  const [query, setQuery] = useState('');
  const [results, setResults] = useState<SearchDto | null>(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const trimmed = query.trim();
    if (trimmed.length < 2) {
      setResults(null);
      setLoading(false);
      return;
    }

    const controller = new AbortController();
    setLoading(true);
    const timer = window.setTimeout(() => {
      searchMarket(trimmed, controller.signal)
        .then((res) => {
          if (!controller.signal.aborted) setResults(res);
        })
        .catch(() => {
          if (!controller.signal.aborted) setResults(null);
        })
        .finally(() => {
          if (!controller.signal.aborted) setLoading(false);
        });
    }, 240);

    return () => {
      window.clearTimeout(timer);
      controller.abort();
    };
  }, [query]);

  return {
    query,
    setQuery,
    results,
    loading,
    clear: () => {
      setQuery('');
      setResults(null);
    },
  };
}
