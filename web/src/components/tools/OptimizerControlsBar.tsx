'use client';

import { Layers, PieChart } from 'lucide-react';
import type { PriceSeries } from '@/lib/portfolio-optimizer';

interface OptimizerControlsBarProps {
  mode: 'stocks' | 'sectors';
  onChangeMode: (mode: 'stocks' | 'sectors') => void;
  indexSeries: PriceSeries | null;
  datasetMeta: { updatedAt: string; fromDate: string } | null;
  rfNetPct: number;
  rfGrossPct: number;
  budgetEgp: number;
  onChangeBudget: (budget: number) => void;
}

export function OptimizerControlsBar({
  mode,
  onChangeMode,
  indexSeries,
  datasetMeta,
  rfNetPct,
  rfGrossPct,
  budgetEgp,
  onChangeBudget,
}: OptimizerControlsBarProps) {
  return (
    <>
      <div className="flex flex-wrap items-center justify-between gap-4 mb-5">
        <div className="flex flex-wrap gap-2">
          <button
            type="button"
            onClick={() => onChangeMode('stocks')}
            className={`inline-flex items-center gap-1.5 px-4 py-2 rounded-full text-[13px] font-bold border cursor-pointer ${
              mode === 'stocks'
                ? 'bg-[var(--accent)] text-[var(--accent-fg)] border-[var(--accent)]'
                : 'bg-[var(--bg)] border-[var(--border)] text-[var(--ink-secondary)]'
            }`}
          >
            <PieChart className="w-4 h-4" />
            <span>أفضل أسهم للمحفظة</span>
          </button>
          <button
            type="button"
            onClick={() => onChangeMode('sectors')}
            className={`inline-flex items-center gap-1.5 px-4 py-2 rounded-full text-[13px] font-bold border cursor-pointer ${
              mode === 'sectors'
                ? 'bg-[var(--accent)] text-[var(--accent-fg)] border-[var(--accent)]'
                : 'bg-[var(--bg)] border-[var(--border)] text-[var(--ink-secondary)]'
            }`}
          >
            <Layers className="w-4 h-4" />
            <span>اختيار الأفضل لكل قطاع</span>
          </button>
        </div>

        <div className="inline-flex items-center gap-2 px-3.5 py-1.5 rounded-full bg-[var(--bg)] border border-[var(--border)] text-[12px]">
          <span className="w-2 h-2 rounded-full bg-[var(--good)]" />
          <span className="text-[var(--ink-secondary)] font-bold">
            المؤشر المرجعي: {indexSeries ? `${indexSeries.name} (${indexSeries.points.length} جلسة)` : 'EGX 100 متساوي الأوزان'}
          </span>
          {datasetMeta && (
            <span className="text-[var(--ink-muted)] num-ltr hidden sm:inline">
              · {datasetMeta.fromDate} → {datasetMeta.updatedAt}
            </span>
          )}
        </div>
      </div>

      <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 mb-5">
        <div className="px-4 py-3 rounded-xl border border-[var(--border)] bg-[var(--bg)] flex flex-col justify-center">
          <span className="text-[12px] text-[var(--ink-muted)] font-bold">
            العائد الخالي من المخاطر (مُدار من الإدارة — أذون الخزانة)
          </span>
          <div className="flex flex-wrap items-center gap-2 mt-1">
            <strong className="num-ltr text-[15px] font-extrabold text-[var(--accent)]">
              {rfNetPct}% صافي بعد الضريبة
            </strong>
            <span className="text-[var(--ink-muted)] text-[12px] num-ltr">
              ({rfGrossPct}% قبل الضريبة)
            </span>
          </div>
        </div>
        <div>
          <label className="block text-[12.5px] font-bold mb-1">إجمالي مبلغ المحفظة (ج.م)</label>
          <input
            type="number"
            min={0}
            step={1000}
            value={budgetEgp}
            onChange={(e) => onChangeBudget(Number(e.target.value || 0))}
            className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
          />
        </div>
      </div>
    </>
  );
}
