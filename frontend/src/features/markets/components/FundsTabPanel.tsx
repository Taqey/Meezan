'use client';

import React, { useMemo } from 'react';
import Link from 'next/link';
import type { FundSort } from '@meezan/core/contracts/market/FundSort';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import type { FundsListState } from '../hooks/useFundsList';
import { formatPrice, formatSignedPct, getChangeTone } from '../lib/formatMarketNumber';
import { isSectorFund } from '../lib/isSectorFund';
import { AssetAvatar } from './AssetAvatar';
import { MarketSkeleton } from './MarketSkeleton';
import { SectorFundDisclaimer } from './SectorFundDisclaimer';

export interface FundsTabPanelProps {
  state: FundsListState;
}

const FUND_SORTS: { value: FundSort; label: string }[] = [
  { value: 'returnYtd', label: 'أعلى عائد السنة دي' },
  { value: 'fee', label: 'أقل مصاريف إدارة' },
  { value: 'name', label: 'الاسم' },
];

export function FundsTabPanel({ state }: FundsTabPanelProps) {
  const {
    categories,
    selectedCategory,
    setSelectedCategory,
    shariahOnly,
    setShariahOnly,
    sort,
    setSort,
    items,
    totalItems,
    hasMore,
    loading,
    loadingMore,
    error,
    loadMore,
    retry,
  } = state;

  const { roots, childrenByParent } = useMemo(() => {
    const rootList = categories.filter((c) => !c.parent);
    const map = new Map<string, typeof categories>();
    for (const c of categories) {
      if (c.parent) {
        const list = map.get(c.parent) ?? [];
        list.push(c);
        map.set(c.parent, list);
      }
    }
    return { roots: rootList, childrenByParent: map };
  }, [categories]);

  const activeCategoryObj = useMemo(
    () => categories.find((c) => c.slug === selectedCategory),
    [categories, selectedCategory]
  );

  const activeParentSlug = activeCategoryObj?.parent ?? activeCategoryObj?.slug;
  const subCategories = activeParentSlug ? childrenByParent.get(activeParentSlug) ?? [] : [];
  const showSectorDisclaimer = isSectorFund(selectedCategory) || isSectorFund(activeCategoryObj?.name);

  return (
    <div className="space-y-5">
      {roots.length > 0 && (
        <div className="space-y-2.5">
          <div
            className="flex flex-wrap items-center gap-2"
            role="group"
            aria-label="تصنيفات الصناديق"
          >
            <button
              type="button"
              onClick={() => setSelectedCategory(undefined)}
              aria-pressed={!selectedCategory}
              className={`min-h-[42px] rounded-full px-4 text-[14px] font-semibold transition-colors ${
                !selectedCategory
                  ? 'bg-[#06281E] text-white'
                  : 'bg-[#EFF5F1] text-[#06150F] hover:bg-[#E2ECE6]'
              }`}
            >
              كل الصناديق
            </button>
            {roots.map((cat) => {
              const isSelected = selectedCategory === cat.slug || activeParentSlug === cat.slug;
              const disabled = cat.count === 0;
              return (
                <button
                  key={cat.slug}
                  type="button"
                  disabled={disabled}
                  onClick={() => setSelectedCategory(cat.slug)}
                  aria-pressed={isSelected}
                  className={`inline-flex min-h-[42px] items-center gap-1.5 rounded-full px-4 text-[14px] font-semibold transition-colors disabled:cursor-not-allowed disabled:opacity-45 ${
                    isSelected
                      ? 'bg-[#06281E] text-white'
                      : 'bg-[#EFF5F1] text-[#06150F] hover:bg-[#E2ECE6]'
                  }`}
                >
                  <span>{cat.name}</span>
                  <Num className="text-[12px] opacity-75">
                    {disabled ? 'قريب' : `(${cat.count})`}
                  </Num>
                </button>
              );
            })}
          </div>

          {subCategories.length > 0 && (
            <div className="flex flex-wrap items-center gap-2 rounded-[20px] bg-[#EFF5F1]/75 p-3">
              <button
                type="button"
                onClick={() => setSelectedCategory(activeParentSlug)}
                aria-pressed={selectedCategory === activeParentSlug}
                className={`min-h-[36px] rounded-full px-3.5 text-[13px] font-semibold transition-colors ${
                  selectedCategory === activeParentSlug
                    ? 'bg-[#0A6B4C] text-white'
                    : 'bg-white text-[#06150F] hover:bg-[#E5F0E9]'
                }`}
              >
                الكل
              </button>
              {subCategories.map((sub) => {
                const active = selectedCategory === sub.slug;
                return (
                  <button
                    key={sub.slug}
                    type="button"
                    disabled={sub.count === 0}
                    onClick={() => setSelectedCategory(sub.slug)}
                    aria-pressed={active}
                    className={`inline-flex min-h-[36px] items-center gap-1.5 rounded-full px-3.5 text-[13px] font-semibold transition-colors disabled:opacity-45 ${
                      active
                        ? 'bg-[#0A6B4C] text-white'
                        : 'bg-white text-[#06150F] hover:bg-[#E5F0E9]'
                    }`}
                  >
                    <span>{sub.name}</span>
                    <Num className="text-[12px] opacity-75">({sub.count})</Num>
                  </button>
                );
              })}
            </div>
          )}
        </div>
      )}

      {showSectorDisclaimer && <SectorFundDisclaimer compact />}

      <div className="flex flex-wrap items-center justify-between gap-3">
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
          <span>صناديق إسلامية فقط</span>
        </button>

        <label className="inline-flex items-center gap-2">
          <span className="sr-only">ترتيب الصناديق</span>
          <select
            value={sort}
            onChange={(e) => setSort(e.target.value as FundSort)}
            className="min-h-[44px] rounded-full border border-[#C4D3CB] bg-white px-4 text-[14px] font-semibold text-[#06150F] focus:border-[#06281E] focus:outline-none"
          >
            {FUND_SORTS.map((opt) => (
              <option key={opt.value} value={opt.value}>
                الترتيب: {opt.label}
              </option>
            ))}
          </select>
        </label>
      </div>

      {loading ? (
        <MarketSkeleton rows={8} label="جاري تحميل صناديق الاستثمار..." />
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
          {shariahOnly
            ? 'لا توجد صناديق متوافقة شرعياً في هذا التصنيف حالياً.'
            : 'لا توجد صناديق في هذا التصنيف حالياً.'}
        </div>
      ) : (
        <div className="space-y-4">
          <p className="text-[14px] text-[#06150F]/65">
            عرض <Num className="font-semibold text-[#06150F]">{items.length}</Num> من أصل{' '}
            <Num className="font-semibold text-[#06150F]">{totalItems}</Num> صندوق
          </p>

          <ul className="divide-y divide-[#C4D3CB]/70 overflow-hidden rounded-[28px] border border-[#C4D3CB]/80 bg-white">
            {items.map((fund) => {
              const tone = sort === 'fee' ? 'neutral' : getChangeTone(fund.metric);
              const metricColor =
                tone === 'positive'
                  ? 'text-[#0A6B4C]'
                  : tone === 'negative'
                    ? 'text-[#B42318]'
                    : 'text-[#06150F]';
              return (
                <li key={fund.code}>
                  <Link
                    href={`/markets/funds/${encodeURIComponent(fund.code)}`}
                    className="flex items-center justify-between gap-3 px-4 py-3.5 transition-colors hover:bg-[#EFF5F1]/80 sm:px-6"
                  >
                    <div className="flex min-w-0 flex-1 items-center gap-3.5">
                      <AssetAvatar
                        kind="fund"
                        code={fund.code}
                        name={fund.name}
                        logo={fund.logo}
                        size="md"
                      />
                      <div className="min-w-0 flex-1">
                        <p className="break-words font-heading text-[15px] font-semibold leading-snug text-[#06150F] sm:text-[16px]">
                          {fund.name}
                        </p>
                        <p className="mt-0.5 text-[13px] font-medium text-[#06150F]/65">
                          <Num>{fund.code}</Num>
                        </p>
                      </div>
                    </div>

                    <div className="shrink-0 text-end">
                      <span className="block text-[12px] text-[#06150F]/65">
                        {sort === 'fee' ? 'مصاريف الإدارة' : 'عائد السنة'}
                      </span>
                      <Num className={`block font-heading text-[16px] font-semibold ${metricColor}`}>
                        {fund.metric === undefined
                          ? '—'
                          : sort === 'fee'
                            ? `${formatPrice(fund.metric, 2)}%`
                            : formatSignedPct(fund.metric)}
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
                  <span>عرض المزيد من الصناديق</span>
                )}
              </button>
            </div>
          )}
        </div>
      )}
    </div>
  );
}
