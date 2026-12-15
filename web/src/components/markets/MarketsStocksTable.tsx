'use client';

import React from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { ChevronLeft } from 'lucide-react';
import { StockLogo } from '@/components/StockLogo';
import { AnimatedHeartIcon } from '@/components/AnimatedIcons';
import { isOtcStock } from '@/lib/otc-stocks';
import { SHARIAH_BOARD_FROZEN_TICKERS } from '@/lib/shariah-data';
import { computeStockValuation, type SortDir, type StockSortField, type SwsStockMetrics } from '@/lib/stock-valuation';
import type { StockRow } from './types';
import { SortableTh, StocksTableSkeletonRows } from './MarketsTableParts';

export function MarketsStocksTable({
  stocks,
  isBusy,
  motionKey,
  stockSort,
  onSortChange,
  swsMap,
  tvLiveMap,
  favs,
  onToggleFav,
}: {
  stocks: StockRow[];
  isBusy: boolean;
  motionKey: string;
  stockSort: { field: StockSortField; dir: SortDir };
  onSortChange: (field: StockSortField, defaultDir: SortDir) => void;
  swsMap: Record<string, SwsStockMetrics>;
  tvLiveMap: Record<string, { hasLogo?: boolean }>;
  favs: string[];
  onToggleFav: (ticker: string) => void;
}) {
  return (
    <table className="w-full table-fixed border-collapse text-[12px] sm:text-[13.5px]">
      <thead>
        <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[11px] sm:text-[12px] text-[var(--ink-muted)]">
          <SortableTh label="السهم" active={stockSort.field === 'name'} dir={stockSort.dir} onClick={() => onSortChange('name', 'asc')} />
          <SortableTh
            label="القطاع"
            active={stockSort.field === 'sector'}
            dir={stockSort.dir}
            className="hidden sm:table-cell sm:w-[200px] lg:w-[230px]"
            onClick={() => onSortChange('sector', 'asc')}
          />
          <SortableTh
            label="السعر"
            active={stockSort.field === 'price'}
            dir={stockSort.dir}
            className="w-[72px] sm:w-[110px]"
            onClick={() => onSortChange('price', 'desc')}
          />
          <SortableTh
            label="التغير %"
            active={stockSort.field === 'changePct'}
            dir={stockSort.dir}
            className="w-[72px] sm:w-[110px]"
            onClick={() => onSortChange('changePct', 'desc')}
          />
          <SortableTh
            label="القيمة العادلة"
            active={stockSort.field === 'fairValue'}
            dir={stockSort.dir}
            className="hidden lg:table-cell lg:w-[180px]"
            onClick={() => onSortChange('fairValue', 'desc')}
          />
          <th className="w-[68px] sm:w-[88px] py-2.5 px-1.5 sm:py-3 sm:px-4"></th>
        </tr>
      </thead>
      <motion.tbody
        key={motionKey}
        initial={{ opacity: 0, y: 14, scale: 0.995 }}
        animate={{ opacity: 1, y: 0, scale: 1 }}
        transition={{ duration: 0.32, ease: [0.16, 1, 0.3, 1] }}
      >
        {isBusy && <StocksTableSkeletonRows rows={8} />}
        {!isBusy &&
          stocks.map((s) => {
            const val = computeStockValuation(s, swsMap[s.ticker.toUpperCase()]);
            const price = val.price;
            const fv = val.listFairValue.value;
            const fvSource = val.listFairValue.source;
            const isUndervalued = fv != null && price != null && fv > price;
            const hasBoard = SHARIAH_BOARD_FROZEN_TICKERS.includes((s.ticker || '').toUpperCase());
            const normShariah = (s.shariahStatus || '').toLowerCase().replace(/[-_ ]/g, '');
            const compliant = hasBoard || normShariah === 'compliant';
            const isFav = favs.includes(s.ticker);
            return (
              <tr
                key={s.ticker}
                style={{ contentVisibility: 'auto', containIntrinsicSize: 'auto 64px' }}
                className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]"
              >
                <td className="py-2.5 px-2 sm:py-3 sm:px-4 text-start min-w-0">
                  <Link href={`/markets/stocks/${s.ticker}`} className="no-underline flex items-center gap-2.5 sm:gap-3 min-w-0">
                    <StockLogo ticker={s.ticker} hasLogo={tvLiveMap[s.ticker.toUpperCase()]?.hasLogo ?? true} size={40} />
                    <div className="flex flex-col items-start min-w-0">
                      <div className="flex items-center gap-1.5 min-w-0 max-w-full">
                        <strong className="text-[var(--ink)] truncate">{s.nameAr || s.nameEn || s.ticker}</strong>
                        {isOtcStock(s.ticker) && (
                          <span
                            title="خارج المقصورة (OTC) — التداول الإثنين والأربعاء فقط"
                            className="inline-flex items-center shrink-0 px-1.5 py-0.5 rounded-md text-[10px] font-bold bg-[var(--warn-soft)] text-[var(--warn)]"
                          >
                            خارج المقصورة
                          </span>
                        )}
                        {compliant && (
                          <span className="inline-flex items-center shrink-0 px-1.5 py-0.5 rounded-md text-[10px] font-bold bg-[var(--good-soft)] text-[var(--good)]">
                            {hasBoard ? 'لجنة شرعية' : 'شرعي'}
                          </span>
                        )}
                      </div>
                      <small className="num-ltr text-[11px] sm:text-[12px] text-[var(--ink-muted)]">{s.ticker}</small>
                    </div>
                  </Link>
                </td>
                <td className="py-3 px-4 text-start hidden sm:table-cell truncate">{s.sectorNameAr || 'عام'}</td>
                <td className="py-2.5 px-1.5 sm:py-3 sm:px-4 text-start font-extrabold whitespace-nowrap">
                  <span className="num-ltr">{price != null ? price.toFixed(2) : '—'}</span>
                </td>
                <td
                  className={`py-2.5 px-1.5 sm:py-3 sm:px-4 text-start font-extrabold whitespace-nowrap ${
                    s.changePct != null && s.changePct > 0
                      ? 'text-[var(--good)]'
                      : s.changePct != null && s.changePct < 0
                        ? 'text-[var(--bad)]'
                        : 'text-[var(--ink-muted)]'
                  }`}
                >
                  <span className="num-ltr">{s.changePct != null ? `${s.changePct > 0 ? '+' : ''}${s.changePct.toFixed(2)}%` : '—'}</span>
                </td>
                <td className="py-3 px-4 text-start hidden lg:table-cell">
                  {fv != null ? (
                    <div className="inline-flex items-center gap-1.5">
                      <span className={`num-ltr font-extrabold ${isUndervalued ? 'text-[var(--good)]' : ''}`}>{fv.toFixed(2)}</span>
                      {fvSource && (
                        <span className="px-1.5 py-0.5 rounded text-[10px] font-bold bg-[var(--surface-subtle)] text-[var(--ink-muted)]">
                          {fvSource}
                        </span>
                      )}
                    </div>
                  ) : (
                    <span className="num-ltr">—</span>
                  )}
                </td>
                <td className="py-2.5 px-1 sm:py-3 sm:px-4 text-end">
                  <div className="flex items-center justify-end gap-0.5 sm:gap-1">
                    <button
                      type="button"
                      onClick={() => onToggleFav(s.ticker)}
                      className={`p-1 sm:p-1.5 rounded-lg cursor-pointer hover:scale-110 active:scale-90 transition-all ${
                        isFav ? 'text-[var(--bad)]' : 'text-[var(--ink-muted)] hover:text-[var(--bad)]'
                      }`}
                      aria-label="المفضلة"
                    >
                      <AnimatedHeartIcon filled={isFav} className="w-4 h-4" />
                    </button>
                    <Link href={`/markets/stocks/${s.ticker}`} className="inline-grid place-items-center w-7 h-7 sm:w-8 sm:h-8 rounded-lg text-[var(--ink-muted)]">
                      <ChevronLeft className="w-4 h-4" />
                    </Link>
                  </div>
                </td>
              </tr>
            );
          })}
      </motion.tbody>
    </table>
  );
}
