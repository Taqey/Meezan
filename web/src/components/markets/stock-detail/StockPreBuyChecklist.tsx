'use client';

import { useState } from 'react';
import { CheckCircle2, ChevronDown, XCircle } from 'lucide-react';
import type { StockMarketData, SupportResistance, SwsGrowthEntry } from '@/lib/stock-pivot';
import { StockFairValuePanel } from './StockFairValuePanel';
import { StockShariahPanel } from './StockShariahPanel';

interface StockPreBuyChecklistProps {
  data: StockMarketData;
  sr: SupportResistance | null;
  sws: SwsGrowthEntry | null;
  effectiveClosingPrice: number | null;
  effectiveFairValue: number | null;
  fairValueSourceLabel: string | null;
  effectivePe: number | null;
  effectivePeg: number | null;
  grahamNumber: number | null;
  pegFairValue: number | null;
  effectiveEps: number | null;
  effectiveBvps: number | null;
  isShariahBoardFrozen: boolean;
  isCompliant: boolean;
  isExplicitNonCompliant: boolean;
  isActivityHaram: boolean;
  activityTypeLabel: string;
}

export function StockPreBuyChecklist({
  data,
  sr,
  sws,
  effectiveClosingPrice,
  effectiveFairValue,
  fairValueSourceLabel,
  effectivePe,
  effectivePeg,
  grahamNumber,
  pegFairValue,
  effectiveEps,
  effectiveBvps,
  isShariahBoardFrozen,
  isCompliant,
  isExplicitNonCompliant,
  isActivityHaram,
  activityTypeLabel,
}: StockPreBuyChecklistProps) {
  const [expandedPanel, setExpandedPanel] = useState<'shariah' | 'fairValue' | null>(null);

  const undervalued =
    effectiveFairValue != null && effectiveClosingPrice != null && effectiveFairValue > effectiveClosingPrice;
  const reasonablePeg = effectivePeg != null && effectivePeg > 0 && effectivePeg <= 1.5;
  const nearSupport =
    sr?.support1 != null && effectiveClosingPrice != null && effectiveClosingPrice <= sr.support1 * 1.05;

  const checklist = [
    {
      key: 'shariah' as const,
      expandable: true,
      label: 'التوافق الشرعي',
      ok: isCompliant,
      isBad: isExplicitNonCompliant || isActivityHaram,
      detail: isShariahBoardFrozen
        ? 'يوجد لجنة شرعية'
        : isCompliant
        ? 'متوافق شرعياً (اضغط للتفاصيل)'
        : isExplicitNonCompliant || isActivityHaram
        ? 'غير متوافق (اضغط للتفاصيل)'
        : 'قيد المراجعة (اضغط للتفاصيل)',
    },
    {
      key: 'fairValue' as const,
      expandable: true,
      label: 'القيمة العادلة مقابل السعر',
      ok: undervalued,
      isBad: false,
      detail:
        effectiveFairValue != null
          ? `${effectiveFairValue.toFixed(2)} ج.م (${fairValueSourceLabel}) — ${undervalued ? 'أقل من العادلة' : 'أعلى من العادلة'}`
          : 'اضغط لعرض التقييم',
    },
    {
      key: 'peg' as const,
      expandable: false,
      label: 'مؤشر النمو PEG Ratio',
      ok: reasonablePeg,
      isBad: false,
      detail: effectivePeg != null ? `PEG = ${effectivePeg.toFixed(2)}` : 'غير متوفر بعد',
    },
    {
      key: 'support' as const,
      expandable: false,
      label: 'القرب من الدعم الفني',
      ok: nearSupport,
      isBad: false,
      detail: sr?.support1 != null ? `أقرب دعم: ${sr.support1.toFixed(2)}` : 'غير محدد',
    },
    {
      key: 'multiples' as const,
      expandable: false,
      label: 'اكتمال مضاعفات التقييم',
      ok: effectivePe != null && data.pbRatio != null,
      isBad: false,
      detail: effectivePe != null && data.pbRatio != null ? 'P/E و P/B متاحان' : 'أحد المضاعفات غير متاح',
    },
  ];

  const opinions = (data.shariahOpinions || []).filter((o) => o.sourceKeyName);
  const metrics = data.shariahMetrics;
  const haramRevenuePct = metrics?.spHaramEarningPercentage ?? metrics?.haramEarningsPercentage;
  const debtRatioPct = metrics?.loansPercentage ?? metrics?.interestBearingDebtRatio;

  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
      <h2 className="text-lg font-extrabold mb-4">قائمة الفحص قبل الشراء (Pre-Buy Checklist)</h2>
      <div className="flex flex-col gap-2.5">
        {checklist.map((item) => {
          const isOpen =
            (item.key === 'shariah' && expandedPanel === 'shariah') ||
            (item.key === 'fairValue' && expandedPanel === 'fairValue');

          return (
            <div key={item.key} className="rounded-xl bg-[var(--bg)] border border-[var(--border)] overflow-hidden">
              {item.expandable ? (
                <button
                  type="button"
                  onClick={() => setExpandedPanel((prev) => (prev === item.key ? null : (item.key as 'shariah' | 'fairValue')))}
                  className="w-full flex items-center justify-between gap-3 p-3 text-start cursor-pointer hover:bg-[var(--surface-subtle)] transition-colors"
                >
                  <div className="flex items-center gap-2 min-w-0">
                    {item.ok ? (
                      <CheckCircle2 className="w-4 h-4 text-[var(--good)] flex-shrink-0" />
                    ) : (
                      <XCircle className={`w-4 h-4 flex-shrink-0 ${item.isBad ? 'text-[var(--bad)]' : 'text-[var(--ink-muted)]'}`} />
                    )}
                    <strong className="text-[13.5px]">{item.label}</strong>
                  </div>
                  <div className="flex items-center gap-1.5 shrink-0">
                    <span className={`text-[11.5px] hidden sm:inline ${item.isBad ? 'text-[var(--bad)] font-bold' : 'text-[var(--ink-muted)]'}`}>
                      {item.detail}
                    </span>
                    <ChevronDown
                      className={`w-4 h-4 text-[var(--ink-muted)] transition-transform ${
                        isOpen ? 'rotate-180' : ''
                      }`}
                    />
                  </div>
                </button>
              ) : (
                <div className="flex items-center justify-between gap-3 p-3">
                  <div className="flex items-center gap-2">
                    {item.ok ? (
                      <CheckCircle2 className="w-4 h-4 text-[var(--good)] flex-shrink-0" />
                    ) : (
                      <XCircle className="w-4 h-4 text-[var(--ink-muted)] flex-shrink-0" />
                    )}
                    <strong className="text-[13.5px]">{item.label}</strong>
                  </div>
                  <span className="text-[12px] text-[var(--ink-muted)]">{item.detail}</span>
                </div>
              )}

              {item.key === 'fairValue' && isOpen && (
                <StockFairValuePanel
                  data={data}
                  grahamNumber={grahamNumber}
                  pegFairValue={pegFairValue}
                  effectiveEps={effectiveEps}
                  effectiveBvps={effectiveBvps}
                  sws={sws}
                  metrics={metrics}
                />
              )}

              {item.key === 'shariah' && isOpen && (
                <StockShariahPanel
                  isShariahBoardFrozen={isShariahBoardFrozen}
                  isActivityHaram={isActivityHaram}
                  activityTypeLabel={activityTypeLabel}
                  isExplicitNonCompliant={isExplicitNonCompliant}
                  opinions={opinions}
                  metrics={metrics}
                  haramRevenuePct={haramRevenuePct}
                  debtRatioPct={debtRatioPct}
                />
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
