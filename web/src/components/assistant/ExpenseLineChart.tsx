'use client';

import React, { useState } from 'react';
import { TrendingDown, TrendingUp } from 'lucide-react';
import type { ExpensePeriodMode, ExpenseSeriesPoint } from '@/lib/expense-tracker-engine';

interface ExpenseLineChartProps {
  mode: ExpensePeriodMode;
  series: ExpenseSeriesPoint[];
  periodTotalEgp: number;
  deltaPct: number | null;
  budgetThresholdEgp: number;
  onChangeMode: (mode: ExpensePeriodMode) => void;
}

const MODES: ReadonlyArray<{ id: ExpensePeriodMode; label: string }> = [
  { id: 'daily', label: 'يومي' },
  { id: 'weekly', label: 'أسبوعي' },
  { id: 'monthly', label: 'شهري' },
];

export function ExpenseLineChart({
  mode,
  series,
  periodTotalEgp,
  deltaPct,
  budgetThresholdEgp,
  onChangeMode,
}: ExpenseLineChartProps) {
  const [hoveredIdx, setHoveredIdx] = useState<number | null>(null);
  const activeIdx = hoveredIdx ?? Math.max(0, series.length - 1);
  const activePoint = series[activeIdx];

  const maxVal = Math.max(budgetThresholdEgp * 1.15, ...series.map((s) => s.totalEgp), 500);
  const W = 560;
  const H = 190;
  const padX = 22;
  const padTop = 20;
  const padBottom = 26;
  const plotW = W - padX * 2;
  const plotH = H - padTop - padBottom;

  const toX = (i: number) =>
    series.length <= 1 ? padX + plotW / 2 : padX + (i / (series.length - 1)) * plotW;
  const toY = (v: number) => padTop + plotH - (v / maxVal) * plotH;

  const linePath = series.map((pt, i) => `${i === 0 ? 'M' : 'L'} ${toX(i)} ${toY(pt.totalEgp)}`).join(' ');
  const areaPath =
    series.length > 0
      ? `${linePath} L ${toX(series.length - 1)} ${padTop + plotH} L ${toX(0)} ${padTop + plotH} Z`
      : '';
  const thresholdY = toY(Math.min(maxVal, budgetThresholdEgp));

  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6 flex flex-col gap-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <span className="text-[12px] font-bold text-[var(--ink-muted)] block">
            صرف الفترة الحالية ({mode === 'daily' ? 'اليوم' : mode === 'weekly' ? 'هذا الأسبوع' : 'هذا الشهر'})
          </span>
          <div className="flex flex-wrap items-center gap-2.5 mt-0.5">
            <strong className="num-ltr text-2xl sm:text-3xl font-extrabold text-[var(--ink)]">
              {periodTotalEgp.toLocaleString('en-US')} EGP
            </strong>
            {deltaPct !== null && (
              <span
                className={`num-ltr inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-[12px] font-extrabold ${
                  deltaPct > 0
                    ? 'bg-[var(--bad-soft)] text-[var(--bad)]'
                    : 'bg-[var(--good-soft)] text-[var(--good)]'
                }`}
              >
                {deltaPct > 0 ? <TrendingUp className="w-3.5 h-3.5" /> : <TrendingDown className="w-3.5 h-3.5" />}
                {deltaPct > 0 ? `+${deltaPct}%` : `${deltaPct}%`}
              </span>
            )}
          </div>
        </div>

        {/* Period Mode Switcher */}
        <div className="inline-flex rounded-xl bg-[var(--surface-subtle)] p-1 gap-1 border border-[var(--border)]">
          {MODES.map((m) => (
            <button
              key={m.id}
              type="button"
              onClick={() => onChangeMode(m.id)}
              className={`px-3 py-1.5 rounded-lg text-[12px] font-extrabold cursor-pointer transition-colors ${
                mode === m.id
                  ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                  : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
              }`}
            >
              {m.label}
            </button>
          ))}
        </div>
      </div>

      {/* Active Point Readout Pill */}
      {activePoint && (
        <div className="flex items-center justify-between px-3.5 py-2 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[12px]">
          <span className="font-bold text-[var(--ink-secondary)]">
            الفترة المحددة: <strong className="num-ltr text-[var(--ink)]">{activePoint.label}</strong>
          </span>
          <span className="num-ltr font-extrabold text-[var(--accent)]">
            {Math.round(activePoint.totalEgp).toLocaleString('en-US')} EGP ({activePoint.count} عملية)
          </span>
        </div>
      )}

      {/* SVG Line + Area Chart */}
      <div className="w-full overflow-hidden">
        <svg
          viewBox={`0 0 ${W} ${H}`}
          className="w-full h-48 sm:h-56 overflow-visible"
          style={{ direction: 'ltr' }}
          aria-label="منحنى المصاريف"
        >
          <defs>
            <linearGradient id="expenseLineGrad" x1="0" y1="0" x2="0" y2="1">
              <stop offset="0%" stopColor="#10b981" stopOpacity="0.28" />
              <stop offset="100%" stopColor="#10b981" stopOpacity="0.01" />
            </linearGradient>
          </defs>

          {/* Safe Budget Threshold Dashed Line */}
          <line
            x1={padX}
            y1={thresholdY}
            x2={W - padX}
            y2={thresholdY}
            stroke="#f59e0b"
            strokeWidth="1.5"
            strokeDasharray="5 4"
          />
          <text x={W - padX} y={thresholdY - 5} textAnchor="end" fill="#f59e0b" fontSize="10" fontWeight="700">
            حد الميزانية ({budgetThresholdEgp.toLocaleString('en-US')})
          </text>

          {/* Area & Line */}
          {areaPath && <path d={areaPath} fill="url(#expenseLineGrad)" />}
          {linePath && (
            <path d={linePath} fill="none" stroke="#10b981" strokeWidth="3" strokeLinecap="round" strokeLinejoin="round" />
          )}

          {/* Interactive Data Points & X-Axis Labels */}
          {series.map((pt, i) => {
            const x = toX(i);
            const y = toY(pt.totalEgp);
            const isSel = i === activeIdx;
            const showLabel = series.length <= 8 || i % 2 === 0 || i === series.length - 1;

            return (
              <g
                key={pt.key}
                className="cursor-pointer"
                onMouseEnter={() => setHoveredIdx(i)}
                onClick={() => setHoveredIdx(i)}
              >
                <circle cx={x} cy={y} r="14" fill="transparent" />
                <circle
                  cx={x}
                  cy={y}
                  r={isSel ? 5.5 : 3.5}
                  fill={pt.totalEgp > budgetThresholdEgp ? '#ef4444' : '#10b981'}
                  stroke="var(--surface)"
                  strokeWidth="2"
                />
                {showLabel && (
                  <text
                    x={x}
                    y={H - 6}
                    textAnchor="middle"
                    fill={isSel ? 'var(--ink)' : 'var(--ink-muted)'}
                    fontSize="10"
                    fontWeight={isSel ? '800' : '600'}
                  >
                    {pt.label}
                  </text>
                )}
              </g>
            );
          })}
        </svg>
      </div>
    </section>
  );
}
