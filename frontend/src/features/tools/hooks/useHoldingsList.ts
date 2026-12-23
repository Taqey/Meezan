'use client';

import { useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { UserPortfolioHoldingDto } from '@meezan/core/types/UserPortfolioHoldingDto';
import { getHoldings } from '../api/getHoldings';

export function useHoldingsList() {
  const [items, setItems] = useState<UserPortfolioHoldingDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = () => {
    setLoading(true);
    setError(null);
    getHoldings()
      .then((res) => setItems(res.items))
      .catch((err) => setError(formatApiError(err, 'Failed to load holdings', true)))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load();
  }, []);

  return { items, loading, error, retry: load };
}
