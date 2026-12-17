'use client';

import { use } from 'react';
import Link from 'next/link';
import { ArrowRight } from 'lucide-react';
import { DetailPageSkeleton } from '@/components/PageSkeleton';
import { useFundDetailData } from '@/hooks/markets/useFundDetailData';
import { FundDetailHeader } from '@/components/markets/fund-detail/FundDetailHeader';
import { FundPerformanceChartCard } from '@/components/markets/fund-detail/FundPerformanceChartCard';
import { FundPolicySection } from '@/components/markets/fund-detail/FundPolicySection';
import { FundSimilarSection } from '@/components/markets/fund-detail/FundSimilarSection';

export default function FundDetailPage({ params }: { params: Promise<{ slug: string }> }) {
  const { slug } = use(params);
  const f = useFundDetailData(slug);

  if (f.loading || (!f.fund && !f.startaLoaded)) {
    return <DetailPageSkeleton />;
  }

  if (!f.effectiveFund) {
    return (
      <div className="max-w-[1040px] mx-auto px-4 py-16">
        <p className="mb-4">تعذر العثور على الصندوق المطلوب.</p>
        <Link href="/markets" className="font-bold text-[var(--accent)]">العودة للأسواق</Link>
      </div>
    );
  }

  return (
    <div className="max-w-[1040px] mx-auto px-4 sm:px-6 py-9 flex flex-col gap-6">
      <Link href="/markets" className="inline-flex items-center gap-1.5 text-[13.5px] font-bold text-[var(--ink-muted)] no-underline hover:text-[var(--accent)]">
        <ArrowRight className="w-4 h-4" />
        <span>العودة لبوابة الأسواق</span>
      </Link>

      <FundDetailHeader
        effectiveFund={f.effectiveFund}
        displayTitle={f.displayTitle}
        managerName={f.managerName}
        bankLabel={f.bankLabel}
        effectiveLogo={f.effectiveLogo}
        effectiveProspectusUrl={f.effectiveProspectusUrl}
        extraProspectusUrls={f.extraProspectusUrls}
        ytdReturn={f.ytdReturn}
        startaMatch={f.startaMatch}
        effectivePrice={f.effectivePrice}
        effectiveCurrency={f.effectiveCurrency}
        ret3M={f.ret3M}
        ret6M={f.ret6M}
      />

      <FundPerformanceChartCard
        range={f.range}
        onRangeChange={f.setRange}
        displayRangeReturn={f.displayRangeReturn}
        chartPoints={f.chartData.points}
        svgGeometry={f.svgGeometry}
      />

      {(f.parsedDesc.introParagraphs.length > 0 || f.parsedDesc.allocations.length > 0 || f.fund?.investmentStrategy) && (
        <FundPolicySection
          parsedDesc={f.parsedDesc}
          scenarios={f.scenarios}
          activeSlices={f.activeSlices}
          allocMode={f.allocMode}
          onAllocModeChange={f.setAllocMode}
        />
      )}

      <FundSimilarSection startaLoaded={f.startaLoaded} similarFundsList={f.similarFundsList} />
    </div>
  );
}
