'use client';

import { useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { PublicOverviewDto } from '@meezan/core/types/PublicOverviewDto';
import { getPublicOverview } from '../api/getPublicOverview';

export function usePublicOverview() {
  const [data, setData] = useState<PublicOverviewDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    getPublicOverview()
      .then((res) => {
        if (active) setData(res);
      })
      .catch((err) => {
        if (active) setError(formatApiError(err, 'Unable to load overview', true));
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);

  return { data, loading, error };
}
