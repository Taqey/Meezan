'use client';

import { useCallback, useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { GoldDto } from '@meezan/core/contracts/market/GoldDto';
import type { IndexRowDto } from '@meezan/core/contracts/market/IndexRowDto';
import { getGold } from '../api/getGold';
import { getIndices } from '../api/getIndices';
import { sortAndFilterIndices } from '../lib/formatIndexLabel';

export interface MarketsOverviewState {
  indices: IndexRowDto[];
  gold: GoldDto | null;
  loading: boolean;
  error: string | null;
  retry: () => void;
}

export function useMarketsOverview(): MarketsOverviewState {
  const [indices, setIndices] = useState<IndexRowDto[]>([]);
  const [gold, setGold] = useState<GoldDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [nonce, setNonce] = useState(0);

  const retry = useCallback(() => {
    setNonce((n) => n + 1);
  }, []);

  useEffect(() => {
    const controller = new AbortController();
    setLoading(true);
    setError(null);

    Promise.allSettled([getIndices(controller.signal), getGold(controller.signal)])
      .then(([indicesRes, goldRes]) => {
        if (controller.signal.aborted) return;

        if (indicesRes.status === 'fulfilled') {
          setIndices(sortAndFilterIndices(indicesRes.value));
        } else {
          setError(formatApiError(indicesRes.reason, 'تعذّر تحميل بيانات المؤشرات', false));
        }

        if (goldRes.status === 'fulfilled') {
          setGold(goldRes.value);
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, [nonce]);

  return { indices, gold, loading, error, retry };
}
