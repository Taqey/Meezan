'use client';

import { use } from 'react';
import Link from 'next/link';
import { ArrowRight } from 'lucide-react';
import { DetailPageSkeleton } from '@/components/PageSkeleton';
import { PageTransition, ScrollReveal } from '@/components/motion/MeezanMotion';
import { useStockDetailData } from '@/hooks/markets/useStockDetailData';
import { StockDetailHeader } from '@/components/markets/stock-detail/StockDetailHeader';
import { StockSupportResistanceCard } from '@/components/markets/stock-detail/StockSupportResistanceCard';
import { StockPreBuyChecklist } from '@/components/markets/stock-detail/StockPreBuyChecklist';

export default function StockDetailPage({ params }: { params: Promise<{ ticker: string }> }) {
  const { ticker } = use(params);
  const s = useStockDetailData(ticker);

  if (s.loading) {
    return <DetailPageSkeleton />;
  }

  if (!s.data) {
    return (
      <div className="max-w-[1040px] mx-auto px-4 py-16">
        <p className="mb-4">تعذر العثور على بيانات السهم <span className="num-ltr">{ticker}</span>.</p>
        <Link href="/markets" className="font-bold text-[var(--accent)]">العودة للأسواق</Link>
      </div>
    );
  }

  return (
    <PageTransition className="max-w-[1040px] mx-auto px-4 sm:px-6 py-9">
      <Link href="/markets" className="inline-flex items-center gap-1.5 text-[13.5px] font-bold text-[var(--ink-muted)] no-underline mb-5 hover:text-[var(--accent)]">
        <ArrowRight className="w-4 h-4" />
        <span>العودة لبوابة الأسواق</span>
      </Link>

      <StockDetailHeader
        ticker={ticker}
        data={s.data}
        tvQuote={s.tvQuote}
        effectiveClosingPrice={s.effectiveClosingPrice}
        effectiveFairValue={s.effectiveFairValue}
        fairValueSourceLabel={s.fairValueSourceLabel}
        effectivePe={s.effectivePe}
        effectivePeg={s.effectivePeg}
        effectiveGrowth={s.effectiveGrowth}
      />

      <ScrollReveal className="grid grid-cols-1 md:grid-cols-2 gap-6 items-start">
        <StockSupportResistanceCard sr={s.sr} />
        <StockPreBuyChecklist
          data={s.data}
          sr={s.sr}
          sws={s.sws}
          effectiveClosingPrice={s.effectiveClosingPrice}
          effectiveFairValue={s.effectiveFairValue}
          fairValueSourceLabel={s.fairValueSourceLabel}
          effectivePe={s.effectivePe}
          effectivePeg={s.effectivePeg}
          grahamNumber={s.grahamNumber}
          pegFairValue={s.pegFairValue}
          effectiveEps={s.effectiveEps}
          effectiveBvps={s.effectiveBvps}
          isShariahBoardFrozen={s.isShariahBoardFrozen}
          isCompliant={s.isCompliant}
          isExplicitNonCompliant={s.isExplicitNonCompliant}
          isActivityHaram={s.isActivityHaram}
          activityTypeLabel={s.activityTypeLabel}
        />
      </ScrollReveal>
    </PageTransition>
  );
}
