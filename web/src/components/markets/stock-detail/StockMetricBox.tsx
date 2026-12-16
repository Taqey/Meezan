'use client';

import React from 'react';

export function StockMetricBox({ label, val, sub }: { label: string; val: string; sub?: string | null }) {
  return (
    <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
      <span className="block text-[11.5px] text-[var(--ink-muted)] mb-0.5">{label}</span>
      <strong className="num-ltr text-[17px] font-extrabold block">{val}</strong>
      {sub && <span className="block text-[11px] font-bold text-[var(--accent)] mt-0.5">{sub}</span>}
    </div>
  );
}
