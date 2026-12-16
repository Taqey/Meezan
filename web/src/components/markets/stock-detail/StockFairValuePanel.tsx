'use client';

import React from 'react';
import type { ShariahMetricsData, StockMarketData, SwsGrowthEntry } from '@/lib/stock-pivot';

interface StockFairValuePanelProps {
  data: StockMarketData;
  grahamNumber: number | null;
  pegFairValue: number | null;
  effectiveEps: number | null | undefined;
  effectiveBvps: number | null | undefined;
  sws: SwsGrowthEntry | null;
  metrics: ShariahMetricsData | null | undefined;
}

export function StockFairValuePanel({
  data,
  grahamNumber,
  pegFairValue,
  effectiveEps,
  effectiveBvps,
  sws,
  metrics,
}: StockFairValuePanelProps) {
  return (
    <div className="p-4 border-t border-[var(--border)] bg-[var(--surface)]/60 flex flex-col gap-3 text-[13px]">
      <div className="flex items-center justify-between">
        <span className="font-bold text-[var(--ink-secondary)]">رقم جراهام (Graham Number)</span>
        <strong className="num-ltr text-[15px] font-extrabold text-[var(--accent)]">
          {grahamNumber != null ? `${grahamNumber.toFixed(2)} EGP` : 'غير متاح'}
        </strong>
      </div>
      <div className="flex items-center justify-between">
        <span className="font-bold text-[var(--ink-secondary)]">القيمة العادلة بـ PEG (عند PEG = 1)</span>
        <strong className="num-ltr text-[15px] font-extrabold text-[var(--good)]">
          {pegFairValue != null ? `${pegFairValue.toFixed(2)} EGP` : 'غير متاح'}
        </strong>
      </div>
      {grahamNumber != null && pegFairValue != null && (
        <div className="flex items-center justify-between pt-2 border-t border-[var(--border)]">
          <span className="font-bold text-[var(--ink)]">المتوسط التقديري للقيمة العادلة</span>
          <strong className="num-ltr text-[15px] font-extrabold text-[var(--gold)]">
            {((grahamNumber + pegFairValue) / 2).toFixed(2)} EGP
          </strong>
        </div>
      )}
      <div className="grid grid-cols-2 gap-2 text-[12px]">
        <div className="p-2.5 rounded-lg bg-[var(--bg)] border border-[var(--border)] flex justify-between">
          <span className="text-[var(--ink-muted)]">ربحية السهم (EPS)</span>
          <strong className="num-ltr">{effectiveEps != null ? effectiveEps.toFixed(2) : '—'}</strong>
        </div>
        <div className="p-2.5 rounded-lg bg-[var(--bg)] border border-[var(--border)] flex justify-between">
          <span className="text-[var(--ink-muted)]">القيمة الدفترية (BVPS)</span>
          <strong className="num-ltr">{effectiveBvps != null ? effectiveBvps.toFixed(2) : '—'}</strong>
        </div>
      </div>
      <div className="text-[11.5px] text-[var(--ink-muted)] num-ltr">
        جراهام: √(22.5 × EPS × BVPS) · PEG: EPS × معدل نمو الأرباح %
      </div>
      {sws?.revenueGrowthPct != null && (
        <div className="flex justify-between pt-2 border-t border-[var(--border)] text-[12.5px]">
          <span className="text-[var(--ink-muted)]">نمو الإيرادات السنوي (Simply Wall St)</span>
          <strong className="num-ltr text-[var(--good)]">{sws.revenueGrowthPct.toFixed(1)}%</strong>
        </div>
      )}
      {metrics?.fairValueValuation != null && (
        <div className="flex justify-between pt-2 border-t border-[var(--border)] text-[12.5px]">
          <span className="text-[var(--ink-muted)]">تقييم القيمة العادلة المرجعي</span>
          <strong className="num-ltr">{metrics.fairValueValuation.toFixed(2)} EGP</strong>
        </div>
      )}
      {data.fairValueMethods && data.fairValueMethods.length > 0 && (
        <div className="pt-2 border-t border-[var(--border)] flex flex-col gap-1.5">
          {data.fairValueMethods.map((m, idx) => (
            <div key={idx} className="flex justify-between text-[12px]">
              <span className={m.isExcluded ? 'line-through text-[var(--ink-muted)]' : ''}>
                {m.methodName || m.name}
              </span>
              <strong className="num-ltr">
                {(m.value ?? m.fairValue) != null ? `${(m.value ?? m.fairValue)!.toFixed(2)} EGP` : '—'}
              </strong>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
