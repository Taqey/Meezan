'use client';

import { useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { StockListItemDto } from '@meezan/core/types/StockListItemDto';
import { getStocks } from '../api/getStocks';

export function useStocksList() {
  const [items, setItems] = useState<StockListItemDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = () => {
    setLoading(true);
    setError(null);
    getStocks()
      .then((res) => setItems(res.items))
      .catch((err) => setError(formatApiError(err, 'Failed to load stocks', true)))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load();
  }, []);

  return { items, loading, error, retry: load };
}
