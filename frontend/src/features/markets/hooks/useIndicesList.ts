'use client';

import { useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { IndexSummaryDto } from '@meezan/core/types/IndexSummaryDto';
import { getIndices } from '../api/getIndices';

export function useIndicesList() {
  const [items, setItems] = useState<IndexSummaryDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    getIndices()
      .then((res) => {
        if (active) setItems(res);
      })
      .catch((err) => {
        if (active) setError(formatApiError(err, 'Failed to load indices', true));
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);

  return { items, loading, error };
}
