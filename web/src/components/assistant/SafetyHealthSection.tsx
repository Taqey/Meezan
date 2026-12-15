'use client';

import React from 'react';
import { AlertTriangle, HelpCircle, ShieldCheck } from 'lucide-react';
import type { FinancialPlanResult } from '@/lib/finance-engine';
import type { MetricKey } from '@/components/assistant/types';

interface SafetyHealthSectionProps {
  plan: FinancialPlanResult;
  onExplain: (key: MetricKey) => void;
}

export function SafetyHealthSection({ plan, onExplain }: SafetyHealthSectionProps) {
  const dtiBadge =
    plan.dtiStatus === 'green'
      ? { text: 'آمن (≤ 36%)', cls: 'bg-[var(--good-soft)] text-[var(--good)]' }
      : plan.dtiStatus === 'yellow'
        ? { text: 'حذر (36%–43%)', cls: 'bg-[var(--warn-soft)] text-[var(--warn)]' }
        : { text: 'ضغط مرتفع (> 43%)', cls: 'bg-[var(--bad-soft)] text-[var(--bad)]' };

  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6 flex flex-col gap-4">
      <div>
        <span className="inline-flex items-center gap-1.5 text-[12px] font-bold text-[var(--accent)] mb-1">
          <ShieldCheck className="w-3.5 h-3.5" />
          <span>الفصل 2 · شبكة الأمان والسيولة قبل المخاطرة</span>
        </span>
        <h2 className="text-lg sm:text-xl font-extrabold m-0">تقييم التزاماتك وصندوق الطوارئ</h2>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-3.5">
        {/* DTI Card */}
        <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col justify-between gap-2.5">
          <div className="flex items-center justify-between gap-2">
            <span className="text-[12.5px] font-bold text-[var(--ink-secondary)]">نسبة الأقساط للدخل (DTI)</span>
            <span className={`px-2.5 py-0.5 rounded-full text-[11px] font-bold ${dtiBadge.cls}`}>
              {dtiBadge.text}
            </span>
          </div>
          <strong className="num-ltr text-2xl font-extrabold text-[var(--ink)]">{plan.dtiPct}%</strong>
          <button
            type="button"
            onClick={() => onExplain('dti')}
            className="self-start inline-flex items-center gap-1 text-[12px] font-bold text-[var(--accent)] cursor-pointer hover:underline"
          >
            <HelpCircle className="w-3.5 h-3.5" />
            <span>كيف اتحسبت + المعيار العالمي؟</span>
          </button>
        </div>

        {/* Emergency Fund Card */}
        <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col justify-between gap-2.5">
          <div className="flex items-center justify-between gap-2">
            <span className="text-[12.5px] font-bold text-[var(--ink-secondary)]">
              صندوق الطوارئ ({plan.emergencyMonths} شهور أمان)
            </span>
            <span className="num-ltr text-[12px] font-extrabold text-[var(--accent)]">
              مغطى {plan.emergencyCoveragePct}%
            </span>
          </div>
          <div className="flex items-baseline justify-between gap-2">
            <strong className="num-ltr text-xl sm:text-2xl font-extrabold text-[var(--ink)]">
              فجوة {plan.emergencyGapEgp.toLocaleString('en-US')} EGP
            </strong>
            <span className="num-ltr text-[11.5px] text-[var(--ink-muted)]">
              الهدف: {plan.emergencyTargetEgp.toLocaleString('en-US')}
            </span>
          </div>
          <div className="h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
            <div
              className="h-full bg-[var(--good)] rounded-full"
              style={{ width: `${plan.emergencyCoveragePct}%` }}
            />
          </div>
          <button
            type="button"
            onClick={() => onExplain('emergency_fund')}
            className="self-start inline-flex items-center gap-1 text-[12px] font-bold text-[var(--accent)] cursor-pointer hover:underline"
          >
            <HelpCircle className="w-3.5 h-3.5" />
            <span>ليه {plan.emergencyMonths} شهور + كيف اتحسب؟</span>
          </button>
        </div>
      </div>

      {plan.deficitNoteAr && (
        <div className="p-3.5 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[13.5px] font-bold flex items-center gap-2">
          <AlertTriangle className="w-4 h-4 shrink-0" />
          <span>{plan.deficitNoteAr}</span>
        </div>
      )}

      {plan.debtDecisionText && (
        <div
          className={`p-3.5 rounded-xl text-[13.5px] font-bold flex items-center gap-2 ${
            plan.debtAlert ? 'bg-[var(--bad-soft)] text-[var(--bad)]' : 'bg-[var(--warn-soft)] text-[var(--warn)]'
          }`}
        >
          <AlertTriangle className="w-4 h-4 shrink-0" />
          <span>{plan.debtDecisionText}</span>
        </div>
      )}

      {plan.emergencyGapEgp > 0 && plan.emergencyPhases.length > 0 && (
        <div className="pt-2 border-t border-[var(--border)]">
          <h3 className="text-[14.5px] font-extrabold mb-3">خطة بناء صندوق الطوارئ التدريجية</h3>
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
            {plan.emergencyPhases.map((ph, idx) => (
              <div key={idx} className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                <div className="flex items-center justify-between gap-2 text-[12px] font-bold text-[var(--accent)] mb-1">
                  <span>المرحلة {idx + 1}</span>
                  <span className="num-ltr">{typeof ph.months === 'number' ? `${ph.months} شهر` : ph.months}</span>
                </div>
                <strong className="block text-[13.5px] mb-1">{ph.nameAr}</strong>
                <span className="num-ltr text-[12px] text-[var(--ink-secondary)]">
                  طوارئ: {ph.emAmountEgp.toLocaleString('en-US')} · استثمار: {ph.invAmountEgp.toLocaleString('en-US')} EGP
                </span>
              </div>
            ))}
          </div>
        </div>
      )}
    </section>
  );
}
