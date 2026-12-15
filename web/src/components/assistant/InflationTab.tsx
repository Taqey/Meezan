'use client';

import React from 'react';
import { StepCalculatorFlow } from '@/components/StepCalculatorFlow';
import type { computeInflationImpact } from '@/lib/finance-engine';

export interface InflationState {
  amount: number;
  infPct: number;
  years: number;
  retPct: number;
}

interface InflationTabProps {
  inf: InflationState;
  infResult: ReturnType<typeof computeInflationImpact>;
  platformInflationPct: number | null;
  onChange: (next: InflationState) => void;
}

export function InflationTab({ inf, infResult, platformInflationPct, onChange }: InflationTabProps) {
  return (
    <StepCalculatorFlow
      key="inflation"
      title="حاسبة الغلا والتضخم"
      badge={
        platformInflationPct != null ? (
          <span className="text-[11.5px] font-bold px-2.5 py-0.5 rounded-full bg-[var(--accent-soft)] text-[var(--accent)]">
            التضخم المعتمد: <span className="num-ltr">{platformInflationPct}%</span>
          </span>
        ) : undefined
      }
      ctaLabel="اختبر القوة الشرائية"
      steps={[
        {
          id: 'inf-amount',
          question: 'كم المبلغ المراد اختباره؟',
          value: inf.amount,
          onChange: (v) => onChange({ ...inf, amount: v }),
          min: 10000,
          max: 2000000,
          step: 10000,
          unit: 'ج.م',
          presets: [
            { label: '50,000', value: 50000 },
            { label: '100,000', value: 100000 },
            { label: '250,000', value: 250000 },
            { label: '500,000', value: 500000 },
            { label: '1 مليون', value: 1000000 },
          ],
        },
        {
          id: 'inf-pct',
          question: 'ما معدل التضخم السنوي المتوقع؟',
          subtitle: 'مضبوط تلقائياً على معدل التضخم المعتمد في ميزان.',
          value: inf.infPct,
          onChange: (v) => onChange({ ...inf, infPct: v }),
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
          id: 'inf-years',
          question: 'خلال كم سنة؟',
          value: inf.years,
          onChange: (v) => onChange({ ...inf, years: v }),
          min: 1,
          max: 20,
          step: 1,
          unit: 'سنة',
          presets: [
            { label: 'سنة واحدة', value: 1 },
            { label: '3 سنوات', value: 3 },
            { label: '5 سنوات', value: 5 },
            { label: '10 سنوات', value: 10 },
          ],
        },
        {
          id: 'inf-ret',
          question: 'كم العائد الاستثماري السنوي المستهدف لحماية المبلغ؟',
          value: inf.retPct,
          onChange: (v) => onChange({ ...inf, retPct: v }),
          min: 5,
          max: 45,
          step: 1,
          unit: '%',
          presets: [
            { label: '20%', value: 20 },
            { label: '26%', value: 26 },
            { label: '30%', value: 30 },
            { label: '35%', value: 35 },
          ],
        },
      ]}
      renderResult={() => (
        <div className="flex flex-col gap-3.5">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div className="p-4 rounded-2xl bg-[var(--bad-soft)]">
              <small className="block text-[12px] text-[var(--bad)] font-bold mb-1">القوة الشرائية للكاش الراكد</small>
              <strong className="num-ltr text-2xl font-extrabold text-[var(--bad)] whitespace-nowrap">
                {infResult.idlePurchasingPower.toLocaleString('en-US')} EGP
              </strong>
            </div>
            <div className="p-4 rounded-2xl bg-[var(--good-soft)]">
              <small className="block text-[12px] text-[var(--good)] font-bold mb-1">القيمة الحقيقية بعد الاستثمار</small>
              <strong className="num-ltr text-2xl font-extrabold text-[var(--good)] whitespace-nowrap">
                {infResult.investedReal.toLocaleString('en-US')} EGP
              </strong>
            </div>
          </div>
          <p className="text-[13px] text-[var(--ink-secondary)] m-0">
            ترك <span className="num-ltr font-bold">{inf.amount.toLocaleString('en-US')} EGP</span> بدون استثمار لمدة{' '}
            <span className="num-ltr font-bold">{inf.years}</span> سنوات يفقدها{' '}
            <span className="num-ltr font-bold text-[var(--bad)]">
              {Math.round((1 - infResult.idlePurchasingPower / Math.max(1, inf.amount)) * 100)}%
            </span>{' '}
            من قوتها الشرائية.
          </p>
        </div>
      )}
    />
  );
}
