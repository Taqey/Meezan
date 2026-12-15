'use client';

import React from 'react';
import { HelpCircle, PieChart } from 'lucide-react';
import type { FinancialInput, FinancialPlanResult } from '@/lib/finance-engine';
import type { MetricKey } from '@/components/assistant/types';
import { AllocationDonutChart } from '@/components/assistant/AllocationDonutChart';
import { ReturnVsInflationChart } from '@/components/assistant/ReturnVsInflationChart';

interface AllocationStorySectionProps {
  input: FinancialInput;
  plan: FinancialPlanResult;
  inflationPct: number;
  onToggleSimplified: (simplified: boolean) => void;
  onExplain: (key: MetricKey) => void;
}

export function AllocationStorySection({
  input,
  plan,
  inflationPct,
  onToggleSimplified,
  onExplain,
}: AllocationStorySectionProps) {
  const hasGold = plan.buckets.some((b) => b.key === 'gold');

  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6 flex flex-col gap-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <span className="inline-flex items-center gap-1.5 text-[12px] font-extrabold text-[var(--accent)] mb-0.5">
            <PieChart className="w-4 h-4" />
            <span>3 · توزيع المحفظة والعائد المتوقع</span>
          </span>
          <h2 className="text-lg sm:text-xl font-extrabold m-0">{plan.selectedRuleName}</h2>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          {plan.canUseSimplifiedBalanced && (
            <div className="inline-flex rounded-xl bg-[var(--surface-subtle)] p-1 gap-1 shrink-0">
              <button
                type="button"
                onClick={() => onToggleSimplified(false)}
                className={`px-2.5 py-1 rounded-lg text-[11.5px] font-bold cursor-pointer transition-colors ${
                  !input.simplifiedBalancedMode
                    ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                    : 'text-[var(--ink-secondary)]'
                }`}
              >
                مفصّلة
              </button>
              <button
                type="button"
                onClick={() => onToggleSimplified(true)}
                className={`px-2.5 py-1 rounded-lg text-[11.5px] font-bold cursor-pointer transition-colors ${
                  input.simplifiedBalancedMode
                    ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                    : 'text-[var(--ink-secondary)]'
                }`}
              >
                مبسّطة
              </button>
            </div>
          )}

          <button
            type="button"
            onClick={() => onExplain('allocation_rule')}
            className="inline-flex items-center gap-1 px-2.5 py-1.5 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] text-[11.5px] font-bold cursor-pointer"
          >
            <HelpCircle className="w-3.5 h-3.5" />
            <span>القاعدة؟</span>
          </button>

          {hasGold && (
            <button
              type="button"
              onClick={() => onExplain('gold_hedge')}
              className="inline-flex items-center gap-1 px-2.5 py-1.5 rounded-xl bg-[var(--surface-subtle)] text-[var(--ink)] text-[11.5px] font-bold cursor-pointer hover:text-[var(--accent)]"
            >
              <HelpCircle className="w-3.5 h-3.5" />
              <span>الذهب؟</span>
            </button>
          )}
        </div>
      </div>

      {/* Visual Donut + 5-Year Return vs Inflation */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-4">
        <div className="lg:col-span-7">
          <AllocationDonutChart
            buckets={plan.buckets}
            monthlyInvestableEgp={plan.monthlyInvestableEgp}
          />
        </div>
        <div className="lg:col-span-5">
          <ReturnVsInflationChart
            nominalPct={plan.expectedReturnNominal}
            realPct={plan.expectedReturnReal}
            inflationPct={inflationPct}
            onExplain={onExplain}
          />
        </div>
      </div>
    </section>
  );
}
