'use client';

import React from 'react';
import { Spinner } from '@/components/ui/Spinner';

export interface MarketSkeletonProps {
  rows?: number;
  label?: string;
}

export function MarketSkeleton({ rows = 6, label = 'جاري تحميل بيانات السوق...' }: MarketSkeletonProps) {
  return (
    <div className="space-y-4" aria-busy="true" aria-live="polite">
      <div className="flex items-center gap-3 text-[15px] font-medium text-[#06150F]/70">
        <Spinner size={22} />
        <span>{label}</span>
      </div>
      <div className="divide-y divide-[#C4D3CB]/70 overflow-hidden rounded-[28px] border border-[#C4D3CB]/70 bg-white">
        {Array.from({ length: rows }).map((_, idx) => (
          <div
            key={idx}
            className="flex items-center justify-between gap-4 px-5 py-4"
          >
            <div className="flex items-center gap-3.5">
              <div className="h-10 w-10 shrink-0 animate-pulse rounded-full bg-[#EFF5F1]" />
              <div className="space-y-2">
                <div className="h-4 w-36 animate-pulse rounded-full bg-[#EFF5F1]" />
                <div className="h-3 w-20 animate-pulse rounded-full bg-[#EFF5F1]" />
              </div>
            </div>
            <div className="flex flex-col items-end gap-2">
              <div className="h-4 w-16 animate-pulse rounded-full bg-[#EFF5F1]" />
              <div className="h-3 w-12 animate-pulse rounded-full bg-[#EFF5F1]" />
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
