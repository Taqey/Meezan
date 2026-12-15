'use client';

import React from 'react';
import type { ExpenseCategorySlice } from '@/lib/expense-tracker-engine';

interface ExpenseCategoryChartProps {
  categories: ExpenseCategorySlice[];
}

export function ExpenseCategoryChart({ categories }: ExpenseCategoryChartProps) {
  if (categories.length === 0) {
    return (
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 flex items-center justify-center text-[13px] text-[var(--ink-muted)]">
        لا توجد مصاريف مسجلة في هذه الفترة لعرض توزيع الفئات.
      </div>
    );
  }

  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 flex flex-col gap-3.5">
      <strong className="text-[14.5px] font-extrabold text-[var(--ink)]">أين تذهب مصاريفك؟</strong>
      <div className="flex flex-col gap-2.5">
        {categories.map((c) => (
          <div key={c.category} className="flex flex-col gap-1">
            <div className="flex items-center justify-between text-[12px] font-bold">
              <span className="inline-flex items-center gap-1.5 text-[var(--ink)]">
                <i className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: c.color }} />
                {c.labelAr}
              </span>
              <span className="num-ltr text-[var(--ink-secondary)]">
                {c.totalEgp.toLocaleString('en-US')} EGP ({c.pct}%)
              </span>
            </div>
            <div className="h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
              <div className="h-full rounded-full" style={{ width: `${c.pct}%`, backgroundColor: c.color }} />
            </div>
          </div>
        ))}
      </div>
    </section>
  );
}
