'use client';

import React, { use, useEffect, useMemo, useState } from 'react';
import Link from 'next/link';
import { ArrowRight, ExternalLink, FileText } from 'lucide-react';
import { apiFetch, fetchStaticJson } from '@/lib/api';
import { DetailPageSkeleton } from '@/components/PageSkeleton';
import {
  computeAllocationScenarios,
  filterPriceHistoryByRange,
  inferStartaFundMeta,
  matchStartaFund,
  parseFundDescription,
  type FundPricePoint,
  type FundRangeKey,
  type StartaFundSnapshot,
} from '@/lib/fund-description';
import {
  resolveFundBankLabel,
  resolveFundLogo,
  resolveFundShortName,
  selectSimilarFunds,
  type SimilarFundCandidate,
} from '@/lib/fund-display';
import { FundPolicySection } from '@/components/markets/fund-detail/FundPolicySection';
import { FundSimilarSection } from '@/components/markets/fund-detail/FundSimilarSection';
import { FundMetricBox as MetricBox } from '@/components/markets/fund-detail/FundMetricBox';

interface FundDetail {
  id: number;
  nameAr: string;
  displayName?: string;
  nameEn?: string;
  descriptionAr?: string;
  investmentStrategy?: string;
  assetManagerName?: string;
  assetManagerNameAr?: string;
  typeNameAr?: string;
  logoUrl?: string | null;
  prospectusUrl?: string | null;
  isIslamic?: boolean;
  currentPrice?: number | null;
  dailyChange?: number | null;
  return1M?: number | null;
  return3M?: number | null;
  return6M?: number | null;
  return1Y?: number | null;
  return3Y?: number | null;
  managementFee?: number | null;
  minimumInvestment?: string | number | null;
  currency?: string;
  priceHistory?: FundPricePoint[];
  similarFunds?: SimilarFundCandidate[];
}

const RANGES: Array<{ key: FundRangeKey; label: string }> = [
  { key: '1W', label: 'أسبوع' },
  { key: '1M', label: 'شهر' },
  { key: '3M', label: '3 شهور' },
  { key: '6M', label: '6 شهور' },
  { key: 'YTD', label: 'العام الحالي' },
  { key: '1Y', label: 'سنة' },
  { key: '3Y', label: '3 سنين' },
  { key: '5Y', label: '5 سنين' },
];

