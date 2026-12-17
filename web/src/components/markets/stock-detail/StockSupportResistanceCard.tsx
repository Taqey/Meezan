'use client';

import type { SupportResistance } from '@/lib/stock-pivot';
import { StockMetricBox as Box } from './StockMetricBox';

export function StockSupportResistanceCard({ sr }: { sr: SupportResistance | null }) {
  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
      <div className="flex items-center justify-between gap-2 mb-4">
        <h2 className="text-lg font-extrabold m-0">مستويات الدعم والمقاومة</h2>
        {sr?.isCalculatedFallback && (
          <span className="text-[11px] font-bold px-2.5 py-0.5 rounded-full bg-[var(--accent-soft)] text-[var(--accent)]">
            {sr.sourceLabel || 'لجلسة الغد (محسوبة يومياً)'}
          </span>
        )}
      </div>
      <div className="grid grid-cols-2 gap-3">
        <Box label="الدعم الأول (S1)" val={sr?.support1 != null ? sr.support1.toFixed(2) : '—'} />
        <Box label="الدعم الثاني (S2)" val={sr?.support2 != null ? sr.support2.toFixed(2) : '—'} />
        <Box label="المقاومة الأولى (R1)" val={sr?.resistance1 != null ? sr.resistance1.toFixed(2) : '—'} />
        <Box label="المقاومة الثانية (R2)" val={sr?.resistance2 != null ? sr.resistance2.toFixed(2) : '—'} />
      </div>
      {sr?.pivot != null && (
        <div className="mt-3 p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)] flex justify-between items-center text-[13px]">
          <span className="text-[var(--ink-muted)] font-bold">نقطة الارتكاز (Pivot)</span>
          <strong className="num-ltr font-extrabold">{sr.pivot.toFixed(2)}</strong>
        </div>
      )}
    </div>
  );
}
