'use client';

import React, { useMemo } from 'react';
import type { MapTileDto } from '@meezan/core/contracts/market/MapTileDto';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import { buildTreemapLayout, type TreemapCell } from '../lib/buildTreemapLayout';
import { formatSignedPct } from '../lib/formatMarketNumber';

export interface StocksTreemapProps {
  tiles: MapTileDto[];
  loading: boolean;
}

const TONE_BG: Record<TreemapCell['tone'], string> = {
  'strong-up': 'bg-[#06281E] text-white',
  up: 'bg-[#0A6B4C] text-white',
  flat: 'bg-[#EFF5F1] text-[#06150F] border border-[#C4D3CB]',
  down: 'bg-[#E85D4A] text-white',
  'strong-down': 'bg-[#C43423] text-white',
};

export function StocksTreemap({ tiles, loading }: StocksTreemapProps) {
  const cells = useMemo(() => buildTreemapLayout(tiles, 18), [tiles]);

  if (loading) {
    return (
      <div className="flex min-h-[280px] flex-col items-center justify-center gap-3 rounded-[28px] bg-[#EFF5F1] p-8">
        <Spinner size={28} />
        <p className="text-[15px] text-[#06150F]/70">جاري تجهيز خريطة القطاعات...</p>
      </div>
    );
  }

  if (cells.length === 0) {
    return (
      <div className="rounded-[28px] border border-[#C4D3CB] bg-[#EFF5F1] p-8 text-center text-[16px] text-[#06150F]/75">
        خريطة السوق غير متاحة حالياً. جرّب عرض القائمة.
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-2 text-[14px] text-[#06150F]/70">
        <span>الحجم حسب القيمة السوقية للقطاع، واللون حسب التغير اليومي</span>
        <div className="flex items-center gap-2">
          <span className="inline-block h-3 w-3 rounded-sm bg-[#06281E]" />
          <span>صعود</span>
          <span className="inline-block h-3 w-3 rounded-sm bg-[#EFF5F1] ring-1 ring-[#C4D3CB]" />
          <span>ثابت</span>
          <span className="inline-block h-3 w-3 rounded-sm bg-[#E85D4A]" />
          <span>هبوط</span>
        </div>
      </div>

      <div className="grid grid-cols-2 gap-2.5 sm:grid-cols-3 md:grid-cols-4">
        {cells.map((cell, idx) => {
          const spanClass =
            idx === 0
              ? 'col-span-2 row-span-2 min-h-[168px]'
              : idx < 3
                ? 'col-span-2 sm:col-span-1 min-h-[124px]'
                : 'min-h-[104px]';
          return (
            <div
              key={cell.key}
              className={`flex flex-col justify-between rounded-[22px] p-4 transition-transform duration-200 hover:-translate-y-0.5 ${spanClass} ${TONE_BG[cell.tone]}`}
            >
              <p className="font-heading text-[16px] font-semibold leading-snug">{cell.name}</p>
              <div className="mt-3 flex items-baseline justify-between gap-2">
                <Num className="text-[18px] font-semibold">
                  {cell.changePct !== undefined ? formatSignedPct(cell.changePct) : '—'}
                </Num>
                <Num className="text-[13px] opacity-80">{cell.weightPct}%</Num>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
