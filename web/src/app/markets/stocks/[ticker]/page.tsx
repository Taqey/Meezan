'use client';

import React, { use, useEffect, useState } from 'react';
import Link from 'next/link';
import {
  ArrowRight,
  CheckCircle2,
  ChevronDown,
  ShieldCheck,
  XCircle,
} from 'lucide-react';
import { apiFetch } from '@/lib/api';
import { SHARIAH_BOARD_FROZEN_TICKERS, SHARIAH_STANDARDS } from '@/lib/shariah-data';
import { DetailPageSkeleton } from '@/components/PageSkeleton';
import { StockLogo } from '@/components/StockLogo';
import { isOtcStock, resolveEffectiveStockChangePct } from '@/lib/otc-stocks';

interface FairValueMethodItem {
  methodName?: string;
  name?: string;
  value?: number | null;
  fairValue?: number | null;
  isExcluded?: boolean;
}

interface ShariahOpinionItem {
  id?: number;
  sourceKey?: number;
  sourceKeyName?: string;
  status?: string | null;
  percentage?: number | null;
  note?: string | null;
}

interface ShariahMetricsData {
  zakat?: number | null;
  spHaramEarningPercentage?: number | null;
  haramEarningsPercentage?: number | null;
  aaoifiHaramEarningPerShare?: number | null;
  loansPercentage?: number | null;
  interestBearingDebtRatio?: number | null;
  fairValueValuation?: number | null;
  bookValue?: number | null;
  categoryAr?: string | null;
  coreActivityCompliant?: boolean | null;
  isCompliantActivity?: boolean | null;
  isCompliantAaoifi?: boolean | null;
  isCompliantSp?: boolean | null;
}

interface StockMarketData {
  ticker: string;
  nameAr?: string;
  nameEn?: string;
  sectorNameAr?: string;
  closingPrice?: number | null;
  high?: number | null;
  low?: number | null;
  eps?: number | null;
  bookValue?: number | null;
  fairValue?: number | null;
  fairValueMethods?: FairValueMethodItem[] | null;
  peRatio?: number | null;
  pbRatio?: number | null;
  pegRatio?: number | null;
  earningsGrowthRate?: number | null;
  shariahStatus?: string;
  shariahPct?: number | null;
  activityCompliant?: boolean | null;
  activityClassification?: string | null;
  shariahOpinions?: ShariahOpinionItem[] | null;
  shariahMetrics?: ShariahMetricsData | null;
}

interface SupportResistance {
  pivot?: number | null;
  pivotPoint?: number | null;
  support1?: number | null;
  support2?: number | null;
  resistance1?: number | null;
  resistance2?: number | null;
  s1?: number | null;
  s2?: number | null;
  r1?: number | null;
  r2?: number | null;
  isCalculatedFallback?: boolean;
  sourceLabel?: string;
}

interface SwsGrowthEntry {
  price?: number | null;
  peRatio?: number | null;
  earningsGrowthPct?: number | null;
  revenueGrowthPct?: number | null;
  pegRatio?: number | null;
}

const SOURCE_LABELS_AR: Record<string, string> = {
  HalalBourse: 'بورصة حلال',
  Musaffa: 'مصفّى',
  Kashif: 'كاشف',
  FaisalBank: 'بنك فيصل الإسلامي',
  EGX33: 'مؤشر EGX 33',
  AlRajhi: 'الراجحي المالية',
  Yaqeen: 'يقين',
};

function statusLabelAr(status?: string | null): { text: string; tone: 'good' | 'bad' | 'warn' | 'muted' } {
  const s = (status || '').toLowerCase().replace(/[-_ ]/g, '');
  if (s === 'compliant' || s === 'halal') return { text: 'متوافق', tone: 'good' };
  if (s === 'noncompliant' || s === 'haram') return { text: 'غير متوافق', tone: 'bad' };
  if (s === 'doubtful' || s === 'mixed') return { text: 'مختلط / مراجعة', tone: 'warn' };
  return { text: 'غير متاح', tone: 'muted' };
}

