'use client';

import React from 'react';
import Link from 'next/link';
import type { StockSort } from '@meezan/core/contracts/market/StockSort';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import type { StocksListState } from '../hooks/useStocksList';
import { formatPrice, formatSignedPct, getChangeTone } from '../lib/formatMarketNumber';
import { AssetAvatar } from './AssetAvatar';
import { MarketSkeleton } from './MarketSkeleton';
import { StocksTreemap } from './StocksTreemap';

export interface StocksTabPanelProps {
  state: StocksListState;
}

const SORT_OPTIONS: { value: StockSort; label: string }[] = [
  { value: 'name', label: 'الاسم' },
  { value: 'rise', label: 'الأكثر صعوداً' },
  { value: 'fall', label: 'الأكثر هبوطاً' },
  { value: 'size', label: 'القيمة السوقية' },
  { value: 'fairValue', label: 'فجوة القيمة العادلة' },
  { value: 'pe', label: 'مضاعف الربحية P/E' },
];

export function StocksTabPanel({ state }: StocksTabPanelProps) {
  const {
    items,
    totalItems,
    hasMore,
    loading,
    loadingMore,
    error,
    shariahOnly,
    setShariahOnly,
    sort,
    setSort,
    viewMode,
    setViewMode,
    mapTiles,
    mapLoading,
    loadMore,
    retry,
  } = state;

  return (
    <div className="space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex flex-wrap items-center gap-2.5">
          <button
            type="button"
            role="switch"
            aria-checked={shariahOnly}
            onClick={() => setShariahOnly(!shariahOnly)}
            className={`inline-flex min-h-[44px] items-center gap-2 rounded-full border px-4 text-[14px] font-semibold transition-colors ${
              shariahOnly
                ? 'border-[#06281E] bg-[#06281E] text-white'
                : 'border-[#C4D3CB] bg-[#EFF5F1] text-[#06150F] hover:border-[#06281E]/40'
            }`}
          >
            <span
              aria-hidden="true"
              className={`h-2.5 w-2.5 rounded-full ${
                shariahOnly ? 'bg-[#10B981]' : 'bg-[#06150F]/30'
              }`}
            />
            <span>متوافق شرعياً فقط</span>
          </button>

          <label className="inline-flex items-center gap-2">
            <span className="sr-only">ترتيب الأسهم</span>
            <select
              value={sort}
              onChange={(e) => setSort(e.target.value as StockSort)}
              className="min-h-[44px] rounded-full border border-[#C4D3CB] bg-white px-4 text-[14px] font-semibold text-[#06150F] focus:border-[#06281E] focus:outline-none"
            >
              {SORT_OPTIONS.map((opt) => (
                <option key={opt.value} value={opt.value}>
                  الترتيب: {opt.label}
                </option>
              ))}
            </select>
          </label>
        </div>

        <div
          className="inline-flex rounded-full border border-[#C4D3CB] bg-[#EFF5F1] p-1"
          role="group"
          aria-label="طريقة عرض الأسهم"
        >
          <button
            type="button"
            onClick={() => setViewMode('list')}
            aria-pressed={viewMode === 'list'}
            className={`min-h-[38px] rounded-full px-4 text-[14px] font-semibold transition-colors ${
              viewMode === 'list'
                ? 'bg-[#06281E] text-white'
                : 'text-[#06150F]/75 hover:text-[#06150F]'
            }`}
          >
            قائمة
          </button>
          <button
            type="button"
            onClick={() => setViewMode('treemap')}
            aria-pressed={viewMode === 'treemap'}
            className={`min-h-[38px] rounded-full px-4 text-[14px] font-semibold transition-colors ${
              viewMode === 'treemap'
                ? 'bg-[#06281E] text-white'
                : 'text-[#06150F]/75 hover:text-[#06150F]'
            }`}
          >
            خريطة السوق
          </button>
        </div>
      </div>

      {viewMode === 'treemap' ? (
        <StocksTreemap tiles={mapTiles} loading={mapLoading} />
      ) : loading ? (
        <MarketSkeleton rows={8} label="جاري تحميل أسهم البورصة المصرية..." />
      ) : error ? (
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
      ) : items.length === 0 ? (
        <div className="rounded-[28px] border border-[#C4D3CB] bg-[#EFF5F1] p-8 text-center text-[16px] text-[#06150F]/75">
          لا توجد أسهم مطابقة للاختيار الحالي.
        </div>
      ) : (
        <div className="space-y-4">
          <p className="text-[14px] text-[#06150F]/65">
            عرض <Num className="font-semibold text-[#06150F]">{items.length}</Num> من أصل{' '}
            <Num className="font-semibold text-[#06150F]">{totalItems}</Num> سهم
          </p>

          <ul className="divide-y divide-[#C4D3CB]/70 overflow-hidden rounded-[28px] border border-[#C4D3CB]/80 bg-white">
            {items.map((stock) => {
              const tone = getChangeTone(stock.changePct);
              const pctColor =
                tone === 'positive'
                  ? 'text-[#0A6B4C]'
                  : tone === 'negative'
                    ? 'text-[#B42318]'
                    : 'text-[#06150F]/65';
              return (
                <li key={stock.ticker}>
                  <Link
                    href={`/markets/stocks/${encodeURIComponent(stock.ticker)}`}
                    className="flex items-center justify-between gap-3 px-4 py-3.5 transition-colors hover:bg-[#EFF5F1]/80 sm:px-6"
                  >
                    <div className="flex min-w-0 flex-1 items-center gap-3.5">
                      <AssetAvatar
                        kind="stock"
                        code={stock.ticker}
                        name={stock.name}
                        logo={stock.logo}
                        size="md"
                      />
                      <div className="min-w-0 flex-1">
                        <p className="break-words font-heading text-[15px] font-semibold leading-snug text-[#06150F] sm:text-[16px]">
                          {stock.name}
                        </p>
                        <div className="mt-0.5 flex flex-wrap items-center gap-2 text-[13px] text-[#06150F]/60">
                          <Num className="font-semibold">{stock.ticker}</Num>
                          {stock.metric !== undefined && sort === 'pe' && (
                            <span>
                              · P/E <Num>{formatPrice(stock.metric, 1)}</Num>
                            </span>
                          )}
                          {stock.metric !== undefined && sort === 'fairValue' && (
                            <span>
                              · فجوة <Num>{formatSignedPct(stock.metric, 1)}</Num>
                            </span>
                          )}
                        </div>
                      </div>
                    </div>

                    <div className="shrink-0 text-end">
                      <Num className="block font-heading text-[16px] font-semibold text-[#06150F] sm:text-[17px]">
                        {formatPrice(stock.price)} ج.م
                      </Num>
                      <Num className={`block text-[14px] font-semibold ${pctColor}`}>
                        {formatSignedPct(stock.changePct)}
                      </Num>
                    </div>
                  </Link>
                </li>
              );
            })}
          </ul>

          {hasMore && (
            <div className="flex justify-center pt-2">
              <button
                type="button"
                onClick={loadMore}
                disabled={loadingMore}
                className="inline-flex min-h-[48px] items-center justify-center gap-2 rounded-full border border-[#06281E] bg-white px-7 font-heading text-[15px] font-semibold text-[#06281E] transition-colors hover:bg-[#EFF5F1] disabled:opacity-60"
              >
                {loadingMore ? (
                  <>
                    <Spinner size={18} />
                    <span>جاري تحميل المزيد...</span>
                  </>
                ) : (
                  <span>عرض المزيد من الأسهم</span>
                )}
              </button>
            </div>
          )}
        </div>
      )}
    </div>
  );
}
