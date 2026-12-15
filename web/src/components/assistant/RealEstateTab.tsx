'use client';

import React from 'react';
import { StepCalculatorFlow } from '@/components/StepCalculatorFlow';
import type { computeRealEstateComparison } from '@/lib/finance-engine';

export interface RealEstateState {
  price: number;
  down: number;
  mortgage: number;
  rent: number;
  years: number;
  appPct: number;
  invPct: number;
}

interface RealEstateTabProps {
  re: RealEstateState;
  reResult: ReturnType<typeof computeRealEstateComparison>;
  onChange: (next: RealEstateState) => void;
}

export function RealEstateTab({ re, reResult, onChange }: RealEstateTabProps) {
  return (
    <StepCalculatorFlow
      key="realestate"
      title="شراء شقة vs الإيجار"
      ctaLabel="قارن البديلين"
      steps={[
        {
          id: 're-price',
          question: 'كم سعر الشقة الإجمالي؟',
          value: re.price,
          onChange: (v) => onChange({ ...re, price: v }),
          min: 500000,
          max: 15000000,
          step: 100000,
          unit: 'ج.م',
          presets: [
            { label: '1.5 مليون', value: 1500000 },
            { label: '3.2 مليون', value: 3200000 },
            { label: '5 مليون', value: 5000000 },
            { label: '8 مليون', value: 8000000 },
          ],
        },
        {
          id: 're-down',
          question: 'كم قيمة المقدم المتاح؟',
          value: re.down,
          onChange: (v) => onChange({ ...re, down: v }),
          min: 100000,
          max: Math.max(re.price, 3000000),
          step: 50000,
          unit: 'ج.م',
          presets: [
            { label: '300,000', value: 300000 },
            { label: '640,000', value: 640000 },
            { label: '1 مليون', value: 1000000 },
            { label: '2 مليون', value: 2000000 },
          ],
        },
        {
          id: 're-mortgage',
          question: 'كم قسط التمليك الشهري؟',
          value: re.mortgage,
          onChange: (v) => onChange({ ...re, mortgage: v }),
          min: 5000,
          max: 150000,
          step: 1000,
          unit: 'ج.م',
          presets: [
            { label: '15,000', value: 15000 },
            { label: '32,000', value: 32000 },
            { label: '50,000', value: 50000 },
            { label: '80,000', value: 80000 },
          ],
        },
        {
          id: 're-rent',
          question: 'كم الإيجار الشهري لشقة مكافئة؟',
          value: re.rent,
          onChange: (v) => onChange({ ...re, rent: v }),
          min: 3000,
          max: 80000,
          step: 1000,
          unit: 'ج.م',
          presets: [
            { label: '8,000', value: 8000 },
            { label: '16,000', value: 16000 },
            { label: '25,000', value: 25000 },
            { label: '40,000', value: 40000 },
          ],
        },
        {
          id: 're-years',
          question: 'على مدار كم سنة تقارن القرارين؟',
          value: re.years,
          onChange: (v) => onChange({ ...re, years: v }),
          min: 3,
          max: 20,
          step: 1,
          unit: 'سنة',
          presets: [
            { label: '5 سنوات', value: 5 },
            { label: '8 سنوات', value: 8 },
            { label: '10 سنوات', value: 10 },
            { label: '15 سنة', value: 15 },
          ],
        },
      ]}
      renderResult={() => (
        <div className="flex flex-col gap-4">
          <div>
            <span className="text-[12px] font-bold text-[var(--accent)] block mb-1">النتيجة التحليلية</span>
            <h3 className="text-xl sm:text-2xl font-extrabold m-0">
              {reResult.winner === 'buy'
                ? 'الشراء والتمليك أنسب على هذه المدة'
                : 'الإيجار + استثمار الفارق أعلى عائداً'}
            </h3>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div
              className={`p-4 rounded-2xl border ${
                reResult.winner === 'buy'
                  ? 'bg-[var(--accent-soft)] border-[var(--accent)]'
                  : 'bg-[var(--bg)] border-[var(--border)]'
              }`}
            >
              <small className="block text-[12px] text-[var(--ink-muted)] mb-1">قيمة العقار التقديرية</small>
              <strong className="num-ltr text-xl font-extrabold whitespace-nowrap">
                {reResult.buyEquityEgp.toLocaleString('en-US')} EGP
              </strong>
            </div>
            <div
              className={`p-4 rounded-2xl border ${
                reResult.winner === 'rent'
                  ? 'bg-[var(--accent-soft)] border-[var(--accent)]'
                  : 'bg-[var(--bg)] border-[var(--border)]'
              }`}
            >
              <small className="block text-[12px] text-[var(--ink-muted)] mb-1">محفظة المستأجر المستثمرة</small>
              <strong className="num-ltr text-xl font-extrabold text-[var(--accent)] whitespace-nowrap">
                {reResult.rentPortfolioEgp.toLocaleString('en-US')} EGP
              </strong>
            </div>
          </div>
        </div>
      )}
    />
  );
}
