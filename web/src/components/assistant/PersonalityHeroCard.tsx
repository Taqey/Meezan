'use client';

import React from 'react';
import { HelpCircle, Shield, Sparkles, Wallet } from 'lucide-react';
import type { FinancialInput, FinancialPlanResult } from '@/lib/finance-engine';
import type { MetricKey } from '@/components/assistant/types';

interface PersonalityHeroCardProps {
  input: FinancialInput;
  plan: FinancialPlanResult;
  onExplain: (key: MetricKey) => void;
}

export function PersonalityHeroCard({ input, plan, onExplain }: PersonalityHeroCardProps) {
  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6 shadow-sm flex flex-col gap-4">
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div className="min-w-0">
          <span className="inline-flex items-center gap-1.5 text-[12px] font-bold text-[var(--accent)] mb-1">
            <Sparkles className="w-3.5 h-3.5" />
            <span>الفصل 1 · شخصيتك المالية وقوتك الاستثمارية</span>
          </span>
          <h1 className="text-xl sm:text-2xl font-extrabold m-0 text-[var(--ink)]">
            {plan.investorTypeAr}
          </h1>
          <div className="flex flex-wrap items-center gap-1.5 mt-2">
            <span className="px-2.5 py-0.5 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] text-[11.5px] font-bold inline-flex items-center gap-1">
              <Shield className="w-3 h-3" />
              {input.halalOnly ? 'متوافق مع الشريعة' : 'شامل كل الصناديق'}
            </span>
            <span className="px-2.5 py-0.5 rounded-full bg-[var(--surface-subtle)] text-[var(--ink-secondary)] text-[11.5px] font-bold">
              {plan.selectedRuleName}
            </span>
          </div>
        </div>

        <div className="flex flex-col items-end gap-1.5 shrink-0">
          <span className="num-ltr px-3 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] text-[14px] font-extrabold">
            درجة المخاطرة: {plan.sScore}/100
          </span>
          <button
            type="button"
            onClick={() => onExplain('risk_score')}
            className="inline-flex items-center gap-1 text-[12px] font-bold text-[var(--accent)] cursor-pointer hover:underline"
          >
            <HelpCircle className="w-3.5 h-3.5" />
            <span>كيف اتحسبت + المرجع؟</span>
          </button>
        </div>
      </div>

      {/* Story Rationale + Willingness vs Capacity Bars */}
      <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-3">
        <p className="text-[13.5px] text-[var(--ink-secondary)] m-0 leading-relaxed">
          <strong className="text-[var(--ink)]">القصة وراء تصنيفك: </strong>
          {plan.whyThisProfileAr}
        </p>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <div>
            <div className="flex items-center justify-between text-[12px] font-bold mb-1">
              <span className="text-[var(--ink-secondary)]">رغبتك النفسية (Stol)</span>
              <span className="num-ltr text-[var(--accent)]">{plan.stol}/100</span>
            </div>
            <div className="h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
              <div className="h-full bg-[var(--accent)] rounded-full" style={{ width: `${plan.stol}%` }} />
            </div>
          </div>
          <div>
            <div className="flex items-center justify-between text-[12px] font-bold mb-1">
              <span className="text-[var(--ink-secondary)]">قدرتك الموضوعية (Cap)</span>
              <span className="num-ltr text-[var(--good)]">{plan.cap}/100</span>
            </div>
            <div className="h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
              <div className="h-full bg-[var(--good)] rounded-full" style={{ width: `${plan.cap}%` }} />
            </div>
          </div>
        </div>
      </div>

      {/* Highlighted Monthly Investable Surplus */}
      <div className="p-4 rounded-2xl bg-[var(--accent-soft)]/50 border border-[var(--accent)]/30 flex flex-wrap items-center justify-between gap-3">
        <div className="flex items-center gap-2.5">
          <span className="w-10 h-10 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] grid place-items-center shrink-0">
            <Wallet className="w-5 h-5" />
          </span>
          <div>
            <span className="block text-[12px] font-bold text-[var(--ink-secondary)]">
              المبلغ الشهري المتاح للاستثمار حالياً
            </span>
            <strong className="num-ltr text-xl sm:text-2xl font-extrabold text-[var(--ink)]">
              {plan.monthlyInvestableEgp.toLocaleString('en-US')} EGP
            </strong>
          </div>
        </div>

        <button
          type="button"
          onClick={() => onExplain('monthly_investable')}
          className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl bg-[var(--surface)] border border-[var(--border-strong)] hover:border-[var(--accent)] text-[12px] font-bold text-[var(--accent)] cursor-pointer"
        >
          <HelpCircle className="w-3.5 h-3.5" />
          <span>كيف حسبنا المتاح شهرياً؟</span>
        </button>
      </div>
    </section>
  );
}
