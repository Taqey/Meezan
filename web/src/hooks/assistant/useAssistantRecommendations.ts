import { useCallback, useEffect, useState } from 'react';
import { apiFetch, unwrapPaginationItems, type PaginatedOrList } from '@/lib/api';
import type { FinancialInput } from '@/lib/finance-engine';
import type { RecommendedItem } from '@/components/assistant/types';

export function useAssistantRecommendations(
  hasCompleted: boolean,
  experienceMode: FinancialInput['experienceMode'],
  halalOnly: boolean,
  bucketKeysParam: string
) {
  const [recommendations, setRecommendations] = useState<RecommendedItem[]>([]);
  const [recsLoading, setRecsLoading] = useState(false);
  const [recsError, setRecsError] = useState(false);
  const [recsRetryNonce, setRecsRetryNonce] = useState(0);

  useEffect(() => {
    if (!hasCompleted || !bucketKeysParam) return;
    let active = true;
    const requestedBuckets = bucketKeysParam.split(',').filter(Boolean);
    void Promise.resolve().then(() => {
      if (!active) return;
      setRecsLoading(true);
      setRecsError(false);
    });

    (async () => {
      try {
        const res = await apiFetch<
          PaginatedOrList<RecommendedItem> | { recommendations?: RecommendedItem[] }
        >('/api/public/assistant/recommend-funds', {
          method: 'POST',
          body: JSON.stringify({ buckets: requestedBuckets, halalOnly }),
        });
        const unwrapped = unwrapPaginationItems<RecommendedItem>(
          res as PaginatedOrList<RecommendedItem>
        );
        const items =
          unwrapped.length > 0
            ? unwrapped
            : (res as { recommendations?: RecommendedItem[] })?.recommendations ?? [];
        if (active && items.length > 0) {
          setRecommendations(items);
          setRecsLoading(false);
          return;
        }
      } catch {
        // Fallback below
      }

      try {
        const fundsRes = await apiFetch<PaginatedOrList<RecommendedItem['fund']>>(
          `/api/funds?page=1&pageSize=100&sortBy=return1Y&sortDir=desc${halalOnly ? '&isIslamic=true' : ''}`
        );
        if (!active) return;
        const funds = unwrapPaginationItems<RecommendedItem['fund']>(fundsRes);
        if (funds.length > 0) {
          const used = new Set<number>();
          const mapped: RecommendedItem[] = [];
          for (const key of requestedBuckets) {
            const match = funds.find((f) => !used.has(f.id));
            if (match) {
              used.add(match.id);
              mapped.push({ bucket: key, fund: match });
            }
          }
          setRecommendations(mapped);
          setRecsLoading(false);
          return;
        }
        setRecsError(true);
      } catch {
        if (active) setRecsError(true);
      } finally {
        if (active) setRecsLoading(false);
      }
    })();

    return () => {
      active = false;
    };
  }, [hasCompleted, experienceMode, halalOnly, bucketKeysParam, recsRetryNonce]);

  const retryRecommendations = useCallback(() => setRecsRetryNonce((n) => n + 1), []);

  return {
    recommendations,
    recsLoading,
    recsError,
    retryRecommendations,
  };
}
