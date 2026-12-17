'use client';

import type { FundRangeKey } from '@/lib/fund-description';

const RANGES: Array<{ key: FundRangeKey; label: string }> = [
  { key: '1W', label: 'أسبوع' },
  { key: '1M', label: 'شهر' },
  { key: '3M', label: '3 شهور' },
  { key: '6M', label: '6 شهور' },
  { key: 'YTD', label: 'العام الحالي' },
  { key: '1Y', label: 'سنة' },
  { key: '3Y', label: '3 سنين' },
  { key: '5Y', label: '5 سنين' },
];

interface FundPerformanceChartCardProps {
  range: FundRangeKey;
  onRangeChange: (range: FundRangeKey) => void;
  displayRangeReturn: number | null;
  chartPoints: Array<{ date: string; price: number }>;
  svgGeometry: {
    W: number;
    H: number;
    linePath: string;
    areaPath: string;
  } | null;
}

export function FundPerformanceChartCard({
  range,
  onRangeChange,
  displayRangeReturn,
  chartPoints,
  svgGeometry,
}: FundPerformanceChartCardProps) {
  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm">
      <div className="flex flex-wrap items-center justify-between gap-4 mb-5">
        <div>
          <h2 className="text-lg font-extrabold m-0">أداء سعر الوثيقة (NAV)</h2>
          {displayRangeReturn != null && (
            <span className="text-[13px] text-[var(--ink-muted)]">
              عائد الفترة المختارة:{' '}
              <strong className={`num-ltr ${displayRangeReturn >= 0 ? 'text-[var(--good)]' : 'text-[var(--bad)]'}`}>
                {displayRangeReturn >= 0 ? '+' : ''}{displayRangeReturn.toFixed(2)}%
              </strong>
            </span>
          )}
        </div>

        <div className="inline-flex flex-wrap gap-1 p-1 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
          {RANGES.map((r) => (
            <button
              key={r.key}
              type="button"
              onClick={() => onRangeChange(r.key)}
              className={`px-3 py-1.5 rounded-xl text-[12px] font-bold cursor-pointer ${
                range === r.key
                  ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                  : 'text-[var(--ink-secondary)]'
              }`}
            >
              {r.label}
            </button>
          ))}
        </div>
      </div>

      {svgGeometry ? (
        <div className="rounded-2xl bg-[#0b1320] p-4">
          <svg viewBox={`0 0 ${svgGeometry.W} ${svgGeometry.H}`} className="w-full h-52">
            <defs>
              <linearGradient id="fundNavGrad" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="#10b981" stopOpacity="0.35" />
                <stop offset="100%" stopColor="#10b981" stopOpacity="0.02" />
              </linearGradient>
            </defs>
            <path d={svgGeometry.areaPath} fill="url(#fundNavGrad)" />
            <path d={svgGeometry.linePath} fill="none" stroke="#10b981" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round" />
          </svg>
          <div className="flex justify-between text-[11.5px] text-[#94a3b8] num-ltr mt-2">
            <span>{chartPoints[0]?.date.slice(0, 10)} · {chartPoints[0]?.price.toFixed(2)}</span>
            <span>
              {chartPoints[chartPoints.length - 1]?.date.slice(0, 10)} ·{' '}
              {chartPoints[chartPoints.length - 1]?.price.toFixed(2)}
            </span>
          </div>
        </div>
      ) : (
        <div className="p-6 rounded-2xl bg-[var(--bg)] border border-[var(--border)] text-center text-[13px] text-[var(--ink-muted)]">
          لا تتوفر سلسلة أسعار تاريخية كافية لهذا الصندوق حالياً.
        </div>
      )}
    </div>
  );
}
