import { useEffect, useState } from 'react';
import { apiFetch } from '@/lib/api';
import { SHARIAH_BOARD_FROZEN_TICKERS } from '@/lib/shariah-data';
import {
  computeClassicPivot,
  type StockMarketData,
  type SupportResistance,
  type SwsGrowthEntry,
} from '@/lib/stock-pivot';

export interface StockTvQuote {
  open?: number | null;
  high?: number | null;
  low?: number | null;
  price?: number | null;
  changePct?: number | null;
  pe?: number | null;
  pb?: number | null;
  pivot?: number | null;
  s1?: number | null;
  s2?: number | null;
  r1?: number | null;
  r2?: number | null;
  hasLogo?: boolean;
}

export function useStockDetailData(ticker: string) {
  const [data, setData] = useState<StockMarketData | null>(null);
  const [sr, setSr] = useState<SupportResistance | null>(null);
  const [sws, setSws] = useState<SwsGrowthEntry | null>(null);
  const [histClose, setHistClose] = useState<number | null>(null);
  const [tvQuote, setTvQuote] = useState<StockTvQuote | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const [md, srRes, swsRes, tvRes] = await Promise.all([
          apiFetch<StockMarketData>(`/api/stocks/${encodeURIComponent(ticker)}/market-data`).catch(() => null),
          apiFetch<SupportResistance>(`/api/stocks/${encodeURIComponent(ticker)}/support-resistance`).catch(() => null),
          fetch('/data/egx-growth-peg.json').then((r) => (r.ok ? r.json() : null)).catch(() => null),
          fetch('/data/tv-live-quotes.json').then((r) => (r.ok ? r.json() : null)).catch(() => null),
        ]);
        if (!active) return;
        setData(md);
        const tvEntry = (tvRes as { stocks?: Record<string, StockTvQuote> } | null)?.stocks?.[
          ticker.toUpperCase()
        ];
        if (tvEntry) setTvQuote(tvEntry);
        const swsStock = (swsRes as { stocks?: Record<string, SwsGrowthEntry> } | null)?.stocks?.[
          ticker.toUpperCase()
        ];
        if (swsStock) setSws(swsStock);

        const normSr: SupportResistance | null = srRes
          ? {
              pivot: srRes.pivot ?? srRes.pivotPoint ?? null,
              support1: srRes.support1 ?? srRes.s1 ?? null,
              support2: srRes.support2 ?? srRes.s2 ?? null,
              resistance1: srRes.resistance1 ?? srRes.r1 ?? null,
              resistance2: srRes.resistance2 ?? srRes.r2 ?? null,
            }
          : null;

        const hasApiSr =
          normSr &&
          (normSr.support1 != null ||
            normSr.support2 != null ||
            normSr.resistance1 != null ||
            normSr.resistance2 != null);

        if (hasApiSr) {
          setSr(normSr);
        } else if (
          tvEntry?.s1 != null &&
          tvEntry?.s2 != null &&
          tvEntry?.r1 != null &&
          tvEntry?.r2 != null
        ) {
          setSr({
            pivot: tvEntry.pivot ?? null,
            support1: tvEntry.s1,
            support2: tvEntry.s2,
            resistance1: tvEntry.r1,
            resistance2: tvEntry.r2,
            isCalculatedFallback: true,
            sourceLabel: 'لجلسة الغد (محسوبة يومياً)',
          });
        } else if (
          tvEntry?.high != null &&
          tvEntry?.low != null &&
          tvEntry?.price != null &&
          tvEntry.high >= tvEntry.low
        ) {
          setSr({
            ...computeClassicPivot(tvEntry.high, tvEntry.low, tvEntry.price),
            sourceLabel: 'لجلسة الغد (محسوبة يومياً)',
          });
        } else if (md?.high != null && md?.low != null && md?.closingPrice != null && md.high > md.low) {
          setSr({
            ...computeClassicPivot(md.high, md.low, md.closingPrice),
            sourceLabel: 'لجلسة الغد (محسوبة يومياً)',
          });
        }

        const hasTvSr =
          (tvEntry?.s1 != null && tvEntry?.r1 != null) ||
          (tvEntry?.high != null && tvEntry?.low != null && tvEntry?.price != null);
        if ((!hasApiSr && !hasTvSr) || md?.closingPrice == null || md.closingPrice <= 0) {
          try {
            const histRes = await fetch('/data/egx-history.json');
            if (histRes.ok) {
              const hist = (await histRes.json()) as {
                stocks: Array<{ ticker: string; pairs: Array<[number, number]> }>;
              };
              const match = hist.stocks.find(
                (s) => s.ticker.toUpperCase() === ticker.toUpperCase()
              );
              if (match && match.pairs.length >= 1) {
                const lastHistPrice = match.pairs[match.pairs.length - 1][1];
                if (active) setHistClose(lastHistPrice);

                if (
                  !hasApiSr &&
                  !hasTvSr &&
                  match.pairs.length >= 3 &&
                  !(md?.high != null && md?.low != null && md?.closingPrice != null && md.high > md.low)
                ) {
                  const recent = match.pairs.slice(-20).map((p) => p[1]);
                  const high = Math.max(...recent);
                  const low = Math.min(...recent);
                  const close = md?.closingPrice ?? lastHistPrice;
                  if (active && high > low) {
                    setSr({
                      ...computeClassicPivot(high, low, close),
                      sourceLabel: 'محسوبة فنياً (20 جلسة)',
                    });
                  }
                }
              }
            }
          } catch {
            // ignore
          }
        }
      } finally {
        if (active) setLoading(false);
      }
    })();
    return () => {
      active = false;
    };
  }, [ticker]);

  const effectiveClosingPrice =
    data?.closingPrice != null && data.closingPrice > 0
      ? data.closingPrice
      : tvQuote?.price != null && tvQuote.price > 0
      ? tvQuote.price
      : (histClose ?? sws?.price ?? null);

  const effectivePe = data?.peRatio ?? tvQuote?.pe ?? sws?.peRatio ?? null;
  const effectiveGrowth = data?.earningsGrowthRate ?? sws?.earningsGrowthPct ?? null;
  const effectivePeg =
    data?.pegRatio ??
    sws?.pegRatio ??
    (effectivePe != null && effectivePe > 0 && effectiveGrowth != null && effectiveGrowth > 0
      ? effectivePe / effectiveGrowth
      : null);

  const effectiveEps =
    data?.eps ??
    (effectiveClosingPrice != null && effectivePe != null && effectivePe > 0
      ? effectiveClosingPrice / effectivePe
      : null);
  const effectiveBvps =
    data?.bookValue ??
    (effectiveClosingPrice != null && data?.pbRatio != null && data.pbRatio > 0
      ? effectiveClosingPrice / data.pbRatio
      : null);

  const grahamNumber =
    effectiveEps != null && effectiveBvps != null && effectiveEps > 0 && effectiveBvps > 0
      ? Math.sqrt(22.5 * effectiveEps * effectiveBvps)
      : null;

  const pegFairValue =
    effectiveEps != null && effectiveEps > 0 && effectiveGrowth != null && effectiveGrowth > 0
      ? effectiveEps * effectiveGrowth
      : null;

  const effectiveGraham =
    grahamNumber ?? data?.fairValue ?? data?.shariahMetrics?.fairValueValuation ?? null;

  const effectiveFairValue =
    effectiveGraham != null && pegFairValue != null
      ? (effectiveGraham + pegFairValue) / 2
      : pegFairValue ?? effectiveGraham;

  const fairValueSourceLabel =
    effectiveGraham != null && pegFairValue != null
      ? 'متوسط جراهام + PEG'
      : pegFairValue != null
      ? 'وفق PEG'
      : effectiveGraham != null
      ? 'وفق جراهام'
      : null;

  const isShariahBoardFrozen = SHARIAH_BOARD_FROZEN_TICKERS.includes(ticker.toUpperCase());
  const normalizedShariah = (data?.shariahStatus || '').toLowerCase().replace(/[-_ ]/g, '');
  const isCompliant = isShariahBoardFrozen || normalizedShariah === 'compliant';
  const isExplicitNonCompliant = !isShariahBoardFrozen && (normalizedShariah === 'noncompliant' || normalizedShariah === 'haram');
  const isActivityHaram =
    !isShariahBoardFrozen &&
    (data?.activityCompliant === false ||
      data?.shariahMetrics?.coreActivityCompliant === false ||
      data?.shariahMetrics?.isCompliantActivity === false);
  const activityTypeLabel =
    data?.activityClassification || data?.shariahMetrics?.categoryAr || data?.sectorNameAr || 'نشاط غير متوافق';

  return {
    loading,
    data,
    sr,
    sws,
    tvQuote,
    effectiveClosingPrice,
    effectivePe,
    effectiveGrowth,
    effectivePeg,
    effectiveEps,
    effectiveBvps,
    grahamNumber,
    pegFairValue,
    effectiveFairValue,
    fairValueSourceLabel,
    isShariahBoardFrozen,
    isCompliant,
    isExplicitNonCompliant,
    isActivityHaram,
    activityTypeLabel,
  };
}
