'use client';

import React from 'react';
import type { GoldDto } from '@meezan/core/contracts/market/GoldDto';
import type { IndexRowDto } from '@meezan/core/contracts/market/IndexRowDto';
import { Num } from '@/components/ui/Num';
import { formatIndexLabel } from '../lib/formatIndexLabel';
import { formatPrice, formatSignedPct, getChangeTone } from '../lib/formatMarketNumber';

export interface IndicesStripProps {
  indices: IndexRowDto[];
  gold: GoldDto | null;
  loading: boolean;
  onSelectIndices?: () => void;
  onSelectGold?: () => void;
}

const STRIP_CODES = new Set(['EGX30', 'EGX33', 'EGX70', 'EGX100']);

export function IndicesStrip({
  indices,
  gold,
  loading,
  onSelectIndices,
  onSelectGold,
}: IndicesStripProps) {
  const featured = indices.filter((idx) =>
    STRIP_CODES.has(idx.code.replace(/\s+/g, '').toUpperCase().replace(/SHARIAH|EWI/g, ''))
  );
  const items = featured.length > 0 ? featured.slice(0, 4) : indices.slice(0, 4);
  const gold21 = gold?.karats.find((k) => k.karat === 21);

  if (loading && items.length === 0) {
    return (
      <div className="flex gap-3 overflow-x-auto pb-1" aria-busy="true">
        {Array.from({ length: 5 }).map((_, i) => (
          <div
            key={i}
            className="h-[88px] min-w-[168px] flex-1 animate-pulse rounded-[22px] bg-[#EFF5F1]"
          />
        ))}
      </div>
    );
  }

  return (
    <div
      className="flex gap-3 overflow-x-auto pb-1"
      role="region"
      aria-label="ملخص المؤشرات والذهب"
    >
      {items.map((idx) => {
        const tone = getChangeTone(idx.changePct);
        const pctColor =
          tone === 'positive'
            ? 'text-[#0A6B4C]'
            : tone === 'negative'
              ? 'text-[#D93829]'
              : 'text-[#06150F]/60';
        return (
          <button
            key={idx.code}
            type="button"
            onClick={onSelectIndices}
            className="flex min-h-[88px] min-w-[164px] flex-1 flex-col justify-between rounded-[22px] border border-[#C4D3CB]/80 bg-[#EFF5F1] px-4 py-3.5 text-start transition-colors hover:border-[#06281E]/40 hover:bg-[#E5F0E9]"
          >
            <span className="font-heading text-[14px] font-semibold text-[#06150F]/75">
              {formatIndexLabel(idx.code, idx.name)}
            </span>
            <div className="flex items-baseline justify-between gap-2">
              <Num className="font-heading text-[20px] font-semibold text-[#06150F]">
                {formatPrice(idx.value, idx.value && idx.value > 1000 ? 0 : 2)}
              </Num>
              {idx.changePct !== undefined && (
                <Num className={`text-[14px] font-semibold ${pctColor}`}>
                  {formatSignedPct(idx.changePct)}
                </Num>
              )}
            </div>
          </button>
        );
      })}

      {gold21 && (
        <button
          type="button"
          onClick={onSelectGold}
          className="flex min-h-[88px] min-w-[176px] flex-1 flex-col justify-between rounded-[22px] border border-[#06281E]/15 bg-[#06281E] px-4 py-3.5 text-start text-white transition-opacity hover:opacity-95"
        >
          <span className="font-heading text-[14px] font-semibold text-[#A7D7C5]">
            الدهب عيار 21
          </span>
          <div className="flex items-baseline justify-between gap-2">
            <Num className="font-heading text-[20px] font-semibold text-white">
              {formatPrice(gold21.sell, 0)} ج.م
            </Num>
            {gold?.changePct !== undefined && (
              <Num
                className={`text-[14px] font-semibold ${
                  gold.changePct >= 0 ? 'text-[#6EE7B7]' : 'text-[#FF8A7A]'
                }`}
              >
                {formatSignedPct(gold.changePct)}
              </Num>
            )}
          </div>
        </button>
      )}
    </div>
  );
}