export default function FundDetailPage({ params }: { params: Promise<{ slug: string }> }) {
  const { slug } = use(params);
  const [fund, setFund] = useState<FundDetail | null>(null);
  const [startaFunds, setStartaFunds] = useState<StartaFundSnapshot[]>([]);
  const [startaLoaded, setStartaLoaded] = useState(false);
  const [startaSlugPoints, setStartaSlugPoints] = useState<Array<[string, number]>>([]);
  const [loading, setLoading] = useState(true);
  const [range, setRange] = useState<FundRangeKey>('YTD');
  const [allocMode, setAllocMode] = useState<'normal' | 'defensive'>('normal');

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const res = await apiFetch<FundDetail>(`/api/funds/slug/${encodeURIComponent(slug)}`);
        if (active) setFund(res);
      } catch {
        // ignore
      } finally {
        if (active) setLoading(false);
      }
    })();
    fetchStaticJson<{ funds?: StartaFundSnapshot[] }>('/data/starta-funds.json')
      .then((d) => {
        if (active && Array.isArray(d?.funds)) setStartaFunds(d.funds);
      })
      .catch(() => {})
      .finally(() => {
        if (active) setStartaLoaded(true);
      });
    return () => {
      active = false;
    };
  }, [slug]);

  const effectiveFund = useMemo<FundDetail | null>(() => {
    if (fund) return fund;
    const s = startaFunds.find((item) => item.slug.toLowerCase() === slug.toLowerCase());
    if (!s) return null;
    const meta = inferStartaFundMeta(s);
    return {
      id: 0,
      nameAr: s.nameAr,
      displayName: s.nameAr,
      nameEn: s.nameEn,
      assetManagerNameAr: s.managerAr,
      typeNameAr: meta.typeNameAr,
      logoUrl: s.logoUrl,
      isIslamic: meta.isIslamic,
      currentPrice: s.latestNav,
      return3M: s.return3M,
      return1Y: s.return1Y,
      return3Y: s.return3Y,
      currency: s.currency || 'ج.م',
    };
  }, [fund, startaFunds, slug]);

  const startaMatch = useMemo(
    () => (effectiveFund ? matchStartaFund({ slug, nameAr: effectiveFund.nameAr, displayName: effectiveFund.displayName, nameEn: effectiveFund.nameEn }, startaFunds) : null),
    [effectiveFund, slug, startaFunds]
  );

  useEffect(() => {
    if (!startaMatch?.slug) {
      setStartaSlugPoints([]);
      return;
    }
    let active = true;
    const safeSlug = startaMatch.slug.replace(/[<>:"/\\|?*]/g, '_');
    fetchStaticJson<{ points?: Array<[string, number]> }>(`/data/history/funds/${encodeURIComponent(safeSlug)}.json`)
      .then((d) => {
        if (active && Array.isArray(d?.points)) setStartaSlugPoints(d.points);
      })
      .catch(() => {
        if (active) setStartaSlugPoints([]);
      });
    return () => {
      active = false;
    };
  }, [startaMatch?.slug]);

  const similarFundsList = useMemo(() => {
    if (!effectiveFund) return [] as SimilarFundCandidate[];
    const candidates: SimilarFundCandidate[] = startaFunds.map((s) => {
      const meta = inferStartaFundMeta(s);
      return {
        slug: s.slug,
        nameAr: s.nameAr,
        nameEn: s.nameEn,
        assetManagerNameAr: s.managerAr,
        typeNameAr: meta.typeNameAr,
        isIslamic: meta.isIslamic,
        return1Y: s.return1Y,
        returnYtd: s.returnYtd,
        latestNav: s.latestNav,
        logoUrl: s.logoUrl,
      };
    });
    return selectSimilarFunds(
      {
        slug,
        typeNameAr: effectiveFund.typeNameAr,
        nameAr: effectiveFund.nameAr,
        displayName: effectiveFund.displayName,
        nameEn: effectiveFund.nameEn,
        isIslamic: effectiveFund.isIslamic,
      },
      effectiveFund.similarFunds,
      candidates,
      4
    );
  }, [effectiveFund, slug, startaFunds]);

  const effectivePriceHistory = useMemo(() => {
    const byDate = new Map<string, number>();
    for (const p of effectiveFund?.priceHistory ?? []) {
      const dt = p.date ? p.date.slice(0, 10) : '';
      if (dt && typeof p.price === 'number' && p.price > 0) {
        byDate.set(dt, p.price);
      }
    }
    for (const [dt, nav] of startaSlugPoints) {
      if (dt && typeof nav === 'number' && nav > 0) {
        byDate.set(dt.slice(0, 10), nav);
      }
    }
    if (startaMatch?.latestNav != null && startaMatch.latestNav > 0 && startaMatch.lastNavDate) {
      byDate.set(startaMatch.lastNavDate.slice(0, 10), startaMatch.latestNav);
    }
    return Array.from(byDate.entries())
      .sort((a, b) => a[0].localeCompare(b[0]))
      .map(([date, price]) => ({ date, price }));
  }, [effectiveFund?.priceHistory, startaMatch, startaSlugPoints]);

  const parsedDesc = useMemo(() => parseFundDescription(effectiveFund?.descriptionAr, slug), [effectiveFund?.descriptionAr, slug]);
  const scenarios = useMemo(
    () => computeAllocationScenarios(parsedDesc.allocations, effectiveFund?.descriptionAr),
    [parsedDesc.allocations, effectiveFund?.descriptionAr]
  );

  const chartData = useMemo(
    () => filterPriceHistoryByRange(effectivePriceHistory, range),
    [effectivePriceHistory, range]
  );

  const computedYtd = useMemo(
    () => filterPriceHistoryByRange(effectivePriceHistory, 'YTD').periodReturnPct,
    [effectivePriceHistory]
  );

  const computed3M = useMemo(
    () => filterPriceHistoryByRange(effectivePriceHistory, '3M').periodReturnPct,
    [effectivePriceHistory]
  );

  const computed6M = useMemo(
    () => filterPriceHistoryByRange(effectivePriceHistory, '6M').periodReturnPct,
    [effectivePriceHistory]
  );

  const svgGeometry = useMemo(() => {
    const pts = chartData.points;
    if (pts.length < 2) return null;
    const W = 720;
    const H = 210;
    const PAD = 16;
    const minP = Math.min(...pts.map((p) => p.price));
    const maxP = Math.max(...pts.map((p) => p.price));
    const span = Math.max(1e-6, maxP - minP);

    const coords = pts.map((p, i) => {
      const x = PAD + (i / (pts.length - 1)) * (W - PAD * 2);
      const y = H - PAD - ((p.price - minP) / span) * (H - PAD * 2);
      return { x, y, ...p };
    });

    const linePath = coords.map((c, i) => `${i === 0 ? 'M' : 'L'} ${c.x.toFixed(1)} ${c.y.toFixed(1)}`).join(' ');
    const areaPath = `${linePath} L ${coords[coords.length - 1].x.toFixed(1)} ${H - PAD} L ${coords[0].x.toFixed(1)} ${H - PAD} Z`;
    return { W, H, coords, linePath, areaPath, minP, maxP };
  }, [chartData.points]);

  if (loading || (!fund && !startaLoaded)) {
    return <DetailPageSkeleton />;
  }

  if (!effectiveFund) {
    return (
      <div className="max-w-[1040px] mx-auto px-4 py-16">
        <p className="mb-4">تعذر العثور على الصندوق المطلوب.</p>
        <Link href="/markets" className="font-bold text-[var(--accent)]">العودة للأسواق</Link>
      </div>
    );
  }

  const displayTitle = resolveFundShortName({
    slug,
    displayName: effectiveFund.displayName,
    nameAr: effectiveFund.nameAr,
  });
  const managerName = effectiveFund.assetManagerName || effectiveFund.assetManagerNameAr || startaMatch?.managerAr;
  const bankLabel = resolveFundBankLabel(slug);
  const effectiveLogo = resolveFundLogo({
    slug,
    assetManagerName: effectiveFund.assetManagerName,
    assetManagerNameAr: effectiveFund.assetManagerNameAr || startaMatch?.managerAr,
    logoUrl: effectiveFund.logoUrl || startaMatch?.logoUrl,
  });
  const effectivePrice =
    startaMatch?.latestNav != null && startaMatch.latestNav > 0
      ? startaMatch.latestNav
      : effectiveFund.currentPrice != null && effectiveFund.currentPrice > 0
      ? effectiveFund.currentPrice
      : null;
  const effectiveCurrency = effectiveFund.currency || startaMatch?.currency || 'ج.م';
  const ytdReturn = startaMatch?.returnYtd ?? computedYtd ?? startaMatch?.return1Y ?? effectiveFund.return1Y;
  const rawApiProspectus = effectiveFund.prospectusUrl?.trim() || null;
  const effectiveProspectusUrl =
    rawApiProspectus && !rawApiProspectus.includes('supabase.co')
      ? rawApiProspectus
      : parsedDesc.prospectusUrl || rawApiProspectus || null;
  const extraProspectusUrls = (parsedDesc.additionalProspectusUrls ?? []).filter(
    (item) => item.url && item.url !== effectiveProspectusUrl
  );
  const ret3M = startaMatch?.return3M ?? computed3M ?? effectiveFund.return3M;
  const ret6M = computed6M ?? effectiveFund.return6M;
  const startaRangeReturn: number | null =
    range === '3M'
      ? startaMatch?.return3M ?? null
      : range === 'YTD'
      ? startaMatch?.returnYtd ?? null
      : range === '1Y'
      ? startaMatch?.return1Y ?? null
      : range === '3Y'
      ? startaMatch?.return3Y ?? null
      : range === '5Y'
      ? startaMatch?.return5Y ?? null
      : null;
  const displayRangeReturn = startaRangeReturn ?? chartData.periodReturnPct;
  const activeSlices =
    allocMode === 'defensive' && scenarios.isFlexible ? scenarios.defensive : scenarios.normal;

  return (
    <div className="max-w-[1040px] mx-auto px-4 sm:px-6 py-9 flex flex-col gap-6">
      <Link href="/markets" className="inline-flex items-center gap-1.5 text-[13.5px] font-bold text-[var(--ink-muted)] no-underline hover:text-[var(--accent)]">
        <ArrowRight className="w-4 h-4" />
        <span>العودة لبوابة الأسواق</span>
      </Link>

      {/* Header + Key Metrics */}
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm">
        <div className="flex flex-wrap items-start justify-between gap-4 mb-6">
          <div className="flex items-start gap-4">
            {effectiveLogo ? (
              <img
                src={effectiveLogo}
                alt={displayTitle}
                width={56}
                height={56}
                decoding="async"
                className="w-14 h-14 rounded-2xl object-cover bg-[var(--bg)] border border-[var(--border)] shrink-0"
              />
            ) : (
              <span className="w-14 h-14 rounded-2xl bg-[var(--accent-soft)] text-[var(--accent)] font-extrabold text-xl grid place-items-center shrink-0">
                {displayTitle.slice(0, 1)}
              </span>
            )}
            <div>
              <div className="flex flex-wrap gap-2 mb-2">
                <span className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--surface-subtle)]">
                  {effectiveFund.typeNameAr || 'صندوق استثماري'}
                </span>
                <span className={`px-3 py-1 rounded-full text-[12px] font-bold ${effectiveFund.isIslamic ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--surface-subtle)]'}`}>
                  {effectiveFund.isIslamic ? 'متوافق شرعياً' : 'تقليدي'}
                </span>
                {bankLabel && (
                  <span className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--accent-soft)] text-[var(--accent)]">
                    {bankLabel}
                  </span>
                )}
              </div>
              <h1 className="text-2xl sm:text-3xl font-extrabold m-0">{displayTitle}</h1>
              {managerName && (
                <p className="text-[14px] text-[var(--ink-muted)] mt-1 mb-0">{managerName}</p>
              )}
            </div>
          </div>

          <div className="flex flex-wrap items-center gap-3">
            {effectiveProspectusUrl ? (
              <a
                href={effectiveProspectusUrl}
                target="_blank"
                rel="noopener noreferrer"
                className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] font-bold no-underline text-[var(--ink)] hover:border-[var(--accent)]"
              >
                <FileText className="w-4 h-4 text-[var(--accent)]" />
                <span>نشرة الاكتتاب</span>
                <ExternalLink className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
              </a>
            ) : (
              <span className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full bg-[var(--bg)] border border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
                <FileText className="w-3.5 h-3.5" />
                <span>نشرة الاكتتاب غير مضافة بعد</span>
              </span>
            )}
            {extraProspectusUrls.map((extra) => (
              <a
                key={extra.url}
                href={extra.url}
                target="_blank"
                rel="noopener noreferrer"
                className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] font-bold no-underline text-[var(--ink)] hover:border-[var(--accent)]"
              >
                <FileText className="w-4 h-4 text-[var(--accent)]" />
                <span>{extra.label}</span>
                <ExternalLink className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
              </a>
            ))}

            {ytdReturn != null && (
              <div className="text-end p-4 rounded-2xl bg-[var(--good-soft)]">
                <span className="block text-[12px] text-[var(--good)] font-bold">عائد العام الحالي (YTD)</span>
                <strong className="num-ltr text-2xl font-extrabold text-[var(--good)]">
                  {ytdReturn >= 0 ? '+' : ''}{ytdReturn.toFixed(2)}%
                </strong>
              </div>
            )}
          </div>
        </div>

        <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
          <MetricBox
            label={
              startaMatch?.latestNav != null && startaMatch.latestNav > 0 && startaMatch.lastNavDate ? (
                <>
                  سعر الوثيقة{' '}
                  <span className="whitespace-nowrap num-ltr">({startaMatch.lastNavDate})</span>
                </>
              ) : (
                'سعر الوثيقة'
              )
            }
            val={effectivePrice != null ? `${effectivePrice.toFixed(2)} ${effectiveCurrency}` : '—'}
          />
          <MetricBox label="عائد 3 أشهر" val={ret3M != null ? `${ret3M >= 0 ? '+' : ''}${ret3M.toFixed(2)}%` : '—'} />
          <MetricBox label="عائد 6 أشهر" val={ret6M != null ? `${ret6M >= 0 ? '+' : ''}${ret6M.toFixed(2)}%` : '—'} />
          <MetricBox label="المصاريف الإدارية" val={effectiveFund.managementFee != null ? `${effectiveFund.managementFee}%` : '—'} />
        </div>
      </div>

      {/* Interactive NAV Performance Chart (8 Timeframes) */}
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm">
        <div className="flex flex-wrap items-center justify-between gap-4 mb-5">
          <div>
            <h2 className="text-lg font-extrabold m-0">أداء سعر الوثيقة (NAV)</h2>
            {displayRangeReturn != null && (
              <span className="text-[13px] text-[var(--ink-muted)]">
                عائد الفترة المختارة:{' '}
                <strong className={`num-ltr ${displayRangeReturn >= 0 ? 'text-[var(--good)]' : 'text-[var(--bad)]'}`}>
                  {displayRangeReturn >= 0 ? '+' : ''}{displayRangeReturn.toFixed(2)}%
                </strong>
              </span>
            )}
          </div>

          <div className="inline-flex flex-wrap gap-1 p-1 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
            {RANGES.map((r) => (
              <button
                key={r.key}
                type="button"
                onClick={() => setRange(r.key)}
                className={`px-3 py-1.5 rounded-xl text-[12px] font-bold cursor-pointer ${
                  range === r.key
                    ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                    : 'text-[var(--ink-secondary)]'
                }`}
              >
                {r.label}
              </button>
            ))}
          </div>
        </div>

        {svgGeometry ? (
          <div className="rounded-2xl bg-[#0b1320] p-4">
            <svg viewBox={`0 0 ${svgGeometry.W} ${svgGeometry.H}`} className="w-full h-52">
              <defs>
                <linearGradient id="fundNavGrad" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="0%" stopColor="#10b981" stopOpacity="0.35" />
                  <stop offset="100%" stopColor="#10b981" stopOpacity="0.02" />
                </linearGradient>
              </defs>
              <path d={svgGeometry.areaPath} fill="url(#fundNavGrad)" />
              <path d={svgGeometry.linePath} fill="none" stroke="#10b981" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round" />
            </svg>
            <div className="flex justify-between text-[11.5px] text-[#94a3b8] num-ltr mt-2">
              <span>{chartData.points[0]?.date.slice(0, 10)} · {chartData.points[0]?.price.toFixed(2)}</span>
              <span>
                {chartData.points[chartData.points.length - 1]?.date.slice(0, 10)} ·{' '}
                {chartData.points[chartData.points.length - 1]?.price.toFixed(2)}
              </span>
            </div>
          </div>
        ) : (
          <div className="p-6 rounded-2xl bg-[var(--bg)] border border-[var(--border)] text-center text-[13px] text-[var(--ink-muted)]">
            لا تتوفر سلسلة أسعار تاريخية كافية لهذا الصندوق حالياً.
          </div>
        )}
      </div>

      {/* Allocation Number-Line & Structured Description Sections */}
      {(parsedDesc.introParagraphs.length > 0 || parsedDesc.allocations.length > 0 || fund?.investmentStrategy) && (
        <FundPolicySection
          parsedDesc={parsedDesc}
          scenarios={scenarios}
          activeSlices={activeSlices}
          allocMode={allocMode}
          onAllocModeChange={setAllocMode}
        />
      )}

      {/* Similar Funds */}
      <FundSimilarSection startaLoaded={startaLoaded} similarFundsList={similarFundsList} />
    </div>
  );
}
