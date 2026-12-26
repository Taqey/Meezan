'use client';

import { useCallback, useEffect, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import type { ShariahReportDto } from '@meezan/core/contracts/market/ShariahReportDto';
import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import { getStockChart } from '../api/getStockChart';
import { getStockDetail } from '../api/getStockDetail';
import { getStockShariah } from '../api/getStockShariah';

export interface StockDetailState {
  stock: StockDetailDto | null;
  loading: boolean;
  error: string | null;
  range: ChartRange;
  setRange: (range: ChartRange) => void;
  chart: ChartDto | null;
  chartLoading: boolean;
  shariahReport: ShariahReportDto | null;
  shariahLoading: boolean;
  loadShariahReport: () => void;
  retry: () => void;
}

export function useStockDetail(ticker: string): StockDetailState {
  const [stock, setStock] = useState<StockDetailDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [range, setRange] = useState<ChartRange>('year');
  const [chart, setChart] = useState<ChartDto | null>(null);
  const [chartLoading, setChartLoading] = useState(false);
  const [shariahReport, setShariahReport] = useState<ShariahReportDto | null>(null);
  const [shariahLoading, setShariahLoading] = useState(false);
  const [nonce, setNonce] = useState(0);

  const retry = useCallback(() => {
    setNonce((n) => n + 1);
  }, []);

  useEffect(() => {
    if (!ticker) return;
    const controller = new AbortController();
    setLoading(true);
    setError(null);
    setShariahReport(null);

    getStockDetail(ticker, controller.signal)
      .then((data) => {
        if (controller.signal.aborted) return;
        setStock(data);
        if (data.chartRanges.length > 0 && !data.chartRanges.includes(range)) {
          const fallback = data.chartRanges.includes('year')
            ? 'year'
            : data.chartRanges[data.chartRanges.length - 1];
          setRange(fallback);
        }
      })
      .catch((err: unknown) => {
        if (!controller.signal.aborted) {
          setError(formatApiError(err, 'تعذّر تحميل بيانات السهم', false));
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, [ticker, nonce]);

  useEffect(() => {
    if (!stock || stock.chartRanges.length === 0) return;
    if (!stock.chartRanges.includes(range)) return;
    const controller = new AbortController();
    setChartLoading(true);

    getStockChart(stock.ticker, range, controller.signal)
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
  }, [stock, range]);

  const loadShariahReport = useCallback(() => {
    if (!stock || shariahReport || shariahLoading) return;
    setShariahLoading(true);
    getStockShariah(stock.ticker)
      .then((report) => setShariahReport(report))
      .catch(() => {
        // Handled gracefully in drawer
      })
      .finally(() => setShariahLoading(false));
  }, [stock, shariahReport, shariahLoading]);

  return {
    stock,
    loading,
    error,
    range,
    setRange,
    chart,
    chartLoading,
    shariahReport,
    shariahLoading,
    loadShariahReport,
    retry,
  };
}
