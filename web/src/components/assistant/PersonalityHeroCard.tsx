'use client';

import React from 'react';
import { HelpCircle, Shield, Sparkles } from 'lucide-react';
import type { FinancialInput, FinancialPlanResult } from '@/lib/finance-engine';
import type { MetricKey } from '@/components/assistant/types';
import { RiskGaugeChart } from '@/components/assistant/RiskGaugeChart';
import { CashflowStoryChart } from '@/components/assistant/CashflowStoryChart';

interface PersonalityHeroCardProps {
  input: FinancialInput;
  plan: FinancialPlanResult;
  onExplain: (key: MetricKey) => void;
}

export function PersonalityHeroCard({ input, plan, onExplain }: PersonalityHeroCardProps) {
  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6 shadow-sm flex flex-col gap-5">
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-5 items-center">
        {/* Hero Metric + 1-line Story */}
        <div className="lg:col-span-7 flex flex-col gap-3 min-w-0">
          <div className="flex flex-wrap items-center gap-2">
            <span className="inline-flex items-center gap-1 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] text-[11.5px] font-extrabold">
              <Sparkles className="w-3.5 h-3.5" />
              <span>1 · شخصيتك وقرارك المالي</span>
            </span>
            <span className="inline-flex items-center gap-1 px-2.5 py-1 rounded-full bg-[var(--surface-subtle)] text-[var(--ink-secondary)] text-[11.5px] font-bold">
              <Shield className="w-3 h-3 text-[var(--accent)]" />
              {input.halalOnly ? 'متوافق مع الشريعة' : 'كافة الصناديق'}
            </span>
          </div>

          <div>
            <span className="block text-[12.5px] font-bold text-[var(--ink-muted)]">
              المتاح للاستثمار شهرياً ({plan.investorTypeAr})
            </span>
            <div className="flex flex-wrap items-baseline gap-2 mt-1">
              <strong className="num-ltr text-3xl sm:text-4xl font-extrabold text-[var(--ink)] tracking-tight">
                {plan.monthlyInvestableEgp.toLocaleString('en-US')}
              </strong>
              <span className="num-ltr text-lg font-extrabold text-[var(--accent)]">EGP / شهر</span>
            </div>
          </div>

          <p className="text-[13px] text-[var(--ink-secondary)] m-0 leading-relaxed">
            {plan.whyThisProfileAr}
          </p>

          <div className="flex flex-wrap items-center gap-2 pt-1">
            <button
              type="button"
              onClick={() => onExplain('monthly_investable')}
              className="inline-flex items-center gap-1 px-3 py-1.5 rounded-xl bg-[var(--bg)] border border-[var(--border)] hover:border-[var(--accent)] text-[12px] font-bold text-[var(--accent)] cursor-pointer"
            >
              <HelpCircle className="w-3.5 h-3.5" />
              <span>كيف اتحسب المتاح؟</span>
            </button>
            <button
              type="button"
              onClick={() => onExplain('risk_score')}
              className="inline-flex items-center gap-1 px-3 py-1.5 rounded-xl bg-[var(--bg)] border border-[var(--border)] hover:border-[var(--accent)] text-[12px] font-bold text-[var(--ink-secondary)] hover:text-[var(--accent)] cursor-pointer"
            >
              <HelpCircle className="w-3.5 h-3.5" />
              <span>ليه {plan.sScore}/100؟</span>
            </button>
          </div>
        </div>

        {/* Visual Risk Gauge */}
        <div className="lg:col-span-5">
          <RiskGaugeChart
            sScore={plan.sScore}
            stol={plan.stol}
            cap={plan.cap}
            profileKey={plan.profileKey}
          />
        </div>
      </div>

      {/* Visual Cashflow Bar */}
      <CashflowStoryChart input={input} plan={plan} />
    </section>
  );
}
