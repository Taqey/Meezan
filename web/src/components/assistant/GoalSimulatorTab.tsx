'use client';

import React from 'react';
import { StepCalculatorFlow } from '@/components/StepCalculatorFlow';
import type { computeGoalPlan } from '@/lib/finance-engine';

export interface GoalState {
  target: number;
  years: number;
  retPct: number;
  infPct: number;
}

interface GoalSimulatorTabProps {
  goal: GoalState;
  goalResult: ReturnType<typeof computeGoalPlan>;
  platformInflationPct: number | null;
  onChange: (next: GoalState) => void;
}

export function GoalSimulatorTab({ goal, goalResult, platformInflationPct, onChange }: GoalSimulatorTabProps) {
  return (
    <StepCalculatorFlow
      key="goal"
      title="محاكي الأهداف المالية"
      badge={
        platformInflationPct != null ? (
          <span className="text-[11.5px] font-bold px-2.5 py-0.5 rounded-full bg-[var(--accent-soft)] text-[var(--accent)]">
            التضخم المعتمد: <span className="num-ltr">{platformInflationPct}%</span>
          </span>
        ) : undefined
      }
      ctaLabel="احسب خطة الهدف"
      steps={[
        {
          id: 'goal-target',
          question: 'كم قيمة هدفك بأسعار اليوم؟',
          subtitle: 'مثل شراء سيارة، شقة، أو تكلفة تعليم أو مشروع.',
          value: goal.target,
          onChange: (v) => onChange({ ...goal, target: v }),
          min: 50000,
          max: 5000000,
          step: 25000,
          unit: 'ج.م',
          presets: [
            { label: '150,000', value: 150000 },
            { label: '300,000', value: 300000 },
            { label: '500,000', value: 500000 },
            { label: '1 مليون', value: 1000000 },
            { label: '2 مليون', value: 2000000 },
          ],
        },
        {
          id: 'goal-years',
          question: 'خلال كم سنة تريد تحقيق هذا الهدف؟',
          value: goal.years,
          onChange: (v) => onChange({ ...goal, years: v }),
          min: 1,
          max: 15,
          step: 1,
          unit: 'سنة',
          presets: [
            { label: 'سنة واحدة', value: 1 },
            { label: '3 سنوات', value: 3 },
            { label: '5 سنوات', value: 5 },
            { label: '7 سنوات', value: 7 },
            { label: '10 سنوات', value: 10 },
          ],
        },
        {
          id: 'goal-inf',
          question: 'ما التضخم السنوي المتوقع خلال هذه المدة؟',
          value: goal.infPct,
          onChange: (v) => onChange({ ...goal, infPct: v }),
          min: 5,
          max: 40,
          step: 0.5,
          unit: '%',
          presets: [
            { label: `${platformInflationPct ?? 13.9}% (المعتمد)`, value: platformInflationPct ?? 13.9 },
            { label: '15%', value: 15 },
            { label: '20%', value: 20 },
            { label: '25%', value: 25 },
          ],
        },
        {
          id: 'goal-ret',
          question: 'ما العائد السنوي المتوقع لمحفظتك الاستثمارية؟',
          value: goal.retPct,
          onChange: (v) => onChange({ ...goal, retPct: v }),
          min: 5,
          max: 45,
          step: 1,
          unit: '%',
          presets: [
            { label: '20%', value: 20 },
            { label: '24%', value: 24 },
            { label: '28%', value: 28 },
            { label: '32%', value: 32 },
          ],
        },
      ]}
      renderResult={() => (
        <div className="flex flex-col gap-4">
          <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
            <span className="text-[12.5px] font-bold text-[var(--ink-muted)] block mb-1">
              تكلفة الهدف المعدّلة بالتضخم بعد {goal.years} سنوات
            </span>
            <div className="num-ltr text-2xl font-extrabold text-[var(--ink)]">
              {goalResult.inflationAdjustedTarget.toLocaleString('en-US')} EGP
            </div>
          </div>
          <div className="p-5 rounded-2xl bg-[var(--accent-soft)] border border-[var(--accent)]">
            <span className="block text-[13px] font-bold text-[var(--accent)] mb-1">
              الاستثمار الشهري المطلوب للوصول لهدفك
            </span>
            <div className="flex flex-wrap items-baseline gap-1.5">
              <strong className="num-ltr text-2xl sm:text-3xl font-extrabold text-[var(--ink)]">
                {goalResult.requiredMonthly.toLocaleString('en-US')} EGP
              </strong>
              <span className="text-[14px] font-bold text-[var(--ink-secondary)] whitespace-nowrap">/ شهر</span>
            </div>
          </div>
        </div>
      )}
    />
  );
}
