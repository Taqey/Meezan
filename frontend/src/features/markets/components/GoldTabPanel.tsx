'use client';

import React, { useMemo, useState } from 'react';
import type { GoldDto } from '@meezan/core/contracts/market/GoldDto';
import { Num } from '@/components/ui/Num';
import { formatPrice, formatSignedPct } from '../lib/formatMarketNumber';
import { MarketSkeleton } from './MarketSkeleton';

export interface GoldTabPanelProps {
  gold: GoldDto | null;
  loading: boolean;
}

export function GoldTabPanel({ gold, loading }: GoldTabPanelProps) {
  const [grams, setGrams] = useState('10');
  const [selectedKarat, setSelectedKarat] = useState<number>(21);

  const gold21 = useMemo(() => gold?.karats.find((k) => k.karat === 21), [gold]);

  const calcValue = useMemo(() => {
    const parsed = Number.parseFloat(grams);
    if (!gold || !Number.isFinite(parsed) || parsed <= 0) return null;
    const row = gold.karats.find((k) => k.karat === selectedKarat);
    if (!row) return null;
    const unitPrice = row.buy ?? row.sell;
    return parsed * unitPrice;
  }, [gold, grams, selectedKarat]);

  if (loading && !gold) {
    return <MarketSkeleton rows={6} label="جاري تحميل أسعار الذهب في مصر..." />;
  }

  if (!gold) {
    return (
      <div className="rounded-[28px] border border-[#C4D3CB] bg-[#EFF5F1] p-8 text-center text-[16px] text-[#06150F]/75">
        أسعار الذهب غير متاحة حالياً. حاول مرة أخرى لاحقاً.
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="rounded-[32px] bg-[#06281E] p-6 text-white sm:p-8">
        <div className="flex flex-col justify-between gap-6 md:flex-row md:items-end">
          <div className="space-y-2">
            <p className="text-[14px] font-semibold text-[#6EE7B7]">
              سعر الذهب في مصر — بدون مصنعية
            </p>
            <h3 className="font-heading text-[28px] font-semibold text-white sm:text-[34px]">
              عيار 21:{' '}
              <Num>{gold21 ? formatPrice(gold21.sell, 0) : '—'} ج.م</Num>
            </h3>
            <p className="text-[14px] text-[#B9D9CD]">
              تاريخ السعر: <Num>{gold.on}</Num> · المصدر: {gold.source}
            </p>
          </div>

          {gold.changePct !== undefined && (
            <div className="rounded-[20px] bg-white/10 px-5 py-3">
              <span className="block text-[13px] text-[#B9D9CD]">التغير عن آخر قراءة</span>
              <Num
                className={`font-heading text-[22px] font-semibold ${
                  gold.changePct >= 0 ? 'text-[#6EE7B7]' : 'text-[#FF8A7A]'
                }`}
              >
                {formatSignedPct(gold.changePct)}
              </Num>
            </div>
          )}
        </div>
      </div>

      <div className="grid gap-6 lg:grid-cols-3">
        <div className="overflow-hidden rounded-[28px] border border-[#C4D3CB]/80 bg-white lg:col-span-2">
          <div className="border-b border-[#C4D3CB]/60 px-6 py-4">
            <h3 className="font-heading text-[18px] font-semibold text-[#06150F]">
              جدول الأعيرة والجنيه الذهب
            </h3>
          </div>
          <div className="overflow-x-auto">
            <table className="w-full text-start text-[16px]">
              <thead>
                <tr className="border-b border-[#C4D3CB]/60 bg-[#EFF5F1]/70 text-[14px] text-[#06150F]/70">
                  <th className="px-6 py-3.5 text-start font-semibold">العيار</th>
                  <th className="px-6 py-3.5 text-end font-semibold">سعر البيع (المحل يبيع)</th>
                  <th className="px-6 py-3.5 text-end font-semibold">سعر الشراء (المحل يشتري)</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[#C4D3CB]/50">
                {gold.karats.map((k) => (
                  <tr key={k.karat} className="hover:bg-[#EFF5F1]/40">
                    <td className="px-6 py-4 font-heading font-semibold text-[#06150F]">
                      عيار <Num>{k.karat}</Num>
                    </td>
                    <td className="px-6 py-4 text-end font-semibold text-[#06150F]">
                      <Num>{formatPrice(k.sell, 0)} ج.م</Num>
                    </td>
                    <td className="px-6 py-4 text-end text-[#06150F]/75">
                      <Num>{k.buy !== undefined ? `${formatPrice(k.buy, 0)} ج.م` : '—'}</Num>
                    </td>
                  </tr>
                ))}
                <tr className="bg-[#EFF5F1]/50 font-semibold">
                  <td className="px-6 py-4 font-heading text-[#06281E]">
                    الجنيه الذهب (8 جرام 21)
                  </td>
                  <td className="px-6 py-4 text-end text-[#06281E]">
                    <Num>{formatPrice(gold.poundSell, 0)} ج.م</Num>
                  </td>
                  <td className="px-6 py-4 text-end text-[#06281E]/80">
                    <Num>
                      {gold.poundBuy !== undefined ? `${formatPrice(gold.poundBuy, 0)} ج.م` : '—'}
                    </Num>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <div className="flex flex-col justify-between rounded-[28px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-6">
          <div className="space-y-4">
            <h3 className="font-heading text-[18px] font-semibold text-[#06150F]">
              حاسبة قيمة ذهبك الآن
            </h3>
            <p className="text-[14px] text-[#06150F]/70">
              تحسب القيمة بسعر شراء المحل منك (بدون مصنعية).
            </p>

            <div className="space-y-3">
              <label className="block space-y-1.5">
                <span className="text-[14px] font-semibold text-[#06150F]">الوزن بالجرام</span>
                <input
                  type="number"
                  min="0"
                  step="0.5"
                  value={grams}
                  onChange={(e) => setGrams(e.target.value)}
                  className="min-h-[48px] w-full rounded-[16px] border border-[#C4D3CB] bg-white px-4 text-[16px] font-semibold text-[#06150F] focus:border-[#06281E] focus:outline-none"
                />
              </label>

              <label className="block space-y-1.5">
                <span className="text-[14px] font-semibold text-[#06150F]">العيار</span>
                <select
                  value={selectedKarat}
                  onChange={(e) => setSelectedKarat(Number(e.target.value))}
                  className="min-h-[48px] w-full rounded-[16px] border border-[#C4D3CB] bg-white px-4 text-[16px] font-semibold text-[#06150F] focus:border-[#06281E] focus:outline-none"
                >
                  {gold.karats.map((k) => (
                    <option key={k.karat} value={k.karat}>
                      عيار {k.karat}
                    </option>
                  ))}
                </select>
              </label>
            </div>
          </div>

          <div className="mt-6 rounded-[20px] bg-white p-4">
            <span className="block text-[13px] text-[#06150F]/60">القيمة التقديرية</span>
            <Num className="mt-1 block font-heading text-[26px] font-semibold text-[#06281E]">
              {calcValue !== null ? `${formatPrice(calcValue, 0)} ج.م` : '—'}
            </Num>
          </div>
        </div>
      </div>
    </div>
  );
}
