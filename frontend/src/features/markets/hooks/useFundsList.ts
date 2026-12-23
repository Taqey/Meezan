'use client';

import { useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { FundListItemDto } from '@meezan/core/types/FundListItemDto';
import { getFunds } from '../api/getFunds';

export function useFundsList() {
  const [items, setItems] = useState<FundListItemDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = () => {
    setLoading(true);
    setError(null);
    getFunds()
      .then((res) => setItems(res.items))
      .catch((err) => setError(formatApiError(err, 'Failed to load funds', true)))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load();
  }, []);

  return { items, loading, error, retry: load };
}
