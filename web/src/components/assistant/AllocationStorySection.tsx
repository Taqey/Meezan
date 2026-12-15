'use client';

import React from 'react';
import { HelpCircle, PieChart } from 'lucide-react';
import type { FinancialInput, FinancialPlanResult } from '@/lib/finance-engine';
import type { MetricKey } from '@/components/assistant/types';

interface AllocationStorySectionProps {
  input: FinancialInput;
  plan: FinancialPlanResult;
  onToggleSimplified: (simplified: boolean) => void;
  onExplain: (key: MetricKey) => void;
}

export function AllocationStorySection({
  input,
  plan,
  onToggleSimplified,
  onExplain,
}: AllocationStorySectionProps) {
  const hasGold = plan.buckets.some((b) => b.key === 'gold');

  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6 flex flex-col gap-4">
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div>
          <span className="inline-flex items-center gap-1.5 text-[12px] font-bold text-[var(--accent)] mb-1">
            <PieChart className="w-3.5 h-3.5" />
            <span>الفصل 3 · كيف توزّع فلوسك شهرياً؟</span>
          </span>
          <h2 className="text-lg sm:text-xl font-extrabold m-0">
            استراتيجية التوزيع ({plan.selectedRuleName})
          </h2>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <button
            type="button"
            onClick={() => onExplain('allocation_rule')}
            className="inline-flex items-center gap-1 px-3 py-1.5 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] text-[12px] font-bold cursor-pointer"
          >
            <HelpCircle className="w-3.5 h-3.5" />
            <span>لماذا هذه القاعدة؟</span>
          </button>
          {hasGold && (
            <button
              type="button"
              onClick={() => onExplain('gold_hedge')}
              className="inline-flex items-center gap-1 px-3 py-1.5 rounded-xl bg-[var(--surface-subtle)] text-[var(--ink)] text-[12px] font-bold cursor-pointer hover:text-[var(--accent)]"
            >
              <HelpCircle className="w-3.5 h-3.5" />
              <span>دور الذهب؟</span>
            </button>
          )}
        </div>
      </div>

      {/* Expected Return + Simplified Toggle */}
      <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-wrap items-center justify-between gap-3">
        <div className="flex flex-wrap items-center gap-3 text-[13px]">
          <span className="text-[var(--ink-secondary)]">
            العائد السنوي المتوقع:{' '}
            <strong className="num-ltr text-[var(--ink)]">{plan.expectedReturnNominal}% اسمي</strong>
            {' / '}
            <strong className={`num-ltr ${plan.expectedReturnReal >= 0 ? 'text-[var(--good)]' : 'text-[var(--bad)]'}`}>
              {plan.expectedReturnReal}% حقيقي بعد التضخم
            </strong>
          </span>
          <button
            type="button"
            onClick={() => onExplain('real_return')}
            className="inline-flex items-center gap-1 text-[12px] font-bold text-[var(--accent)] cursor-pointer hover:underline"
          >
            <HelpCircle className="w-3.5 h-3.5" />
            <span>كيف اتحسب العائد؟</span>
          </button>
        </div>

        {plan.canUseSimplifiedBalanced && (
          <div className="inline-flex rounded-xl bg-[var(--surface-subtle)] p-1 gap-1 shrink-0">
            <button
              type="button"
              onClick={() => onToggleSimplified(false)}
              className={`px-3 py-1 rounded-lg text-[12px] font-bold cursor-pointer transition-colors ${
                !input.simplifiedBalancedMode
                  ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                  : 'text-[var(--ink-secondary)]'
              }`}
            >
              خطة مفصّلة
            </button>
            <button
              type="button"
              onClick={() => onToggleSimplified(true)}
              className={`px-3 py-1 rounded-lg text-[12px] font-bold cursor-pointer transition-colors ${
                input.simplifiedBalancedMode
                  ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                  : 'text-[var(--ink-secondary)]'
              }`}
            >
              مبسّطة (متوازن)
            </button>
          </div>
        )}
      </div>

      {/* Visual Number-Line */}
      <div className="flex h-4 rounded-full overflow-hidden gap-0.5 bg-[var(--surface-subtle)]">
        {plan.buckets.map((b) => (
          <div key={b.key} style={{ flexGrow: b.pct, backgroundColor: b.color }} title={`${b.labelAr}: ${b.pct}%`} />
        ))}
      </div>

      <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-3">
        {plan.buckets.map((b) => (
          <div key={b.key} className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
            <div className="flex items-center justify-between gap-2 mb-1">
              <span className="inline-flex items-center gap-1.5 text-[12.5px] font-bold">
                <i className="w-2.5 h-2.5 rounded-full inline-block shrink-0" style={{ backgroundColor: b.color }} />
                {b.labelAr}
              </span>
              <span className="num-ltr text-[12px] font-extrabold text-[var(--ink-muted)] shrink-0">{b.pct}%</span>
            </div>
            <strong className="num-ltr text-[19px] font-extrabold text-[var(--ink)]">
              {b.amountEgp.toLocaleString('en-US')} EGP
            </strong>
          </div>
        ))}
      </div>
    </section>
  );
}
