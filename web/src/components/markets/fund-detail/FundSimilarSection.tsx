'use client';

import React from 'react';
import Link from 'next/link';
import { resolveFundLogo, resolveFundShortName, type SimilarFundCandidate } from '@/lib/fund-display';

interface FundSimilarSectionProps {
  startaLoaded: boolean;
  similarFundsList: SimilarFundCandidate[];
}

export function FundSimilarSection({ startaLoaded, similarFundsList }: FundSimilarSectionProps) {
  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-7 shadow-sm">
      <div className="flex items-center justify-between gap-2 mb-4">
        <h2 className="text-lg font-extrabold m-0">صناديق مشابهة</h2>
        <Link href="/markets" className="text-[12.5px] font-bold text-[var(--accent)] no-underline hover:underline">
          عرض كل الصناديق
        </Link>
      </div>

      {!startaLoaded ? (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
          {[0, 1, 2, 3].map((idx) => (
            <div key={`sim-sk-${idx}`} className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-3">
              <div className="flex items-center gap-2.5">
                <div className="w-10 h-10 rounded-xl bg-[var(--surface-subtle)] animate-pulse shrink-0" />
                <div className="flex flex-col gap-1.5 flex-1">
                  <div className="h-3.5 w-28 rounded bg-[var(--surface-subtle)] animate-pulse" />
                  <div className="h-3 w-20 rounded bg-[var(--surface-subtle)] animate-pulse" />
                </div>
              </div>
              <div className="flex items-center justify-between pt-2 border-t border-[var(--border)]">
                <div className="h-5 w-14 rounded-full bg-[var(--surface-subtle)] animate-pulse" />
                <div className="h-4 w-14 rounded bg-[var(--surface-subtle)] animate-pulse" />
              </div>
            </div>
          ))}
        </div>
      ) : similarFundsList.length > 0 ? (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
          {similarFundsList.map((item) => {
            const simTitle = resolveFundShortName(item);
            const simLogo = resolveFundLogo(item);
            const simRet = item.returnYtd ?? item.return1Y ?? null;
            return (
              <Link
                key={item.slug}
                href={`/markets/funds/${encodeURIComponent(item.slug)}`}
                className="no-underline p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] hover:border-[var(--accent)] transition-colors flex flex-col justify-between gap-3"
              >
                <div className="flex items-start gap-2.5 min-w-0">
                  {simLogo ? (
                    <img
                      src={simLogo}
                      alt={simTitle}
                      width={40}
                      height={40}
                      loading="lazy"
                      decoding="async"
                      className="w-10 h-10 rounded-xl object-cover bg-[var(--surface)] border border-[var(--border)] shrink-0"
                    />
                  ) : (
                    <span className="w-10 h-10 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] font-extrabold text-sm grid place-items-center shrink-0">
                      {(simTitle || 'ص').slice(0, 1)}
                    </span>
                  )}
                  <div className="min-w-0">
                    <strong className="block text-[13px] font-bold text-[var(--ink)] leading-snug line-clamp-2">
                      {simTitle}
                    </strong>
                    <small className="block text-[11px] text-[var(--ink-muted)] truncate mt-0.5">
                      {item.assetManagerName || item.assetManagerNameAr || '—'}
                    </small>
                  </div>
                </div>
                <div className="flex items-center justify-between gap-2 pt-2.5 border-t border-[var(--border)] text-[11.5px]">
                  <span className={`px-2 py-0.5 rounded-full font-bold ${item.isIslamic ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--surface-subtle)] text-[var(--ink-muted)]'}`}>
                    {item.isIslamic ? 'شرعي' : 'تقليدي'}
                  </span>
                  <span className={`num-ltr font-extrabold ${simRet != null && simRet < 0 ? 'text-[var(--bad)]' : 'text-[var(--good)]'}`}>
                    {simRet != null ? `${simRet >= 0 ? '+' : ''}${simRet.toFixed(2)}%` : '—'}
                  </span>
                </div>
              </Link>
            );
          })}
        </div>
      ) : (
        <p className="text-[13px] text-[var(--ink-muted)] m-0">لا توجد صناديق مشابهة متاحة حالياً.</p>
      )}
    </section>
  );
}
