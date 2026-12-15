'use client';

import React from 'react';
import Link from 'next/link';
import { AlertTriangle, Plus, Trash2 } from 'lucide-react';
import { StyledSelect } from '@/components/MarketControls';
import { SmartNumberPicker } from '@/components/SmartNumberPicker';
import type { BucketKey, computeRebalancePlan } from '@/lib/finance-engine';
import type { PortfolioHolding } from '@/components/assistant/types';

interface HoldingsRebalanceTabProps {
  isAuthenticated: boolean;
  holdings: PortfolioHolding[];
  newAssetBucket: BucketKey;
  newAssetName: string;
  newAssetValue: number;
  rebalance: ReturnType<typeof computeRebalancePlan>;
  onChangeBucket: (bucket: BucketKey) => void;
  onChangeName: (name: string) => void;
  onChangeValue: (val: number) => void;
  onAddHolding: (e: React.FormEvent) => void;
  onDeleteHolding: (id: number) => void;
}

export function HoldingsRebalanceTab({
  isAuthenticated,
  holdings,
  newAssetBucket,
  newAssetName,
  newAssetValue,
  rebalance,
  onChangeBucket,
  onChangeName,
  onChangeValue,
  onAddHolding,
  onDeleteHolding,
}: HoldingsRebalanceTabProps) {
  return (
    <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
      <div className="lg:col-span-5 rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
        <h2 className="text-lg font-extrabold mb-3">إضافة استثمار حالي</h2>
        {!isAuthenticated ? (
          <p className="text-[14px] text-[var(--ink-secondary)]">
            سجّل الدخول أولاً لحفظ استثماراتك الحالية ومتابعة إعادة التوازن تلقائياً من أي جهاز.{' '}
            <Link href="/register" className="font-bold text-[var(--accent)]">
              إنشاء حساب
            </Link>
          </p>
        ) : (
          <form onSubmit={onAddHolding} className="flex flex-col gap-3">
            <div>
              <label className="block text-[12.5px] font-bold mb-1">الفئة</label>
              <StyledSelect
                ariaLabel="اختيار الفئة"
                value={newAssetBucket}
                onChange={onChangeBucket}
                options={[
                  { value: 'core', label: 'صناديق أسهم رئيسية (مؤشرات)' },
                  { value: 'sat', label: 'نمو وقطاعات مختارة' },
                  { value: 'balanced', label: 'صناديق متوازنة (أسهم + دخل ثابت)' },
                  { value: 'fi', label: 'صناديق نقدية وعائد ثابت / شهادات' },
                  { value: 'capital_preservation', label: 'حفاظ على رأس المال' },
                  { value: 'gold', label: 'ذهب وتحوط تضخم' },
                ]}
              />
            </div>
            <div>
              <label className="block text-[12.5px] font-bold mb-1">اسم الأصل</label>
              <input
                required
                value={newAssetName}
                onChange={(e) => onChangeName(e.target.value)}
                placeholder="مثال: صندوق بلتون وفرة أو شهادة ادخار"
                className="w-full px-3 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[14px]"
              />
            </div>
            <SmartNumberPicker
              label="القيمة الحالية"
              value={newAssetValue}
              onChange={onChangeValue}
              min={0}
              max={1000000}
              step={5000}
              unit="ج.م"
              presets={[
                { label: '10k', value: 10000 },
                { label: '25k', value: 25000 },
                { label: '50k', value: 50000 },
                { label: '100k', value: 100000 },
                { label: '250k', value: 250000 },
              ]}
            />
            <button
              type="submit"
              className="mt-1 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14px] inline-flex items-center justify-center gap-1.5 cursor-pointer"
            >
              <Plus className="w-4 h-4" />
              <span>إضافة للمحفظة</span>
            </button>
          </form>
        )}

        {holdings.length > 0 && (
          <div className="mt-6 pt-5 border-t border-[var(--border)] flex flex-col gap-2">
            {holdings.map((h) => (
              <div key={h.id} className="flex items-center justify-between p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)]">
                <div>
                  <strong className="block text-[13.5px]">{h.assetName}</strong>
                  <span className="num-ltr text-[12.5px] text-[var(--accent)] font-bold">
                    {h.currentValueEgp.toLocaleString('en-US')} EGP
                  </span>
                </div>
                <button
                  type="button"
                  onClick={() => onDeleteHolding(h.id)}
                  className="text-[var(--bad)] p-1.5 cursor-pointer"
                  aria-label="حذف"
                >
                  <Trash2 className="w-4 h-4" />
                </button>
              </div>
            ))}
          </div>
        )}
      </div>

      <div className="lg:col-span-7 rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
        <h2 className="text-lg font-extrabold mb-2">تحليل إعادة التوازن الذكي</h2>
        {rebalance.hasDriftAlert && (
          <div className="mb-4 p-3.5 rounded-xl bg-[var(--warn-soft)] text-[var(--warn)] text-[13px] font-bold flex items-center gap-2">
            <AlertTriangle className="w-4 h-4 flex-shrink-0" />
            <span>تنبيه انحراف (±10%): محفظتك الحالية منحرفة عن خطة ميزان المستهدفة.</span>
          </div>
        )}
        <div className="flex flex-col gap-3">
          {rebalance.rows.map((r) => (
            <div key={r.bucket} className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
              <div className="flex flex-wrap justify-between items-center gap-2 mb-1.5">
                <strong className="text-[14.5px]">{r.labelAr}</strong>
                <span className="num-ltr text-[12.5px] font-bold">
                  فعلي {r.actualPct}% ← مستهدف {r.targetPct}%
                </span>
              </div>
              <div className="flex flex-wrap justify-between text-[13px] text-[var(--ink-secondary)]">
                <span>
                  الإضافة الجديدة المقترحة بدون بيع:{' '}
                  <strong className="num-ltr text-[var(--accent)]">
                    {r.suggestedNewContributionEgp.toLocaleString('en-US')} EGP
                  </strong>
                </span>
                <span className="num-ltr">
                  {r.deltaEgp >= 0 ? `عجز ${r.deltaEgp.toLocaleString('en-US')}` : `فائض ${Math.abs(r.deltaEgp).toLocaleString('en-US')}`} EGP
                </span>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
