'use client';

import React from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { CheckSquare, ChevronLeft } from 'lucide-react';
import { resolveFundLogo, resolveFundShortName } from '@/lib/fund-display';
import type { SortDir } from '@/lib/stock-valuation';
import type { EnrichedFundMeta, FundRow } from './types';
import { FundsTableSkeletonRows, SortableTh } from './MarketsTableParts';

export function MarketsFundsTable({
  funds,
  loading,
  isPending,
  motionKey,
  fundSort,
  onSortChange,
  compareIds,
  onToggleCompare,
  enrichedBySlug,
}: {
  funds: FundRow[];
  loading: boolean;
  isPending: boolean;
  motionKey: string;
  fundSort: { field: 'name' | 'price' | 'return1Y' | 'dailyChange'; dir: SortDir };
  onSortChange: (field: 'name' | 'price' | 'return1Y' | 'dailyChange', defaultDir: SortDir) => void;
  compareIds: FundRow[];
  onToggleCompare: (f: FundRow) => void;
  enrichedBySlug: Map<string, EnrichedFundMeta>;
}) {
  return (
    <table className="w-full table-fixed border-collapse text-[12.5px] sm:text-[13.5px]">
      <thead>
        <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[11px] sm:text-[12px] text-[var(--ink-muted)]">
          <th className="w-10 sm:w-[68px] py-2.5 px-1 sm:py-3 sm:px-4 text-center">مقارنة</th>
          <SortableTh
            label="الصندوق ومدير الأصول"
            active={fundSort.field === 'name'}
            dir={fundSort.dir}
            onClick={() => onSortChange('name', 'asc')}
          />
          <th className="py-3 px-4 text-start hidden sm:table-cell sm:w-[210px]">النوع</th>
          <SortableTh
            label="سعر الوثيقة"
            active={fundSort.field === 'price'}
            dir={fundSort.dir}
            className="hidden lg:table-cell lg:w-[125px]"
            onClick={() => onSortChange('price', 'desc')}
          />
          <SortableTh
            label="العام الحالي"
            active={fundSort.field === 'return1Y'}
            dir={fundSort.dir}
            className="w-[84px] sm:w-[125px]"
            onClick={() => onSortChange('return1Y', 'desc')}
          />
          <SortableTh
            label="التغير اليومي"
            active={fundSort.field === 'dailyChange'}
            dir={fundSort.dir}
            className="hidden md:table-cell md:w-[125px]"
            onClick={() => onSortChange('dailyChange', 'desc')}
          />
          <th className="py-3 px-4 hidden sm:table-cell sm:w-[44px]"></th>
        </tr>
      </thead>
      <motion.tbody
        key={motionKey}
        initial={{ opacity: 0, y: 14, scale: 0.995 }}
        animate={{ opacity: 1, y: 0, scale: 1 }}
        transition={{ duration: 0.32, ease: [0.16, 1, 0.3, 1] }}
      >
        {(loading || isPending) ? (
          <FundsTableSkeletonRows rows={8} />
        ) : (
          funds.map((f) => {
            const selected = compareIds.some((x) => x.id === f.id);
            const pre = enrichedBySlug.get(f.slug);
            const effPrice = pre?.effPrice ?? (f.currentPrice != null && f.currentPrice > 0 ? f.currentPrice : null);
            const effReturn = pre?.effReturn ?? f.return1Y ?? null;
            const displayName = pre?.shortName ?? resolveFundShortName(f);
            const effLogo = pre?.effLogo ?? resolveFundLogo(f);
            return (
              <tr
                key={f.id}
                style={{ contentVisibility: 'auto', containIntrinsicSize: 'auto 64px' }}
                className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]"
              >
                <td className="py-2.5 px-1 sm:py-3 sm:px-4 text-center">
                  <button
                    type="button"
                    onClick={() => onToggleCompare(f)}
                    className={`p-1.5 rounded-lg cursor-pointer hover:scale-110 active:scale-90 transition-all ${
                      selected ? 'bg-[var(--accent)] text-[var(--accent-fg)]' : 'text-[var(--ink-muted)] hover:text-[var(--ink)]'
                    }`}
                    aria-label="أضف للمقارنة"
                  >
                    <CheckSquare className="w-4 h-4" />
                  </button>
                </td>
                <td className="py-2.5 px-1.5 sm:py-3 sm:px-4 min-w-0">
                  <Link href={`/markets/funds/${f.slug}`} className="no-underline flex items-center gap-2.5 sm:gap-3 min-w-0">
                    {effLogo ? (
                      <img
                        src={effLogo}
                        alt={displayName}
                        width={44}
                        height={44}
                        loading="lazy"
                        decoding="async"
                        className="w-10 h-10 sm:w-11 sm:h-11 rounded-xl object-cover bg-[var(--bg)] border border-[var(--border)] shrink-0"
                      />
                    ) : (
                      <span className="w-10 h-10 sm:w-11 sm:h-11 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] font-extrabold text-[13px] sm:text-[14px] grid place-items-center shrink-0">
                        {(displayName || 'ص').slice(0, 1)}
                      </span>
                    )}
                    <div className="flex flex-col min-w-0">
                      <div className="flex items-center gap-1.5 min-w-0">
                        <strong className="text-[var(--ink)] text-[12.5px] sm:text-[13.5px] leading-snug truncate">{displayName}</strong>
                        {f.isIslamic && (
                          <span className="inline-flex items-center shrink-0 px-1.5 py-0.5 rounded-md text-[10px] font-bold bg-[var(--good-soft)] text-[var(--good)]">
                            شرعي
                          </span>
                        )}
                      </div>
                      <small className="text-[11px] sm:text-[12px] text-[var(--ink-muted)] truncate">{f.assetManagerName || f.assetManagerNameAr}</small>
                    </div>
                  </Link>
                </td>
                <td className="py-3 px-4 hidden sm:table-cell">
                  <span className="inline-block whitespace-nowrap px-2.5 py-1 rounded-full text-[11.5px] font-bold bg-[var(--surface-subtle)]">
                    {f.typeNameAr || 'عام'}
                  </span>
                </td>
                <td className="py-3 px-4 text-start font-bold hidden lg:table-cell">
                  <span className="num-ltr">{effPrice != null ? effPrice.toFixed(2) : '—'}</span>
                </td>
                <td
                  className={`py-2.5 px-1.5 sm:py-3 sm:px-4 text-end sm:text-start font-extrabold whitespace-nowrap ${
                    effReturn != null && effReturn < 0 ? 'text-[var(--bad)]' : 'text-[var(--good)]'
                  }`}
                >
                  <span className="num-ltr">{effReturn != null ? `${effReturn >= 0 ? '+' : ''}${effReturn.toFixed(2)}%` : '—'}</span>
                </td>
                <td
                  className={`py-3 px-4 text-start font-bold whitespace-nowrap hidden md:table-cell ${
                    f.dailyChange != null && f.dailyChange > 0
                      ? 'text-[var(--good)]'
                      : f.dailyChange != null && f.dailyChange < 0
                        ? 'text-[var(--bad)]'
                        : 'text-[var(--ink-muted)]'
                  }`}
                >
                  <span className="num-ltr">
                    {f.dailyChange != null ? `${f.dailyChange > 0 ? '+' : ''}${f.dailyChange.toFixed(2)}%` : '—'}
                  </span>
                </td>
                <td className="py-3 px-4 text-end hidden sm:table-cell">
                  <Link href={`/markets/funds/${f.slug}`} className="inline-grid place-items-center w-8 h-8 rounded-lg text-[var(--ink-muted)] hover:text-[var(--accent)]">
                    <ChevronLeft className="w-4 h-4" />
                  </Link>
                </td>
              </tr>
            );
          })
        )}
      </motion.tbody>
    </table>
  );
}
