'use client';

import { StockLogo } from '@/components/StockLogo';
import { isOtcStock, resolveEffectiveStockChangePct } from '@/lib/otc-stocks';
import type { StockMarketData } from '@/lib/stock-pivot';
import type { StockTvQuote } from '@/hooks/markets/useStockDetailData';
import { StockMetricBox as Box } from './StockMetricBox';

interface StockDetailHeaderProps {
  ticker: string;
  data: StockMarketData;
  tvQuote: StockTvQuote | null;
  effectiveClosingPrice: number | null;
  effectiveFairValue: number | null;
  fairValueSourceLabel: string | null;
  effectivePe: number | null;
  effectivePeg: number | null;
  effectiveGrowth: number | null;
}

export function StockDetailHeader({
  ticker,
  data,
  tvQuote,
  effectiveClosingPrice,
  effectiveFairValue,
  fairValueSourceLabel,
  effectivePe,
  effectivePeg,
  effectiveGrowth,
}: StockDetailHeaderProps) {
  const effectiveChangePct = resolveEffectiveStockChangePct(ticker, tvQuote?.changePct);

  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm mb-6">
      <div className="flex flex-wrap items-start justify-between gap-4 mb-6">
        <div className="flex items-center gap-3.5">
          <StockLogo ticker={ticker} hasLogo={tvQuote?.hasLogo ?? true} size={52} />
          <div>
            <div className="flex flex-wrap items-center gap-2">
              <span className="num-ltr text-[13px] font-extrabold text-[var(--accent)]">{ticker.toUpperCase()}</span>
              {isOtcStock(ticker) && (
                <span
                  title="خارج المقصورة (OTC) — التداول الإثنين والأربعاء فقط"
                  className="inline-flex items-center px-2 py-0.5 rounded-md text-[11px] font-bold bg-[var(--warn-soft)] text-[var(--warn)]"
                >
                  خارج المقصورة (OTC)
                </span>
              )}
            </div>
            <h1 className="text-2xl sm:text-3xl font-extrabold m-0 mt-1">{data.nameAr || data.nameEn || ticker}</h1>
          </div>
        </div>
        {effectiveClosingPrice != null && (
          <div className="text-end">
            <span className="block text-[12px] text-[var(--ink-muted)]">
              {tvQuote?.price != null
                ? 'آخر سعر (TradingView)'
                : data.closingPrice != null && data.closingPrice > 0
                ? 'آخر سعر إغلاق'
                : 'سعر الإغلاق (من البيانات التاريخية)'}
            </span>
            <div className="flex items-baseline justify-end gap-2">
              <strong className="num-ltr text-3xl font-extrabold">{effectiveClosingPrice.toFixed(2)} EGP</strong>
              {effectiveChangePct != null && (
                <span
                  className={`num-ltr text-[14px] font-extrabold ${
                    effectiveChangePct > 0
                      ? 'text-[var(--good)]'
                      : effectiveChangePct < 0
                      ? 'text-[var(--bad)]'
                      : 'text-[var(--ink-muted)]'
                  }`}
                >
                  {effectiveChangePct > 0 ? '+' : ''}
                  {effectiveChangePct.toFixed(2)}%
                </span>
              )}
            </div>
          </div>
        )}
      </div>

      <div className="grid grid-cols-2 sm:grid-cols-5 gap-3">
        <Box
          label="القيمة العادلة"
          val={effectiveFairValue != null ? effectiveFairValue.toFixed(2) : '—'}
          sub={fairValueSourceLabel}
        />
        <Box label="P/E" val={effectivePe != null ? effectivePe.toFixed(2) : '—'} />
        <Box label="P/B" val={data.pbRatio != null ? data.pbRatio.toFixed(2) : '—'} />
        <Box label="PEG Ratio" val={effectivePeg != null ? effectivePeg.toFixed(2) : '—'} />
        <Box label="نمو الأرباح" val={effectiveGrowth != null ? `${effectiveGrowth.toFixed(1)}%` : '—'} />
      </div>
    </div>
  );
}
