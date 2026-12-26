'use client';

import React from 'react';
import type { IndexRowDto } from '@meezan/core/contracts/market/IndexRowDto';
import { Num } from '@/components/ui/Num';
import { formatIndexLabel } from '../lib/formatIndexLabel';
import { formatPrice, formatSignedPct, getChangeTone } from '../lib/formatMarketNumber';
import { MarketSkeleton } from './MarketSkeleton';

export interface IndicesTabPanelProps {
  indices: IndexRowDto[];
  loading: boolean;
  error: string | null;
  retry: () => void;
}

export function IndicesTabPanel({ indices, loading, error, retry }: IndicesTabPanelProps) {
  if (loading && indices.length === 0) {
    return <MarketSkeleton rows={5} label="جاري تحميل مؤشرات البورصة المصرية..." />;
  }

  if (error && indices.length === 0) {
    return (
      <div className="rounded-[28px] border border-[#FF5B47]/40 bg-[#FFF5F4] p-6 text-center">
        <p className="text-[16px] font-medium text-[#06150F]">{error}</p>
        <button
          type="button"
          onClick={retry}
          className="mt-4 inline-flex min-h-[44px] items-center justify-center rounded-full bg-[#06281E] px-6 text-[15px] font-semibold text-white"
        >
          إعادة المحاولة
        </button>
      </div>
    );
  }

  return (
    <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
      {indices.map((idx) => {
        const tone = getChangeTone(idx.changePct);
        const badgeStyle =
          tone === 'positive'
            ? 'bg-[#E6F7F0] text-[#0A6B4C]'
            : tone === 'negative'
              ? 'bg-[#FFEBE8] text-[#D93829]'
              : 'bg-[#EFF5F1] text-[#06150F]/65';
        return (
          <article
            key={idx.code}
            className="flex flex-col justify-between rounded-[28px] border border-[#C4D3CB]/80 bg-white p-6"
          >
            <div className="flex items-start justify-between gap-3">
              <div>
                <h3 className="font-heading text-[22px] font-semibold text-[#06150F]">
                  {formatIndexLabel(idx.code, idx.name)}
                </h3>
                <p className="mt-1 text-[14px] text-[#06150F]/60">
                  <Num className="font-semibold text-[#06150F]">{idx.stocks}</Num> شركة مدرجة
                </p>
              </div>
              {idx.changePct !== undefined && (
                <span className={`rounded-full px-3 py-1 text-[14px] font-semibold ${badgeStyle}`}>
                  <Num>{formatSignedPct(idx.changePct)}</Num>
                </span>
              )}
            </div>

            <div className="mt-6 flex items-baseline justify-between border-t border-[#C4D3CB]/60 pt-4">
              <span className="text-[14px] text-[#06150F]/60">آخر قراءة</span>
              <Num className="font-heading text-[26px] font-semibold text-[#06150F]">
                {formatPrice(idx.value, 2)}
              </Num>
            </div>
          </article>
        );
      })}
    </div>
  );
}
