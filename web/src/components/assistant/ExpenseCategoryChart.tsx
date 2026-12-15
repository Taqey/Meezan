'use client';

import React, { useState } from 'react';
import { ChevronDown } from 'lucide-react';
import type { ExpenseCategorySlice } from '@/lib/expense-tracker-engine';

interface ExpenseCategoryChartProps {
  categories: ExpenseCategorySlice[];
}

export function ExpenseCategoryChart({ categories }: ExpenseCategoryChartProps) {
  const [expandedCat, setExpandedCat] = useState<string | null>(null);

  if (categories.length === 0) {
    return (
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 flex items-center justify-center text-[13px] text-[var(--ink-muted)]">
        لا توجد مصاريف مسجلة في هذه الفترة لعرض توزيع الفئات.
      </div>
    );
  }

  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 flex flex-col gap-3">
      <div className="flex items-center justify-between gap-2">
        <strong className="text-[14.5px] font-extrabold text-[var(--ink)]">أين تذهب مصاريفك؟</strong>
        <span className="text-[11px] text-[var(--ink-muted)]">اضغط على الفئة للتفاصيل</span>
      </div>

      <div className="flex flex-col gap-2">
        {categories.map((c) => {
          const isOpen = expandedCat === c.category;
          return (
            <div key={c.category} className="flex flex-col gap-1.5">
              <button
                type="button"
                onClick={() => setExpandedCat((prev) => (prev === c.category ? null : c.category))}
                className="w-full text-start flex flex-col gap-1 cursor-pointer group"
              >
                <div className="flex items-center justify-between text-[12px] font-bold">
                  <span className="inline-flex items-center gap-1.5 text-[var(--ink)] group-hover:text-[var(--accent)]">
                    <i className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: c.color }} />
                    <span>{c.labelAr}</span>
                    {c.subcategories.length > 0 && (
                      <ChevronDown
                        className={`w-3.5 h-3.5 text-[var(--ink-muted)] transition-transform ${
                          isOpen ? 'rotate-180' : ''
                        }`}
                      />
                    )}
                  </span>
                  <span className="num-ltr text-[var(--ink-secondary)]">
                    {c.totalEgp.toLocaleString('en-US')} EGP ({c.pct}%)
                  </span>
                </div>
                <div className="h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
                  <div className="h-full rounded-full" style={{ width: `${c.pct}%`, backgroundColor: c.color }} />
                </div>
              </button>

              {isOpen && c.subcategories.length > 0 && (
                <div className="flex flex-wrap gap-1.5 pt-1 pr-3">
                  {c.subcategories.map((sub) => (
                    <span
                      key={sub.id}
                      className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-lg bg-[var(--bg)] border border-[var(--border)] text-[11px] font-bold"
                    >
                      <span className="text-[var(--ink)]">{sub.labelAr}:</span>
                      <span className="num-ltr text-[var(--accent)]">
                        {sub.totalEgp.toLocaleString('en-US')} EGP
                      </span>
                    </span>
                  ))}
                </div>
              )}
            </div>
          );
        })}
      </div>
    </section>
  );
}
