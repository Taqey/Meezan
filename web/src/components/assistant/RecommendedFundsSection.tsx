'use client';

import React from 'react';
import Link from 'next/link';
import { AlertTriangle, ChevronLeft, HelpCircle, RefreshCw } from 'lucide-react';
import type { FinancialInput, FinancialPlanResult } from '@/lib/finance-engine';
import type { AlternativeFundItem, MetricKey, RecommendedItem } from '@/components/assistant/types';
import { FundLogoBox } from '@/components/assistant/FundLogoBox';
import { resolveFundLogo, resolveFundShortName } from '@/lib/fund-display';

interface RecommendedFundsSectionProps {
  input: FinancialInput;
  plan: FinancialPlanResult;
  recommendations: RecommendedItem[];
  recsLoading: boolean;
  recsError: boolean;
  onRetry: () => void;
  onOpenAlternatives: (rec: RecommendedItem) => void;
  onExplain: (key: MetricKey) => void;
}

export function RecommendedFundsSection({
  input,
  plan,
  recommendations,
  recsLoading,
  recsError,
  onRetry,
  onOpenAlternatives,
  onExplain,
}: RecommendedFundsSectionProps) {
  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6">
      <div className="flex flex-wrap items-center justify-between gap-2 mb-4">
        <div>
          <span className="text-[12px] font-bold text-[var(--accent)] block mb-0.5">
            الفصل 4 · خطوتك العملية للتنفيذ
          </span>
          <h3 className="text-lg font-extrabold m-0">أفضل الصناديق المرشحة لكل فئة في خطتك</h3>
        </div>
        <div className="flex flex-wrap items-center gap-2">
          <button
            type="button"
            onClick={() => onExplain('fund_scoring')}
            className="inline-flex items-center gap-1 px-2.5 py-1 rounded-lg bg-[var(--accent-soft)] text-[var(--accent)] text-[11.5px] font-bold cursor-pointer"
          >
            <HelpCircle className="w-3.5 h-3.5" />
            <span>كيف نقيّم الصناديق؟</span>
          </button>
          <button
            type="button"
            onClick={onRetry}
            className="inline-flex items-center gap-1 px-2.5 py-1 rounded-lg border border-[var(--border-strong)] bg-[var(--bg)] text-[11.5px] font-bold cursor-pointer hover:border-[var(--accent)]"
          >
            <RefreshCw className={`w-3 h-3 ${recsLoading ? 'animate-spin' : ''}`} />
            <span>تحديث</span>
          </button>
        </div>
      </div>

      {recsLoading && recommendations.length === 0 ? (
        <div className="p-5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] text-[13.5px] text-[var(--ink-secondary)]">
          جاري تحميل ترشيحات الصناديق الحية من قاعدة بيانات ميزان...
        </div>
      ) : recommendations.length === 0 ? (
        <div className="p-5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-wrap items-center justify-between gap-3">
          <span className="text-[13.5px] text-[var(--ink-secondary)]">
            {recsError ? 'تعذر الاتصال بخادم الصناديق حالياً.' : 'لم يتم العثور على ترشيحات مطابقة بعد.'}
          </span>
          <button
            type="button"
            onClick={onRetry}
            className="px-4 py-1.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[12.5px] font-bold cursor-pointer"
          >
            إعادة المحاولة
          </button>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-3.5">
          {recommendations.map((rec) => {
            const bInfo = plan.buckets.find((x) => x.key === rec.bucket);
            const fundLogo = resolveFundLogo({
              slug: rec.fund.slug,
              assetManagerName: rec.fund.assetManagerName ?? rec.fund.assetManagerNameAr,
              assetManagerNameAr: rec.fund.assetManagerNameAr,
              logoUrl: rec.fund.logoUrl ?? rec.fund.localLogoPath,
            });
            const altsList: AlternativeFundItem[] =
              rec.alternatives && rec.alternatives.length > 0
                ? rec.alternatives
                : rec.alternative
                  ? [{ rank: 2, fund: rec.alternative, ytdReturnPct: rec.altYtdReturnPct }]
                  : [];
            const primaryYtd = rec.ytdReturnPct ?? rec.fund.return1Y;
            const primaryTitle = resolveFundShortName({
              slug: rec.fund.slug,
              displayName: rec.fund.displayName,
              nameAr: rec.fund.nameAr,
            });

            return (
              <div
                key={rec.bucket}
                className="p-4 rounded-2xl border border-[var(--border)] bg-[var(--bg)] flex flex-col justify-between gap-3"
              >
                <Link
                  href={`/markets/funds/${rec.fund.slug}`}
                  className="no-underline text-inherit w-full flex items-center gap-3 min-w-0 group"
                >
                  <FundLogoBox src={fundLogo} title={primaryTitle} />
                  <div className="min-w-0 flex-1">
                    <span className="text-[11.5px] font-bold text-[var(--accent)] block">
                      {bInfo?.labelAr ?? rec.bucket}
                    </span>
                    <strong className="block text-[15px] mt-0.5 group-hover:text-[var(--accent)] transition-colors leading-snug">
                      {primaryTitle}
                    </strong>
                    <small className="text-[12px] text-[var(--ink-muted)] block mt-0.5 truncate">
                      {rec.fund.assetManagerName ?? rec.fund.assetManagerNameAr ?? ''}
                    </small>
                  </div>
                </Link>

                <div className="px-3 py-2 rounded-xl bg-[var(--surface)] border border-[var(--border)] flex items-center justify-between gap-2">
                  <span className="text-[12px] font-bold text-[var(--ink-secondary)]">
                    القيمة المستثمرة شهرياً
                  </span>
                  <div className="flex items-baseline gap-1.5 num-ltr whitespace-nowrap">
                    <strong className="text-[16px] font-extrabold text-[var(--good)]">
                      {bInfo?.amountEgp.toLocaleString('en-US') ?? 0} EGP
                    </strong>
                    {bInfo && (
                      <span className="text-[11.5px] font-bold text-[var(--ink-muted)]">({bInfo.pct}%)</span>
                    )}
                  </div>
                </div>

                <div className="flex flex-wrap gap-1.5 text-[11.5px]">
                  {primaryYtd != null && (
                    <span className="px-2.5 py-1 rounded-lg bg-[var(--good-soft)] text-[var(--good)] font-bold">
                      العام الحالي:{' '}
                      <span className="num-ltr">
                        {primaryYtd >= 0 ? `+${primaryYtd.toFixed(1)}%` : `${primaryYtd.toFixed(1)}%`}
                      </span>
                    </span>
                  )}
                  {rec.longTermReturnPct != null && rec.longTermLabelAr && (
                    <span className="px-2.5 py-1 rounded-lg bg-[var(--surface-subtle)] text-[var(--ink)] font-bold">
                      {rec.longTermLabelAr}:{' '}
                      <span className="num-ltr text-[var(--accent)]">
                        {rec.longTermReturnPct >= 0
                          ? `+${rec.longTermReturnPct.toFixed(1)}%`
                          : `${rec.longTermReturnPct.toFixed(1)}%`}
                      </span>
                    </span>
                  )}
                  {rec.fund.totalScore != null && (
                    <span className="px-2.5 py-1 rounded-lg bg-[var(--accent-soft)] text-[var(--accent)] font-bold">
                      التقييم الكلي: <span className="num-ltr">{rec.fund.totalScore.toFixed(1)}</span>
                    </span>
                  )}
                  {rec.isNewFund && (
                    <span className="px-2.5 py-1 rounded-lg bg-[var(--accent-soft)] text-[var(--accent)] font-bold">
                      صندوق حديث
                    </span>
                  )}
                </div>

                {rec.reasonAr && (
                  <p className="text-[12px] text-[var(--ink-secondary)] m-0">{rec.reasonAr}</p>
                )}

                {rec.shariahReviewNote && (
                  <div className="p-2.5 rounded-xl bg-[var(--warn-soft)] text-[var(--warn)] text-[12px] font-bold flex items-start gap-2">
                    <AlertTriangle className="w-4 h-4 shrink-0 mt-0.5" />
                    <span>{rec.shariahReviewNote}</span>
                  </div>
                )}

                {altsList.length > 0 && (
                  <div className="pt-2 border-t border-[var(--border)]">
                    <button
                      type="button"
                      onClick={() => onOpenAlternatives(rec)}
                      className="w-full px-3 py-2 rounded-xl border border-[var(--border)] bg-[var(--surface)] hover:border-[var(--accent)] hover:text-[var(--accent)] text-[12.5px] font-bold text-[var(--ink)] flex items-center justify-between gap-2 transition-colors cursor-pointer"
                    >
                      <span>عرض أعلى {altsList.length} بدائل بالتفاصيل</span>
                      <ChevronLeft className="w-4 h-4 shrink-0" />
                    </button>
                  </div>
                )}
              </div>
            );
          })}
        </div>
      )}
    </section>
  );
}
