'use client';

import React from 'react';
import { HelpCircle } from 'lucide-react';
import type { MetricKey } from '@/components/assistant/types';

interface ReturnVsInflationChartProps {
  nominalPct: number;
  realPct: number;
  inflationPct: number;
  onExplain: (key: MetricKey) => void;
}

export function ReturnVsInflationChart({
  nominalPct,
  realPct,
  inflationPct,
  onExplain,
}: ReturnVsInflationChartProps) {
  const maxRate = Math.max(35, nominalPct, inflationPct, Math.abs(realPct));
  const years = [0, 1, 2, 3, 4, 5];
  const investedSeries = years.map((y) => Math.round(100 * Math.pow(1 + nominalPct / 100, y)));
  const cashRealSeries = years.map((y) => Math.round(100 / Math.pow(1 + inflationPct / 100, y)));
  const maxVal = Math.max(...investedSeries, 150);

  const W = 240;
  const H = 96;
  const padX = 14;
  const padY = 12;
  const toX = (i: number) => padX + (i / 5) * (W - padX * 2);
  const toY = (v: number) => H - padY - (v / maxVal) * (H - padY * 2);

  const invPath = investedSeries.map((v, i) => `${i === 0 ? 'M' : 'L'} ${toX(i)} ${toY(v)}`).join(' ');
  const cashPath = cashRealSeries.map((v, i) => `${i === 0 ? 'M' : 'L'} ${toX(i)} ${toY(v)}`).join(' ');

  return (
    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col justify-between gap-4">
      <div className="flex items-center justify-between gap-2">
        <strong className="text-[13.5px] text-[var(--ink)]">العائد مقابل التضخم (5 سنوات)</strong>
        <button
          type="button"
          onClick={() => onExplain('real_return')}
          className="inline-flex items-center gap-1 text-[11.5px] font-bold text-[var(--accent)] cursor-pointer hover:underline"
        >
          <HelpCircle className="w-3.5 h-3.5" />
          <span>المعادلة؟</span>
        </button>
      </div>

      {/* 3 Crisp Rate Bars */}
      <div className="flex flex-col gap-2 text-[12px]">
        {[
          { label: 'العائد الاسمي', val: nominalPct, color: '#10b981' },
          { label: 'التضخم المرجعي', val: inflationPct, color: '#f59e0b' },
          { label: 'العائد الحقيقي', val: realPct, color: realPct >= 0 ? '#0ea5e9' : '#ef4444' },
        ].map((row) => (
          <div key={row.label} className="flex items-center gap-2.5">
            <span className="w-24 shrink-0 font-bold text-[var(--ink-secondary)]">{row.label}</span>
            <div className="flex-1 h-2.5 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
              <div
                className="h-full rounded-full"
                style={{ width: `${Math.min(100, Math.max(4, (Math.abs(row.val) / maxRate) * 100))}%`, backgroundColor: row.color }}
              />
            </div>
            <strong className="num-ltr w-12 text-end font-extrabold text-[var(--ink)]">{row.val}%</strong>
          </div>
        ))}
      </div>

      {/* 5-Year Compounding Mini Line Chart */}
      <div className="pt-2 border-t border-[var(--border)]">
        <svg
          viewBox={`0 0 ${W} ${H}`}
          className="w-full h-24 overflow-visible"
          style={{ direction: 'ltr' }}
          aria-label="مقارنة نمو الاستثمار مقابل تآكل الكاش خلال 5 سنوات"
        >
          <path d={cashPath} fill="none" stroke="#ef4444" strokeWidth="2.5" strokeDasharray="4 3" />
          <path d={invPath} fill="none" stroke="#10b981" strokeWidth="3" strokeLinecap="round" />
          <circle cx={toX(5)} cy={toY(investedSeries[5])} r="4" fill="#10b981" />
          <circle cx={toX(5)} cy={toY(cashRealSeries[5])} r="4" fill="#ef4444" />
        </svg>
        <div className="flex items-center justify-between text-[11px] font-bold mt-1">
          <span className="inline-flex items-center gap-1 text-[var(--good)]">
            <i className="w-2 h-2 rounded-full bg-[var(--good)]" />
            خطتك: {investedSeries[5]}%
          </span>
          <span className="inline-flex items-center gap-1 text-[var(--bad)]">
            <i className="w-2 h-2 rounded-full bg-[var(--bad)]" />
            كاش راكد: {cashRealSeries[5]}%
          </span>
        </div>
      </div>
    </div>
  );
}
