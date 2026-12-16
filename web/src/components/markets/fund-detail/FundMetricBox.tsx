'use client';

import React from 'react';

export function FundMetricBox({ label, val }: { label: React.ReactNode; val: string }) {
  return (
    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
      <span className="block text-[12px] text-[var(--ink-muted)] mb-1">{label}</span>
      <strong className="num-ltr text-[17px] font-extrabold">{val}</strong>
    </div>
  );
}
