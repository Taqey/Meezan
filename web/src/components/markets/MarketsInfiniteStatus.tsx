'use client';

import React from 'react';
import { FundsTableSkeletonRows, StocksTableSkeletonRows } from '@/components/markets/MarketsTableParts';

interface MarketsInfiniteStatusProps {
  tab: 'funds' | 'stocks';
  loading: boolean;
  loadingMore: boolean;
  loadMoreError: boolean;
  hasMore: boolean;
  displayedCount: number;
  sentinelRef: React.RefObject<HTMLDivElement | null>;
  onRetry: () => void;
}

export function MarketsInfiniteStatus({
  tab,
  loading,
  loadingMore,
  loadMoreError,
  hasMore,
  displayedCount,
  sentinelRef,
  onRetry,
}: MarketsInfiniteStatusProps) {
  return (
    <div className="mt-5 flex flex-col items-center gap-3">
      {loadingMore && (
        <div className="w-full rounded-2xl bg-[var(--surface)] border border-[var(--border)] overflow-hidden">
          <table className="w-full table-fixed sm:table-auto border-collapse">
            <tbody>
              {tab === 'funds' ? <FundsTableSkeletonRows rows={3} /> : <StocksTableSkeletonRows rows={3} />}
            </tbody>
          </table>
        </div>
      )}
      {loadMoreError && (
        <div className="flex items-center gap-3 px-4 py-2.5 rounded-xl bg-[var(--surface)] border border-[var(--border)] text-[13px]">
          <span className="text-[var(--ink-secondary)]">تعذر تحميل المزيد من النتائج.</span>
          <button
            type="button"
            onClick={onRetry}
            className="px-3 py-1 rounded-lg bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer border-0"
          >
            إعادة المحاولة
          </button>
        </div>
      )}
      {!loading && !loadingMore && !hasMore && displayedCount > 20 && (
        <span className="text-[12.5px] text-[var(--ink-muted)]">تم عرض جميع النتائج</span>
      )}
      <div ref={sentinelRef} className="h-2 w-full" aria-hidden="true" />
    </div>
  );
}