function computeClassicPivot(high: number, low: number, close: number): SupportResistance {
  const pivot = (high + low + close) / 3;
  const r1 = 2 * pivot - low;
  const s1 = 2 * pivot - high;
  const r2 = pivot + (high - low);
  const s2 = pivot - (high - low);
  return {
    pivot,
    support1: Math.max(0.01, s1),
    support2: Math.max(0.01, s2),
    resistance1: r1,
    resistance2: r2,
    isCalculatedFallback: true,
  };
}

export default function StockDetailPage({ params }: { params: Promise<{ ticker: string }> }) {
  const { ticker } = use(params);
  const [data, setData] = useState<StockMarketData | null>(null);
  const [sr, setSr] = useState<SupportResistance | null>(null);
  const [sws, setSws] = useState<SwsGrowthEntry | null>(null);
  const [histClose, setHistClose] = useState<number | null>(null);
  const [tvQuote, setTvQuote] = useState<{
    open?: number | null;
    high?: number | null;
    low?: number | null;
    price?: number | null;
    changePct?: number | null;
    pe?: number | null;
    pb?: number | null;
    pivot?: number | null;
    s1?: number | null;
    s2?: number | null;
    r1?: number | null;
    r2?: number | null;
    hasLogo?: boolean;
  } | null>(null);
  const [loading, setLoading] = useState(true);
  const [expandedPanel, setExpandedPanel] = useState<'shariah' | 'fairValue' | null>(null);

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const [md, srRes, swsRes, tvRes] = await Promise.all([
          apiFetch<StockMarketData>(`/api/stocks/${encodeURIComponent(ticker)}/market-data`).catch(() => null),
          apiFetch<SupportResistance>(`/api/stocks/${encodeURIComponent(ticker)}/support-resistance`).catch(() => null),
          fetch('/data/egx-growth-peg.json').then((r) => (r.ok ? r.json() : null)).catch(() => null),
          fetch('/data/tv-live-quotes.json').then((r) => (r.ok ? r.json() : null)).catch(() => null),
        ]);
        if (!active) return;
        setData(md);
        const tvEntry = (tvRes as { stocks?: Record<string, typeof tvQuote> } | null)?.stocks?.[
          ticker.toUpperCase()
        ];
        if (tvEntry) setTvQuote(tvEntry);
        const swsStock = (swsRes as { stocks?: Record<string, SwsGrowthEntry> } | null)?.stocks?.[
          ticker.toUpperCase()
        ];
        if (swsStock) setSws(swsStock);

        const normSr: SupportResistance | null = srRes
          ? {
              pivot: srRes.pivot ?? srRes.pivotPoint ?? null,
              support1: srRes.support1 ?? srRes.s1 ?? null,
              support2: srRes.support2 ?? srRes.s2 ?? null,
              resistance1: srRes.resistance1 ?? srRes.r1 ?? null,
              resistance2: srRes.resistance2 ?? srRes.r2 ?? null,
            }
          : null;

        const hasApiSr =
          normSr &&
          (normSr.support1 != null ||
            normSr.support2 != null ||
            normSr.resistance1 != null ||
            normSr.resistance2 != null);

        if (hasApiSr) {
          setSr(normSr);
        } else if (
          tvEntry?.s1 != null &&
          tvEntry?.s2 != null &&
          tvEntry?.r1 != null &&
          tvEntry?.r2 != null
        ) {
          setSr({
            pivot: tvEntry.pivot ?? null,
            support1: tvEntry.s1,
            support2: tvEntry.s2,
            resistance1: tvEntry.r1,
            resistance2: tvEntry.r2,
            isCalculatedFallback: true,
            sourceLabel: 'لجلسة الغد (محسوبة يومياً)',
          });
        } else if (
          tvEntry?.high != null &&
          tvEntry?.low != null &&
          tvEntry?.price != null &&
          tvEntry.high >= tvEntry.low
        ) {
          setSr({
            ...computeClassicPivot(tvEntry.high, tvEntry.low, tvEntry.price),
            sourceLabel: 'لجلسة الغد (محسوبة يومياً)',
          });
        } else if (md?.high != null && md?.low != null && md?.closingPrice != null && md.high > md.low) {
          setSr({
            ...computeClassicPivot(md.high, md.low, md.closingPrice),
            sourceLabel: 'لجلسة الغد (محسوبة يومياً)',
          });
        }

        // Load built-in EGX history for price fallback and/or S/R fallback
        const hasTvSr =
          (tvEntry?.s1 != null && tvEntry?.r1 != null) ||
          (tvEntry?.high != null && tvEntry?.low != null && tvEntry?.price != null);
        if (!hasApiSr && !hasTvSr || md?.closingPrice == null || md.closingPrice <= 0) {
          try {
            const histRes = await fetch('/data/egx-history.json');
            if (histRes.ok) {
              const hist = (await histRes.json()) as {
                stocks: Array<{ ticker: string; pairs: Array<[number, number]> }>;
              };
              const match = hist.stocks.find(
                (s) => s.ticker.toUpperCase() === ticker.toUpperCase()
              );
              if (match && match.pairs.length >= 1) {
                const lastHistPrice = match.pairs[match.pairs.length - 1][1];
                if (active) setHistClose(lastHistPrice);

                if (
                  !hasApiSr &&
                  !hasTvSr &&
                  match.pairs.length >= 3 &&
                  !(md?.high != null && md?.low != null && md?.closingPrice != null && md.high > md.low)
                ) {
                  const recent = match.pairs.slice(-20).map((p) => p[1]);
                  const high = Math.max(...recent);
                  const low = Math.min(...recent);
                  const close = md?.closingPrice ?? lastHistPrice;
                  if (active && high > low) {
                    setSr({
                      ...computeClassicPivot(high, low, close),
                      sourceLabel: 'محسوبة فنياً (20 جلسة)',
                    });
                  }
                }
              }
            }
          } catch {
            // ignore
          }
        }
      } finally {
        if (active) setLoading(false);
      }
    })();
    return () => {
      active = false;
    };
  }, [ticker]);

  if (loading) {
    return <DetailPageSkeleton />;
  }

  if (!data) {
    return (
      <div className="max-w-[1040px] mx-auto px-4 py-16">
        <p className="mb-4">تعذر العثور على بيانات السهم <span className="num-ltr">{ticker}</span>.</p>
        <Link href="/markets" className="font-bold text-[var(--accent)]">العودة للأسواق</Link>
      </div>
    );
  }

  const effectiveClosingPrice =
    tvQuote?.price != null && tvQuote.price > 0
      ? tvQuote.price
      : data.closingPrice != null && data.closingPrice > 0
      ? data.closingPrice
      : (histClose ?? sws?.price ?? null);

  const effectivePe = tvQuote?.pe ?? data.peRatio ?? sws?.peRatio ?? null;
  const effectiveGrowth = data.earningsGrowthRate ?? sws?.earningsGrowthPct ?? null;
  const effectivePeg =
    data.pegRatio ??
    sws?.pegRatio ??
    (effectivePe != null && effectivePe > 0 && effectiveGrowth != null && effectiveGrowth > 0
      ? effectivePe / effectiveGrowth
      : null);

  // Compute Graham Number: sqrt(22.5 * EPS * BVPS)
  const effectiveEps =
    data.eps ??
    (effectiveClosingPrice != null && effectivePe != null && effectivePe > 0
      ? effectiveClosingPrice / effectivePe
      : null);
  const effectiveBvps =
    data.bookValue ??
    (effectiveClosingPrice != null && data.pbRatio != null && data.pbRatio > 0
      ? effectiveClosingPrice / data.pbRatio
      : null);

  const grahamNumber =
    effectiveEps != null && effectiveBvps != null && effectiveEps > 0 && effectiveBvps > 0
      ? Math.sqrt(22.5 * effectiveEps * effectiveBvps)
      : null;

  // Compute Peter Lynch PEG Fair Value (at PEG = 1): EPS * Earnings Growth %
  const pegFairValue =
    effectiveEps != null && effectiveEps > 0 && effectiveGrowth != null && effectiveGrowth > 0
      ? effectiveEps * effectiveGrowth
      : null;

  const effectiveGraham =
    grahamNumber ?? data.fairValue ?? data.shariahMetrics?.fairValueValuation ?? null;

  const effectiveFairValue =
    effectiveGraham != null && pegFairValue != null
      ? (effectiveGraham + pegFairValue) / 2
      : pegFairValue ?? effectiveGraham;

  const fairValueSourceLabel =
    effectiveGraham != null && pegFairValue != null
      ? 'متوسط جراهام + PEG'
      : pegFairValue != null
      ? 'وفق PEG'
      : effectiveGraham != null
      ? 'وفق جراهام'
      : null;

  const isShariahBoardFrozen = SHARIAH_BOARD_FROZEN_TICKERS.includes(ticker.toUpperCase());
  const normalizedShariah = (data.shariahStatus || '').toLowerCase().replace(/[-_ ]/g, '');
  const isCompliant = isShariahBoardFrozen || normalizedShariah === 'compliant';
  const isExplicitNonCompliant = !isShariahBoardFrozen && (normalizedShariah === 'noncompliant' || normalizedShariah === 'haram');
  const isActivityHaram =
    !isShariahBoardFrozen &&
    (data.activityCompliant === false ||
      data.shariahMetrics?.coreActivityCompliant === false ||
      data.shariahMetrics?.isCompliantActivity === false);
  const activityTypeLabel =
    data.activityClassification || data.shariahMetrics?.categoryAr || data.sectorNameAr || 'نشاط غير متوافق';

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

  const togglePanel = (key: 'shariah' | 'fairValue') => {
    setExpandedPanel((prev) => (prev === key ? null : key));
  };

  const opinions = (data.shariahOpinions || []).filter((o) => o.sourceKeyName);
  const metrics = data.shariahMetrics;
  const haramRevenuePct = metrics?.spHaramEarningPercentage ?? metrics?.haramEarningsPercentage;
  const debtRatioPct = metrics?.loansPercentage ?? metrics?.interestBearingDebtRatio;

  return (
    <div className="max-w-[1040px] mx-auto px-4 sm:px-6 py-9">
      <Link href="/markets" className="inline-flex items-center gap-1.5 text-[13.5px] font-bold text-[var(--ink-muted)] no-underline mb-5 hover:text-[var(--accent)]">
        <ArrowRight className="w-4 h-4" />
        <span>العودة لبوابة الأسواق</span>
      </Link>

      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm mb-6">
        <div className="flex flex-wrap items-start justify-between gap-4 mb-6">
          <div className="flex items-center gap-3.5">
            <StockLogo
              ticker={ticker}
              hasLogo={tvQuote?.hasLogo ?? true}
              size={52}
            />
            <div>
              <div className="flex flex-wrap items-center gap-2">
                <span className="num-ltr text-[13px] font-extrabold text-[var(--accent)]">{ticker.toUpperCase()}</span>
                {isOtcStock(ticker) && (
                  <span
                    title="خارج المقصورة (OTC) — التداول الإثنين والأربعاء فقط"
                    className="inline-flex items-center px-2 py-0.5 rounded-md text-[11px] font-bold bg-[var(--warn-soft)] text-[var(--warn)]"
                  >
                    خارج المقصورة (OTC)
                  </span>
                )}
              </div>
              <h1 className="text-2xl sm:text-3xl font-extrabold m-0 mt-1">{data.nameAr || data.nameEn || ticker}</h1>
            </div>
          </div>
          {effectiveClosingPrice != null && (() => {
            const effectiveChangePct = resolveEffectiveStockChangePct(ticker, tvQuote?.changePct);
            return (
            <div className="text-end">
              <span className="block text-[12px] text-[var(--ink-muted)]">
                {tvQuote?.price != null
                  ? 'آخر سعر (TradingView)'
                  : data.closingPrice != null && data.closingPrice > 0
                  ? 'آخر سعر إغلاق'
                  : 'سعر الإغلاق (من البيانات التاريخية)'}
              </span>
              <div className="flex items-baseline justify-end gap-2">
                <strong className="num-ltr text-3xl font-extrabold">{effectiveClosingPrice.toFixed(2)} EGP</strong>
                {effectiveChangePct != null && (
                  <span
                    className={`num-ltr text-[14px] font-extrabold ${
                      effectiveChangePct > 0
                        ? 'text-[var(--good)]'
                        : effectiveChangePct < 0
                        ? 'text-[var(--bad)]'
                        : 'text-[var(--ink-muted)]'
                    }`}
                  >
                    {effectiveChangePct > 0 ? '+' : ''}
                    {effectiveChangePct.toFixed(2)}%
                  </span>
                )}
              </div>
            </div>
            );
          })()}
        </div>

        <div className="grid grid-cols-2 sm:grid-cols-5 gap-3">
          <Box
            label="القيمة العادلة"
            val={effectiveFairValue != null ? effectiveFairValue.toFixed(2) : '—'}
            sub={fairValueSourceLabel}
          />
          <Box label="P/E" val={effectivePe != null ? effectivePe.toFixed(2) : '—'} />
          <Box label="P/B" val={data.pbRatio != null ? data.pbRatio.toFixed(2) : '—'} />
          <Box label="PEG Ratio" val={effectivePeg != null ? effectivePeg.toFixed(2) : '—'} />
          <Box label="نمو الأرباح" val={effectiveGrowth != null ? `${effectiveGrowth.toFixed(1)}%` : '—'} />
        </div>
      </div>

      {/* Support & Resistance + Expandable 5-Point Pre-Buy Checklist */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6 items-start">
        <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
          <div className="flex items-center justify-between gap-2 mb-4">
            <h2 className="text-lg font-extrabold m-0">مستويات الدعم والمقاومة</h2>
            {sr?.isCalculatedFallback && (
              <span className="text-[11px] font-bold px-2.5 py-0.5 rounded-full bg-[var(--accent-soft)] text-[var(--accent)]">
                {sr.sourceLabel || 'لجلسة الغد (محسوبة يومياً)'}
              </span>
            )}
          </div>
          <div className="grid grid-cols-2 gap-3">
            <Box label="الدعم الأول (S1)" val={sr?.support1 != null ? sr.support1.toFixed(2) : '—'} />
            <Box label="الدعم الثاني (S2)" val={sr?.support2 != null ? sr.support2.toFixed(2) : '—'} />
            <Box label="المقاومة الأولى (R1)" val={sr?.resistance1 != null ? sr.resistance1.toFixed(2) : '—'} />
            <Box label="المقاومة الثانية (R2)" val={sr?.resistance2 != null ? sr.resistance2.toFixed(2) : '—'} />
          </div>
          {sr?.pivot != null && (
            <div className="mt-3 p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)] flex justify-between items-center text-[13px]">
              <span className="text-[var(--ink-muted)] font-bold">نقطة الارتكاز (Pivot)</span>
              <strong className="num-ltr font-extrabold">{sr.pivot.toFixed(2)}</strong>
            </div>
          )}
        </div>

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
                      onClick={() => togglePanel(item.key as 'shariah' | 'fairValue')}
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

                  {/* Expandable Graham & PEG Fair Value Panel */}
                  {item.key === 'fairValue' && isOpen && (
                    <div className="p-4 border-t border-[var(--border)] bg-[var(--surface)]/60 flex flex-col gap-3 text-[13px]">
                      <div className="flex items-center justify-between">
                        <span className="font-bold text-[var(--ink-secondary)]">رقم جراهام (Graham Number)</span>
                        <strong className="num-ltr text-[15px] font-extrabold text-[var(--accent)]">
                          {grahamNumber != null ? `${grahamNumber.toFixed(2)} EGP` : 'غير متاح'}
                        </strong>
                      </div>
                      <div className="flex items-center justify-between">
                        <span className="font-bold text-[var(--ink-secondary)]">القيمة العادلة بـ PEG (عند PEG = 1)</span>
                        <strong className="num-ltr text-[15px] font-extrabold text-[var(--good)]">
                          {pegFairValue != null ? `${pegFairValue.toFixed(2)} EGP` : 'غير متاح'}
                        </strong>
                      </div>
                      {grahamNumber != null && pegFairValue != null && (
                        <div className="flex items-center justify-between pt-2 border-t border-[var(--border)]">
                          <span className="font-bold text-[var(--ink)]">المتوسط التقديري للقيمة العادلة</span>
                          <strong className="num-ltr text-[15px] font-extrabold text-[var(--gold)]">
                            {((grahamNumber + pegFairValue) / 2).toFixed(2)} EGP
                          </strong>
                        </div>
                      )}
                      <div className="grid grid-cols-2 gap-2 text-[12px]">
                        <div className="p-2.5 rounded-lg bg-[var(--bg)] border border-[var(--border)] flex justify-between">
                          <span className="text-[var(--ink-muted)]">ربحية السهم (EPS)</span>
                          <strong className="num-ltr">{effectiveEps != null ? effectiveEps.toFixed(2) : '—'}</strong>
                        </div>
                        <div className="p-2.5 rounded-lg bg-[var(--bg)] border border-[var(--border)] flex justify-between">
                          <span className="text-[var(--ink-muted)]">القيمة الدفترية (BVPS)</span>
                          <strong className="num-ltr">{effectiveBvps != null ? effectiveBvps.toFixed(2) : '—'}</strong>
                        </div>
                      </div>
                      <div className="text-[11.5px] text-[var(--ink-muted)] num-ltr">
                        جراهام: √(22.5 × EPS × BVPS) · PEG: EPS × معدل نمو الأرباح %
                      </div>
                      {sws?.revenueGrowthPct != null && (
                        <div className="flex justify-between pt-2 border-t border-[var(--border)] text-[12.5px]">
                          <span className="text-[var(--ink-muted)]">نمو الإيرادات السنوي (Simply Wall St)</span>
                          <strong className="num-ltr text-[var(--good)]">{sws.revenueGrowthPct.toFixed(1)}%</strong>
                        </div>
                      )}
                      {metrics?.fairValueValuation != null && (
                        <div className="flex justify-between pt-2 border-t border-[var(--border)] text-[12.5px]">
                          <span className="text-[var(--ink-muted)]">تقييم القيمة العادلة المرجعي</span>
                          <strong className="num-ltr">{metrics.fairValueValuation.toFixed(2)} EGP</strong>
                        </div>
                      )}
                      {data.fairValueMethods && data.fairValueMethods.length > 0 && (
                        <div className="pt-2 border-t border-[var(--border)] flex flex-col gap-1.5">
                          {data.fairValueMethods.map((m, idx) => (
                            <div key={idx} className="flex justify-between text-[12px]">
                              <span className={m.isExcluded ? 'line-through text-[var(--ink-muted)]' : ''}>
                                {m.methodName || m.name}
                              </span>
                              <strong className="num-ltr">
                                {(m.value ?? m.fairValue) != null ? `${(m.value ?? m.fairValue)!.toFixed(2)} EGP` : '—'}
                              </strong>
                            </div>
                          ))}
                        </div>
                      )}
                    </div>
                  )}

                  {/* Expandable Shariah Details Panel (Opinions + Quantitative Ratios) */}
                  {item.key === 'shariah' && isOpen && (
                    <div className="p-4 border-t border-[var(--border)] bg-[var(--surface)]/60 flex flex-col gap-3.5 text-[12.5px]">
                      {isShariahBoardFrozen ? (
                        <div className="p-3.5 rounded-xl bg-[var(--good-soft)] border border-[var(--good)]/30 text-[var(--good)]">
                          <strong className="block text-[13px] mb-1">يوجد لجنة شرعية</strong>
                          <span>السهم متوافق شرعياً لوجود هيئة/لجنة رقابة شرعية معتمدة لدى المؤسسة.</span>
                        </div>
                      ) : isActivityHaram ? (
                        <div className="p-3.5 rounded-xl bg-[var(--bad-soft)] border border-[var(--bad)]/30 text-[var(--bad)]">
                          <strong className="block text-[13px] mb-1">سبب عدم التوافق: النشاط الأساسي غير متوافق شرعياً</strong>
                          <span>نوع النشاط: {activityTypeLabel}</span>
                        </div>
                      ) : (
                        <>
                          {isExplicitNonCompliant && (
                            <div className="p-3 rounded-xl bg-[var(--bad-soft)] border border-[var(--bad)]/30 text-[var(--bad)] font-bold">
                              سبب عدم التوافق: تجاوز في حدود المعايير المالية الشرعية
                            </div>
                          )}

                          {opinions.length > 0 && (
                            <div>
                              <div className="flex items-center gap-1.5 font-extrabold mb-2 text-[var(--ink)]">
                                <ShieldCheck className="w-4 h-4 text-[var(--accent)]" />
                                <span>آراء الجهات الشرعية</span>
                              </div>
                              <div className="flex flex-col gap-1.5">
                                {opinions.map((op, i) => {
                                  const st = statusLabelAr(op.status);
                                  const srcName = SOURCE_LABELS_AR[op.sourceKeyName || ''] || op.sourceKeyName;
                                  const badgeCls =
                                    st.tone === 'good'
                                      ? 'bg-[var(--good-soft)] text-[var(--good)]'
                                      : st.tone === 'bad'
                                        ? 'bg-[var(--bad-soft)] text-[var(--bad)]'
                                        : st.tone === 'warn'
                                          ? 'bg-[var(--gold)]/15 text-[var(--gold)]'
                                          : 'bg-[var(--surface-subtle)] text-[var(--ink-muted)]';

                                  return (
                                    <div key={op.id ?? i} className="p-2.5 rounded-lg bg-[var(--bg)] border border-[var(--border)]">
                                      <div className="flex items-center justify-between gap-2">
                                        <strong className="text-[12.5px]">{srcName}</strong>
                                        <span className={`px-2 py-0.5 rounded-full text-[11px] font-bold ${badgeCls}`}>
                                          {st.text}
                                        </span>
                                      </div>
                                      {op.note && (
                                        <p className="text-[11.5px] text-[var(--ink-muted)] m-0 mt-1">{op.note}</p>
                                      )}
                                    </div>
                                  );
                                })}
                              </div>
                            </div>
                          )}

                          {metrics && (
                            <div>
                              <strong className="block mb-2 text-[var(--ink)]">النسب والمؤشرات الشرعية الكمية وتقييم الهيئات الـ 5</strong>
                              <div className="grid grid-cols-2 gap-2 mb-2.5">
                                <div className="p-2 rounded-lg bg-[var(--bg)] border border-[var(--border)] flex justify-between">
                                  <span className="text-[var(--ink-muted)]">الإيرادات المحرمة</span>
                                  <strong className="num-ltr">
                                    {haramRevenuePct != null ? `${haramRevenuePct.toFixed(2)}%` : '—'}
                                  </strong>
                                </div>
                                <div className="p-2 rounded-lg bg-[var(--bg)] border border-[var(--border)] flex justify-between">
                                  <span className="text-[var(--ink-muted)]">الديون الربوية</span>
                                  <strong className="num-ltr">
                                    {debtRatioPct != null ? `${debtRatioPct.toFixed(2)}%` : '—'}
                                  </strong>
                                </div>
                              </div>
                              {(haramRevenuePct != null || debtRatioPct != null) && (
                                <div className="flex flex-wrap gap-1.5">
                                  {SHARIAH_STANDARDS.map((std) => {
                                    const revOk = haramRevenuePct == null || haramRevenuePct <= std.prohibitedRevenueMax;
                                    const debtOk = debtRatioPct == null || debtRatioPct <= std.debtMax;
                                    const passed = revOk && debtOk;
                                    return (
                                      <span
                                        key={std.id}
                                        className={`px-2 py-0.5 rounded-full text-[11px] font-bold ${
                                          passed
                                            ? 'bg-[var(--good-soft)] text-[var(--good)]'
                                            : 'bg-[var(--bad-soft)] text-[var(--bad)]'
                                        }`}
                                      >
                                        {std.nameEn}: {passed ? 'متوافق' : 'تجاوز الحد'}
                                      </span>
                                    );
                                  })}
                                </div>
                              )}
                            </div>
                          )}
                        </>
                      )}

                      <Link href="/tools" className="text-[12px] font-bold text-[var(--accent)] no-underline hover:underline">
                        فتح حاسبة التطهير وجدول المعايير الشرعية ←
                      </Link>
                    </div>
                  )}
                </div>
              );
            })}
          </div>
        </div>
      </div>
    </div>
  );
}

function Box({ label, val, sub }: { label: string; val: string; sub?: string | null }) {
  return (
    <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
      <span className="block text-[11.5px] text-[var(--ink-muted)] mb-0.5">{label}</span>
      <strong className="num-ltr text-[17px] font-extrabold block">{val}</strong>
      {sub && <span className="block text-[11px] font-bold text-[var(--accent)] mt-0.5">{sub}</span>}
    </div>
  );
}
