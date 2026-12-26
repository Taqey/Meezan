'use client';

import { useCallback, useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import type { FundAboutDto } from '@meezan/core/contracts/market/FundAboutDto';
import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import { getFundAbout } from '../api/getFundAbout';
import { getFundChart } from '../api/getFundChart';
import { getFundDetail } from '../api/getFundDetail';

export interface FundDetailState {
  fund: FundDetailDto | null;
  about: FundAboutDto | null;
  loading: boolean;
  error: string | null;
  range: ChartRange;
  setRange: (range: ChartRange) => void;
  chart: ChartDto | null;
  chartLoading: boolean;
  retry: () => void;
}

export function useFundDetail(code: string): FundDetailState {
  const [fund, setFund] = useState<FundDetailDto | null>(null);
  const [about, setAbout] = useState<FundAboutDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [range, setRange] = useState<ChartRange>('year');
  const [chart, setChart] = useState<ChartDto | null>(null);
  const [chartLoading, setChartLoading] = useState(false);
  const [nonce, setNonce] = useState(0);

  const retry = useCallback(() => {
    setNonce((n) => n + 1);
  }, []);

  useEffect(() => {
    if (!code) return;
    const controller = new AbortController();
    setLoading(true);
    setError(null);

    Promise.allSettled([
      getFundDetail(code, controller.signal),
      getFundAbout(code, controller.signal),
    ])
      .then(([detailRes, aboutRes]) => {
        if (controller.signal.aborted) return;

        if (detailRes.status === 'fulfilled') {
          const data = detailRes.value;
          setFund(data);
          if (data.chartRanges.length > 0 && !data.chartRanges.includes(range)) {
            const fallback = data.chartRanges.includes('year')
              ? 'year'
              : data.chartRanges[data.chartRanges.length - 1];
            setRange(fallback);
          }
        } else {
          setError(formatApiError(detailRes.reason, 'تعذّر تحميل بيانات الصندوق', false));
        }

        if (aboutRes.status === 'fulfilled') {
          setAbout(aboutRes.value);
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, [code, nonce]);

  useEffect(() => {
    if (!fund || fund.chartRanges.length === 0) return;
    if (!fund.chartRanges.includes(range)) return;
    const controller = new AbortController();
    setChartLoading(true);

    getFundChart(fund.code, range, controller.signal)
      .then((data) => {
        if (!controller.signal.aborted) setChart(data);
      })
      .catch(() => {
        if (!controller.signal.aborted) setChart(null);
      })
      .finally(() => {
        if (!controller.signal.aborted) setChartLoading(false);
      });

    return () => controller.abort();
  }, [fund, range]);

  return {
    fund,
    about,
    loading,
    error,
    range,
    setRange,
    chart,
    chartLoading,
    retry,
  };
}
