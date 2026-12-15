'use client';

import React, { useState } from 'react';
import type { AllocationBucket, BucketKey } from '@/lib/finance-engine';

interface AllocationDonutChartProps {
  buckets: AllocationBucket[];
  monthlyInvestableEgp: number;
}

export function AllocationDonutChart({ buckets, monthlyInvestableEgp }: AllocationDonutChartProps) {
  const [activeKey, setActiveKey] = useState<BucketKey | null>(null);
  const activeBucket = buckets.find((b) => b.key === activeKey) ?? null;

  const r = 64;
  const c = 2 * Math.PI * r;
  let cumulativePct = 0;

  return (
    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col sm:flex-row items-center gap-5">
      {/* Interactive SVG Donut */}
      <div className="relative w-44 h-44 shrink-0">
        <svg
          viewBox="0 0 164 164"
          className="w-full h-full"
          style={{ direction: 'ltr' }}
          aria-label="توزيع المحفظة الاستثمارية"
        >
          <circle cx="82" cy="82" r={r} fill="none" stroke="var(--surface-subtle)" strokeWidth="22" />
          {buckets.map((b) => {
            const sliceLen = (b.pct / 100) * c;
            const dashArray = `${Math.max(0, sliceLen - 1.5)} ${c}`;
            const offset = -(cumulativePct / 100) * c;
            cumulativePct += b.pct;
            const isActive = activeKey === b.key;

            return (
              <circle
                key={b.key}
                cx="82"
                cy="82"
                r={r}
                fill="none"
                stroke={b.color}
                strokeWidth={isActive ? 26 : 22}
                strokeDasharray={dashArray}
                strokeDashoffset={offset}
                transform="rotate(-90 82 82)"
                className="transition-all duration-200 cursor-pointer"
                onMouseEnter={() => setActiveKey(b.key)}
                onMouseLeave={() => setActiveKey(null)}
                onClick={() => setActiveKey((prev) => (prev === b.key ? null : b.key))}
              />
            );
          })}
        </svg>

        {/* Center Readout */}
        <div className="absolute inset-0 flex flex-col items-center justify-center text-center pointer-events-none px-5">
          <span className="text-[10.5px] font-bold text-[var(--ink-muted)] truncate max-w-full">
            {activeBucket ? `${activeBucket.pct}%` : 'الإجمالي / شهر'}
          </span>
          <strong className="num-ltr text-[16px] font-extrabold text-[var(--ink)] leading-tight mt-0.5">
            {(activeBucket ? activeBucket.amountEgp : monthlyInvestableEgp).toLocaleString('en-US')}
          </strong>
          <span className="num-ltr text-[10px] font-bold text-[var(--accent)]">EGP</span>
        </div>
      </div>

      {/* Compact Interactive Legend */}
      <div className="flex-1 w-full flex flex-col gap-2 min-w-0">
        {buckets.map((b) => {
          const isActive = activeKey === b.key;
          return (
            <button
              key={b.key}
              type="button"
              onMouseEnter={() => setActiveKey(b.key)}
              onMouseLeave={() => setActiveKey(null)}
              onClick={() => setActiveKey((prev) => (prev === b.key ? null : b.key))}
              className={`w-full text-start px-3 py-2 rounded-xl border transition-colors cursor-pointer flex items-center justify-between gap-2 ${
                isActive
                  ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                  : 'border-[var(--border)] bg-[var(--surface)]'
              }`}
            >
              <span className="inline-flex items-center gap-2 text-[12.5px] font-bold min-w-0">
                <i className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: b.color }} />
                <span className="truncate">{b.labelAr}</span>
              </span>
              <span className="num-ltr text-[12.5px] font-extrabold shrink-0 whitespace-nowrap">
                <span className="text-[var(--ink)]">{b.amountEgp.toLocaleString('en-US')}</span>{' '}
                <span className="text-[var(--accent)]">({b.pct}%)</span>
              </span>
            </button>
          );
        })}
      </div>
    </div>
  );
}
