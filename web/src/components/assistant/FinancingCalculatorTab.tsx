'use client';

import React from 'react';
import { StepCalculatorFlow } from '@/components/StepCalculatorFlow';
import type { computeFinancingComparison } from '@/lib/finance-engine';

export interface FinancingState {
  cashPrice: number;
  downPayment: number;
  monthlyInstallment: number;
  months: number;
  altReturn: number;
}

interface FinancingCalculatorTabProps {
  fin: FinancingState;
  finResult: ReturnType<typeof computeFinancingComparison>;
  onChange: (next: FinancingState) => void;
}

export function FinancingCalculatorTab({ fin, finResult, onChange }: FinancingCalculatorTabProps) {
  return (
    <StepCalculatorFlow
      key="financing"
      title="حاسبة الكاش vs التقسيط"
      ctaLabel="احسب القرار الأنسب"
      steps={[
        {
          id: 'fin-cash',
          question: 'كم سعر الشراء كاش؟',
          subtitle: 'إجمالي سعر السلعة أو الجهاز عند الدفع الفوري.',
          value: fin.cashPrice,
          onChange: (v) => onChange({ ...fin, cashPrice: v }),
          min: 10000,
          max: 1000000,
          step: 5000,
          unit: 'ج.م',
          presets: [
            { label: '50,000', value: 50000 },
            { label: '120,000', value: 120000 },
            { label: '250,000', value: 250000 },
            { label: '500,000', value: 500000 },
          ],
        },
        {
          id: 'fin-down',
          question: 'كم قيمة المقدم المطلوب؟',
          subtitle: 'المبلغ المدفوع عند التعاقد (0 إذا كان تقسيط بدون مقدم).',
          value: fin.downPayment,
          onChange: (v) => onChange({ ...fin, downPayment: v }),
          min: 0,
          max: Math.max(fin.cashPrice, 500000),
          step: 2500,
          unit: 'ج.م',
          presets: [
            { label: 'بدون مقدم (0)', value: 0 },
            { label: '20,000', value: 20000 },
            { label: '50,000', value: 50000 },
            { label: '100,000', value: 100000 },
          ],
        },
        {
          id: 'fin-inst',
          question: 'كم القسط الشهري؟',
          value: fin.monthlyInstallment,
          onChange: (v) => onChange({ ...fin, monthlyInstallment: v }),
          min: 500,
          max: 60000,
          step: 500,
          unit: 'ج.م',
          presets: [
            { label: '3,000', value: 3000 },
            { label: '5,000', value: 5000 },
            { label: '8,500', value: 8500 },
            { label: '15,000', value: 15000 },
          ],
        },
        {
          id: 'fin-months',
          question: 'كم عدد شهور التقسيط؟',
          value: fin.months,
          onChange: (v) => onChange({ ...fin, months: v }),
          min: 3,
          max: 60,
          step: 3,
          unit: 'شهر',
          presets: [
            { label: '6 شهور', value: 6 },
            { label: '12 شهر', value: 12 },
            { label: '24 شهر', value: 24 },
            { label: '36 شهر', value: 36 },
            { label: '48 شهر', value: 48 },
          ],
        },
        {
          id: 'fin-alt',
          question: 'كم العائد البديل المتوقع لاستثمار الكاش سنوياً؟',
          subtitle: 'مثل عائد الصناديق النقدية أو الدخل الثابت المتاح حالياً.',
          value: fin.altReturn,
          onChange: (v) => onChange({ ...fin, altReturn: v }),
          min: 5,
          max: 45,
          step: 1,
          unit: '%',
          presets: [
            { label: '18%', value: 18 },
            { label: '21%', value: 21 },
            { label: '23%', value: 23 },
            { label: '27%', value: 27 },
          ],
        },
      ]}
      renderResult={() => (
        <div className="flex flex-col gap-4">
          <div>
            <span className="text-[12px] font-bold text-[var(--accent)] block mb-1">الخلاصة المالية</span>
            <h3 className="text-xl sm:text-2xl font-extrabold m-0">{finResult.recommendationAr}</h3>
          </div>

          <div
            className={`p-3.5 rounded-2xl text-[13.5px] font-bold ${
              finResult.dtiSafe ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--bad-soft)] text-[var(--bad)]'
            }`}
          >
            نسبة الأقساط بعد القسط الجديد: <span className="num-ltr">{finResult.newDtiPct}%</span> (
            {finResult.dtiSafe ? 'في النطاق الآمن ≤ 35%' : 'يتجاوز حد الأمان 35%'})
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
              <small className="block text-[12px] text-[var(--ink-muted)] mb-1">إجمالي مدفوع التقسيط</small>
              <strong className="num-ltr text-xl font-extrabold whitespace-nowrap">
                {finResult.totalInstallmentPaid.toLocaleString('en-US')} EGP
              </strong>
            </div>
            <div className="p-4 rounded-2xl bg-[var(--accent-soft)] border border-[var(--accent)]">
              <small className="block text-[12px] text-[var(--accent)] font-bold mb-1">صافي ميزة الفرصة البديلة</small>
              <strong className="num-ltr text-xl font-extrabold text-[var(--ink)] whitespace-nowrap">
                {finResult.netOpportunityAdvantage.toLocaleString('en-US')} EGP
              </strong>
            </div>
          </div>
        </div>
      )}
    />
  );
}
