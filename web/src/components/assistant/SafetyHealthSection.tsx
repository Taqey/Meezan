'use client';

import React from 'react';
import { AlertTriangle, ShieldCheck } from 'lucide-react';
import type { FinancialPlanResult } from '@/lib/finance-engine';
import type { MetricKey } from '@/components/assistant/types';
import { SafetyGaugesChart } from '@/components/assistant/SafetyGaugesChart';

interface SafetyHealthSectionProps {
  plan: FinancialPlanResult;
  onExplain: (key: MetricKey) => void;
}

export function SafetyHealthSection({ plan, onExplain }: SafetyHealthSectionProps) {
  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6 flex flex-col gap-4">
      <div className="flex items-center justify-between gap-2">
        <span className="inline-flex items-center gap-1.5 text-[12px] font-extrabold text-[var(--accent)]">
          <ShieldCheck className="w-4 h-4" />
          <span>2 · مؤشرات الأمان قبل المخاطرة</span>
        </span>
        <span className="num-ltr text-[12px] font-bold text-[var(--ink-muted)]">
          معدل الادخار: {plan.savingsRatePct}%
        </span>
      </div>

      <SafetyGaugesChart plan={plan} onExplain={onExplain} />

      {plan.deficitNoteAr && (
        <div className="p-3.5 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[13px] font-bold flex items-center gap-2">
          <AlertTriangle className="w-4 h-4 shrink-0" />
          <span>{plan.deficitNoteAr}</span>
        </div>
      )}

      {plan.debtDecisionText && (
        <div
          className={`p-3.5 rounded-xl text-[13px] font-bold flex items-center gap-2 ${
            plan.debtAlert ? 'bg-[var(--bad-soft)] text-[var(--bad)]' : 'bg-[var(--warn-soft)] text-[var(--warn)]'
          }`}
        >
          <AlertTriangle className="w-4 h-4 shrink-0" />
          <span>{plan.debtDecisionText}</span>
        </div>
      )}

      {plan.emergencyGapEgp > 0 && plan.emergencyPhases.length > 0 && (
        <div className="pt-2 border-t border-[var(--border)]">
          <span className="block text-[12.5px] font-extrabold text-[var(--ink)] mb-2.5">
            مسار إغلاق فجوة الطوارئ تدريجياً
          </span>
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-2.5">
            {plan.emergencyPhases.map((ph, idx) => (
              <div key={idx} className="p-3 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-1">
                <div className="flex items-center justify-between text-[11.5px] font-extrabold text-[var(--accent)]">
                  <span>مرحلة {idx + 1}</span>
                  <span className="num-ltr">{typeof ph.months === 'number' ? `${ph.months} ش` : ph.months}</span>
                </div>
                <strong className="text-[12.5px] text-[var(--ink)] leading-snug">{ph.nameAr}</strong>
                <span className="num-ltr text-[11.5px] text-[var(--ink-muted)]">
                  طوارئ {ph.emPct}% · استثمار {ph.invPct}%
                </span>
              </div>
            ))}
          </div>
        </div>
      )}
    </section>
  );
}
