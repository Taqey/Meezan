'use client';

import React from 'react';
import { AlertOctagon, AlertTriangle, CheckCircle2, Lightbulb } from 'lucide-react';
import type { ExpenseInsight } from '@/lib/expense-tracker-engine';

interface ExpenseInsightsPanelProps {
  insights: ExpenseInsight[];
}

export function ExpenseInsightsPanel({ insights }: ExpenseInsightsPanelProps) {
  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 flex flex-col gap-3">
      <strong className="text-[14.5px] font-extrabold text-[var(--ink)]">
        توصيات وتحذيرات ميزان الذكية
      </strong>
      <div className="flex flex-col gap-2.5">
        {insights.map((ins) => {
          const style =
            ins.severity === 'danger'
              ? {
                  cls: 'bg-[var(--bad-soft)] border-[var(--bad)]/30 text-[var(--bad)]',
                  Icon: AlertOctagon,
                }
              : ins.severity === 'warn'
                ? {
                    cls: 'bg-[var(--warn-soft)] border-[var(--warn)]/30 text-[var(--warn)]',
                    Icon: AlertTriangle,
                  }
                : ins.severity === 'good'
                  ? {
                      cls: 'bg-[var(--good-soft)] border-[var(--good)]/30 text-[var(--good)]',
                      Icon: CheckCircle2,
                    }
                  : {
                      cls: 'bg-[var(--accent-soft)] border-[var(--accent)]/30 text-[var(--accent)]',
                      Icon: Lightbulb,
                    };
          const Icon = style.Icon;

          return (
            <div key={ins.id} className={`p-3.5 rounded-2xl border flex items-start gap-2.5 ${style.cls}`}>
              <Icon className="w-4 h-4 shrink-0 mt-0.5" />
              <div className="min-w-0">
                <strong className="block text-[13px] mb-0.5">{ins.titleAr}</strong>
                <p className="text-[12px] text-[var(--ink)] m-0 leading-relaxed opacity-90">{ins.bodyAr}</p>
              </div>
            </div>
          );
        })}
      </div>
    </section>
  );
}
