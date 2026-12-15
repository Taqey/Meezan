'use client';

import React from 'react';
import type { FinancialInput, FinancialPlanResult } from '@/lib/finance-engine';

interface CashflowStoryChartProps {
  input: FinancialInput;
  plan: FinancialPlanResult;
}

export function CashflowStoryChart({ input, plan }: CashflowStoryChartProps) {
  const income = Math.max(1, input.monthlyIncome);
  const essentials = Math.max(0, input.monthlyEssentials);
  const installments = Math.max(0, input.monthlyInstallments);
  const wants = Math.max(0, input.monthlyWants);
  const investable = Math.max(0, plan.monthlyInvestableEgp);
  const emergencyPart = Math.max(0, plan.monthlySurplus - investable);

  const segments = [
    { key: 'essentials', label: 'أساسيات', amount: essentials, color: '#64748b' },
    { key: 'installments', label: 'أقساط', amount: installments, color: '#f59e0b' },
    { key: 'wants', label: 'ترفيه', amount: wants, color: '#8b5cf6' },
    { key: 'emergency', label: 'طوارئ', amount: emergencyPart, color: '#0ea5e9' },
    { key: 'invest', label: 'استثمار', amount: investable, color: '#10b981' },
  ].filter((s) => s.amount > 0);

  return (
    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-3">
      <div className="flex items-center justify-between gap-2 text-[12px]">
        <strong className="text-[var(--ink)]">أين يذهب دخلك الشهري؟</strong>
        <span className="num-ltr font-extrabold text-[var(--ink-secondary)]">
          {income.toLocaleString('en-US')} EGP
        </span>
      </div>

      {/* Proportional Stacked Bar */}
      <div className="flex h-3.5 rounded-full overflow-hidden gap-0.5 bg-[var(--surface-subtle)]">
        {segments.map((s) => (
          <div
            key={s.key}
            style={{ flexGrow: s.amount, backgroundColor: s.color }}
            title={`${s.label}: ${s.amount.toLocaleString('en-US')} EGP`}
          />
        ))}
      </div>

      {/* Compact Legend Chips */}
      <div className="flex flex-wrap gap-2 text-[11.5px]">
        {segments.map((s) => (
          <span
            key={s.key}
            className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-lg bg-[var(--surface)] border border-[var(--border)] font-bold"
          >
            <i className="w-2 h-2 rounded-full shrink-0" style={{ backgroundColor: s.color }} />
            <span className="text-[var(--ink-secondary)]">{s.label}:</span>
            <span className="num-ltr text-[var(--ink)]">{s.amount.toLocaleString('en-US')}</span>
          </span>
        ))}
      </div>
    </div>
  );
}
