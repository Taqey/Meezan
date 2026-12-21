'use client';

import React from 'react';

interface StockMultiplesPanelProps {
  effectivePe: number | null;
  pbRatio: number | null | undefined;
  effectivePeg: number | null;
  effectiveEps: number | null;
  effectiveBvps: number | null;
  effectiveClosingPrice: number | null;
}

export function StockMultiplesPanel({
  effectivePe,
  pbRatio,
  effectivePeg,
  effectiveEps,
  effectiveBvps,
  effectiveClosingPrice,
}: StockMultiplesPanelProps) {
  return (
    <div className="p-4 border-t border-[var(--border)] bg-[var(--surface)]/60 flex flex-col gap-3 text-[13px]">
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-2.5">
        <div className="p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-1">
          <div className="flex items-center justify-between gap-2">
            <span className="font-bold text-[var(--ink-secondary)]">مضاعف الربحية (P/E)</span>
            <strong className="num-ltr text-[16px] font-extrabold text-[var(--accent)]">
              {effectivePe != null ? `${effectivePe.toFixed(2)}x` : 'غير متاح'}
            </strong>
          </div>
          <div className="flex items-center justify-between gap-2 text-[11.5px] text-[var(--ink-muted)]">
            <span>السعر ÷ ربحية السهم</span>
            {effectiveEps != null && (
              <span className="num-ltr">EPS: {effectiveEps.toFixed(2)}</span>
            )}
          </div>
        </div>

        <div className="p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-1">
          <div className="flex items-center justify-between gap-2">
            <span className="font-bold text-[var(--ink-secondary)]">مضاعف القيمة الدفترية (P/B)</span>
            <strong className="num-ltr text-[16px] font-extrabold text-[var(--good)]">
              {pbRatio != null ? `${pbRatio.toFixed(2)}x` : 'غير متاح'}
            </strong>
          </div>
          <div className="flex items-center justify-between gap-2 text-[11.5px] text-[var(--ink-muted)]">
            <span>السعر ÷ القيمة الدفترية</span>
            {effectiveBvps != null && (
              <span className="num-ltr">BVPS: {effectiveBvps.toFixed(2)}</span>
            )}
          </div>
        </div>
      </div>

      {effectivePeg != null && (
        <div className="p-2.5 rounded-lg bg-[var(--bg)] border border-[var(--border)] flex items-center justify-between text-[12.5px]">
          <span className="font-bold text-[var(--ink-secondary)]">مؤشر النمو (PEG)</span>
          <strong className="num-ltr font-extrabold text-[var(--ink)]">{effectivePeg.toFixed(2)}</strong>
        </div>
      )}

      {effectiveClosingPrice != null && (
        <div className="text-[11.5px] text-[var(--ink-muted)]">
          محسوب بناءً على آخر سعر إغلاق ({effectiveClosingPrice.toFixed(2)} ج.م)
        </div>
      )}
    </div>
  );
}
