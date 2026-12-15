'use client';

import React from 'react';
import Link from 'next/link';
import { AlertTriangle, ChevronLeft, X } from 'lucide-react';
import { resolveFundLogo, resolveFundShortName } from '@/lib/fund-display';
import type { AlternativeFundItem, RecommendedItem } from './types';
import { FundLogoBox } from './FundLogoBox';

export function FundAlternativesModal({
  rec,
  bucketLabel,
  onClose,
}: {
  rec: RecommendedItem | null;
  bucketLabel: string;
  onClose: () => void;
}) {
  if (!rec) return null;

  const list: AlternativeFundItem[] =
    rec.alternatives && rec.alternatives.length > 0
      ? rec.alternatives
      : rec.alternative
        ? [{ rank: 2, fund: rec.alternative, ytdReturnPct: rec.altYtdReturnPct }]
        : [];

  return (
    <div
      className="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-3 sm:p-5"
      onClick={onClose}
      role="dialog"
      aria-modal="true"
      aria-labelledby="alts-modal-title"
      dir="rtl"
    >
      <div
        className="w-full max-w-2xl max-h-[88vh] rounded-3xl bg-[var(--surface)] border border-[var(--border)] shadow-2xl flex flex-col overflow-hidden"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="p-4 sm:p-5 border-b border-[var(--border)] flex items-start justify-between gap-3">
          <div className="min-w-0">
            <span className="text-[11.5px] font-bold text-[var(--accent)] block">{bucketLabel}</span>
            <h3 id="alts-modal-title" className="text-[17px] sm:text-[18px] font-extrabold text-[var(--ink)] m-0 mt-0.5">
              أعلى بدائل الصندوق المرشح بالتفاصيل
            </h3>
            <p className="text-[12px] text-[var(--ink-muted)] m-0 mt-1">
              المرشح الأول:{' '}
              <strong className="text-[var(--ink)]">
                {resolveFundShortName({
                  slug: rec.fund.slug,
                  displayName: rec.fund.displayName,
                  nameAr: rec.fund.nameAr,
                })}
              </strong>
            </p>
          </div>
          <button
            type="button"
            onClick={onClose}
            aria-label="إغلاق"
            className="w-9 h-9 rounded-xl border border-[var(--border)] bg-[var(--bg)] hover:border-[var(--accent)] text-[var(--ink-muted)] hover:text-[var(--ink)] grid place-items-center shrink-0 cursor-pointer transition-colors"
          >
            <X className="w-4 h-4" />
          </button>
        </div>

        <div className="overflow-y-auto p-4 sm:p-5 flex flex-col gap-3">
          {list.map((alt) => {
            const itemLogo = resolveFundLogo({
              slug: alt.fund.slug,
              assetManagerName: alt.fund.assetManagerName ?? alt.fund.assetManagerNameAr,
              assetManagerNameAr: alt.fund.assetManagerNameAr,
              logoUrl: alt.fund.logoUrl ?? alt.fund.localLogoPath,
            });
            const itemTitle = resolveFundShortName({
              slug: alt.fund.slug,
              displayName: alt.fund.displayName,
              nameAr: alt.fund.nameAr,
            });
            const itemYtd = alt.ytdReturnPct ?? alt.fund.return1Y;
            const mgrName = alt.fund.assetManagerName ?? alt.fund.assetManagerNameAr ?? '';

            return (
              <Link
                key={alt.fund.id}
                href={`/markets/funds/${alt.fund.slug}`}
                onClick={onClose}
                className="no-underline text-inherit p-3.5 sm:p-4 rounded-2xl border border-[var(--border)] bg-[var(--bg)] hover:border-[var(--accent)] transition-colors flex flex-col gap-2.5 min-w-0 group"
              >
                <div className="flex items-start gap-3 min-w-0">
                  <span className="px-2 py-0.5 rounded-lg bg-[var(--surface)] border border-[var(--border)] text-[var(--ink)] font-extrabold text-[12px] num-ltr shrink-0 mt-0.5">
                    #{alt.rank}
                  </span>
                  <FundLogoBox src={itemLogo} title={itemTitle} sizeClass="w-10 h-10 rounded-xl p-1" textClass="text-[11px]" />
                  <div className="min-w-0 flex-1">
                    <strong className="block text-[14.5px] text-[var(--ink)] group-hover:text-[var(--accent)] transition-colors leading-snug">
                      {itemTitle}
                    </strong>
                    {mgrName && <small className="block text-[12px] text-[var(--ink-muted)] truncate mt-0.5">{mgrName}</small>}
                  </div>
                  <ChevronLeft className="w-4 h-4 text-[var(--ink-muted)] group-hover:text-[var(--accent)] shrink-0 mt-1" />
                </div>

                <div className="flex flex-wrap gap-1.5 text-[11.5px]">
                  {itemYtd != null && (
                    <span className="px-2.5 py-1 rounded-lg bg-[var(--good-soft)] text-[var(--good)] font-bold">
                      العام الحالي: <span className="num-ltr">{itemYtd >= 0 ? `+${itemYtd.toFixed(1)}%` : `${itemYtd.toFixed(1)}%`}</span>
                    </span>
                  )}
                  {alt.longTermReturnPct != null && alt.longTermLabelAr && (
                    <span className="px-2.5 py-1 rounded-lg bg-[var(--surface-subtle)] text-[var(--ink)] font-bold">
                      {alt.longTermLabelAr}:{' '}
                      <span className="num-ltr text-[var(--accent)]">
                        {alt.longTermReturnPct >= 0 ? `+${alt.longTermReturnPct.toFixed(1)}%` : `${alt.longTermReturnPct.toFixed(1)}%`}
                      </span>
                    </span>
                  )}
                  {alt.isNewFund && <span className="px-2.5 py-1 rounded-lg bg-[var(--accent-soft)] text-[var(--accent)] font-bold">صندوق حديث</span>}
                  {alt.fund.isIslamic && (
                    <span className="px-2.5 py-1 rounded-lg bg-[var(--good-soft)] text-[var(--good)] font-bold">متوافق مع الشريعة</span>
                  )}
                </div>

                <div className="flex flex-wrap items-center gap-x-4 gap-y-1 text-[11.5px] text-[var(--ink-muted)]">
                  {alt.fund.currentPrice != null && (
                    <span>
                      سعر الوثيقة: <strong className="num-ltr text-[var(--ink)]">{alt.fund.currentPrice.toFixed(2)} EGP</strong>
                    </span>
                  )}
                  {alt.fund.managementFee != null && (
                    <span>
                      رسوم الإدارة: <strong className="num-ltr text-[var(--ink)]">{alt.fund.managementFee.toFixed(2)}%</strong>
                    </span>
                  )}
                  {alt.fund.minimumInvestment && (
                    <span>
                      الحد الأدنى: <strong className="text-[var(--ink)]">{alt.fund.minimumInvestment}</strong>
                    </span>
                  )}
                  {alt.fund.totalScore != null && (
                    <span>
                      التقييم الكلي: <strong className="num-ltr text-[var(--accent)]">{alt.fund.totalScore.toFixed(1)}</strong>
                    </span>
                  )}
                </div>

                {alt.shariahReviewNote && (
                  <div className="p-2.5 rounded-xl bg-[var(--warn-soft)] text-[var(--warn)] text-[11.5px] font-bold flex items-start gap-2">
                    <AlertTriangle className="w-3.5 h-3.5 shrink-0 mt-0.5" />
                    <span>{alt.shariahReviewNote}</span>
                  </div>
                )}
              </Link>
            );
          })}
        </div>
      </div>
    </div>
  );
}
