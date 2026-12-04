'use client';

import React, { use, useEffect, useMemo, useState } from 'react';
import Link from 'next/link';
import { ArrowRight, ExternalLink, FileText } from 'lucide-react';
import { apiFetch } from '@/lib/api';
import { DetailPageSkeleton } from '@/components/PageSkeleton';
import {
  computeAllocationScenarios,
  filterPriceHistoryByRange,
  matchStartaFund,
  parseFundDescription,
  type FundPricePoint,
  type FundRangeKey,
  type StartaFundSnapshot,
} from '@/lib/fund-description';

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
  const [startaHistory, setStartaHistory] = useState<Record<string, Array<[string, number]>>>({});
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
    fetch('/data/starta-funds.json')
      .then((r) => (r.ok ? r.json() : null))
      .then((d: { funds?: StartaFundSnapshot[] } | null) => {
        if (active && Array.isArray(d?.funds)) setStartaFunds(d.funds);
      })
      .catch(() => {});
    fetch('/data/starta-fund-history.json')
      .then((r) => (r.ok ? r.json() : null))
      .then((d: { history?: Record<string, Array<[string, number]>> } | null) => {
        if (active && d?.history) setStartaHistory(d.history);
      })
      .catch(() => {});
    return () => {
      active = false;
    };
  }, [slug]);

  const startaMatch = useMemo(
    () => (fund ? matchStartaFund({ slug, nameAr: fund.nameAr, displayName: fund.displayName, nameEn: fund.nameEn }, startaFunds) : null),
    [fund, slug, startaFunds]
  );

  const effectivePriceHistory = useMemo(() => {
    const byDate = new Map<string, number>();
    for (const p of fund?.priceHistory ?? []) {
      const dt = p.date ? p.date.slice(0, 10) : '';
      if (dt && typeof p.price === 'number' && p.price > 0) {
        byDate.set(dt, p.price);
      }
    }
    const histSeries = startaMatch?.slug ? startaHistory[startaMatch.slug] : undefined;
    if (Array.isArray(histSeries)) {
      for (const [dt, nav] of histSeries) {
        if (dt && typeof nav === 'number' && nav > 0) {
          byDate.set(dt.slice(0, 10), nav);
        }
      }
    }
    if (startaMatch?.latestNav != null && startaMatch.latestNav > 0 && startaMatch.lastNavDate) {
      byDate.set(startaMatch.lastNavDate.slice(0, 10), startaMatch.latestNav);
    }
    return Array.from(byDate.entries())
      .sort((a, b) => a[0].localeCompare(b[0]))
      .map(([date, price]) => ({ date, price }));
  }, [fund?.priceHistory, startaMatch, startaHistory]);

  const parsedDesc = useMemo(() => parseFundDescription(fund?.descriptionAr, slug), [fund?.descriptionAr, slug]);
  const scenarios = useMemo(
    () => computeAllocationScenarios(parsedDesc.allocations, fund?.descriptionAr),
    [parsedDesc.allocations, fund?.descriptionAr]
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

  if (loading) {
    return <DetailPageSkeleton />;
  }

  if (!fund) {
    return (
      <div className="max-w-[1040px] mx-auto px-4 py-16">
        <p className="mb-4">تعذر العثور على الصندوق المطلوب.</p>
        <Link href="/markets" className="font-bold text-[var(--accent)]">العودة للأسواق</Link>
      </div>
    );
  }

  const displayTitle = fund.displayName || fund.nameAr;
  const managerName = fund.assetManagerName || fund.assetManagerNameAr || startaMatch?.managerAr;
  const effectiveLogo = fund.logoUrl || startaMatch?.logoUrl || null;
  const effectivePrice =
    startaMatch?.latestNav != null && startaMatch.latestNav > 0
      ? startaMatch.latestNav
      : fund.currentPrice != null && fund.currentPrice > 0
      ? fund.currentPrice
      : null;
  const effectiveCurrency = fund.currency || startaMatch?.currency || 'ج.م';
  const ytdReturn = startaMatch?.returnYtd ?? computedYtd ?? startaMatch?.return1Y ?? fund.return1Y;
  const ret3M = startaMatch?.return3M ?? computed3M ?? fund.return3M;
  const ret6M = computed6M ?? fund.return6M;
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
                  {fund.typeNameAr || 'صندوق استثماري'}
                </span>
                <span className={`px-3 py-1 rounded-full text-[12px] font-bold ${fund.isIslamic ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--surface-subtle)]'}`}>
                  {fund.isIslamic ? 'متوافق شرعياً' : 'تقليدي'}
                </span>
              </div>
              <h1 className="text-2xl sm:text-3xl font-extrabold m-0">{displayTitle}</h1>
              {managerName && (
                <p className="text-[14px] text-[var(--ink-muted)] mt-1 mb-0">{managerName}</p>
              )}
            </div>
          </div>

          <div className="flex flex-wrap items-center gap-3">
            {fund.prospectusUrl && fund.prospectusUrl.trim() ? (
              <a
                href={fund.prospectusUrl}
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
            label={startaMatch?.latestNav != null && startaMatch.latestNav > 0 && startaMatch.lastNavDate ? `سعر الوثيقة (${startaMatch.lastNavDate})` : 'سعر الوثيقة'}
            val={effectivePrice != null ? `${effectivePrice.toFixed(2)} ${effectiveCurrency}` : '—'}
          />
          <MetricBox label="عائد 3 أشهر" val={ret3M != null ? `${ret3M >= 0 ? '+' : ''}${ret3M.toFixed(2)}%` : '—'} />
          <MetricBox label="عائد 6 أشهر" val={ret6M != null ? `${ret6M >= 0 ? '+' : ''}${ret6M.toFixed(2)}%` : '—'} />
          <MetricBox label="المصاريف الإدارية" val={fund.managementFee != null ? `${fund.managementFee}%` : '—'} />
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
      {(parsedDesc.introParagraphs.length > 0 || parsedDesc.allocations.length > 0 || fund.investmentStrategy) && (
        <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm flex flex-col gap-6">
          {parsedDesc.allocations.length > 0 && (() => {
            const visibleSlices = activeSlices.filter((s) => s.pct > 0);
            const modeLabel = allocMode === 'defensive' && scenarios.isFlexible ? 'توزيع التقلبات' : 'الوضع الطبيعي';
            const liveBannerText = scenarios.isFlexible
              ? allocMode === 'defensive'
                ? `وضع تقلبات السوق مفعل الآن: ${visibleSlices.map((s) => `${s.label} ${s.pct}%`).join(' • ')}`
                : `الوضع الطبيعي مفعل الآن: ${visibleSlices.map((s) => `${s.label} ${s.pct}%`).join(' • ')}`
              : null;

            return (
              <div>
                <div className="flex flex-wrap items-start justify-between gap-3 mb-3">
                  <div>
                    <h2 className="text-lg font-extrabold m-0 mb-1">حدود التوزيع الاستثماري</h2>
                    <p className="text-[13px] text-[var(--ink-muted)] m-0">
                      {scenarios.isFlexible && allocMode === 'defensive'
                        ? 'التوزيع الدفاعي المتوقع عند تقلبات السوق ضمن حدود نشرة الاكتتاب.'
                        : 'التوزيع المستهدف لأصول الصندوق وفق نشرة الاكتتاب والسياسة الاستثمارية.'}
                    </p>
                  </div>

                  {scenarios.isFlexible && (
                    <div className="inline-flex rounded-xl bg-[var(--surface-subtle)] p-1 gap-1 border border-[var(--border)]">
                      <button
                        type="button"
                        onClick={() => setAllocMode('normal')}
                        className={`px-3 py-1.5 rounded-lg text-[12px] font-bold cursor-pointer border-0 transition-colors ${
                          allocMode === 'normal'
                            ? 'bg-[var(--accent)] text-[var(--accent-fg)] shadow-sm'
                            : 'bg-transparent text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                        }`}
                      >
                        الوضع الطبيعي
                      </button>
                      <button
                        type="button"
                        onClick={() => setAllocMode('defensive')}
                        className={`px-3 py-1.5 rounded-lg text-[12px] font-bold cursor-pointer border-0 transition-colors ${
                          allocMode === 'defensive'
                            ? 'bg-[var(--accent)] text-[var(--accent-fg)] shadow-sm'
                            : 'bg-transparent text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                        }`}
                      >
                        عند تقلبات السوق
                      </button>
                    </div>
                  )}
                </div>

                {liveBannerText && (
                  <div className="mb-4 px-4 py-2.5 rounded-2xl bg-[var(--accent-soft)] border border-[var(--border)] text-[12.5px] font-semibold text-[var(--ink-secondary)] leading-relaxed">
                    {liveBannerText}
                  </div>
                )}

                {/* Compact Legend Pills for Current Mode */}
                <div className="flex flex-wrap items-center gap-2 mb-3">
                  {visibleSlices.map((slice, idx) => (
                    <div
                      key={`leg-${slice.label}-${idx}`}
                      className="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-[var(--bg)] border border-[var(--border)] text-[12px]"
                    >
                      <span className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: slice.color }} />
                      <span className="font-semibold text-[var(--ink-secondary)]">{slice.label}</span>
                      <strong className="num-ltr font-extrabold text-[var(--ink)]">{slice.pct}%</strong>
                    </div>
                  ))}
                </div>

                {/* Sleek 0% - 100% Continuous Segmented Number-Line */}
                <div className="flex h-3.5 rounded-full overflow-hidden bg-[var(--surface-subtle)] border border-[var(--border)]">
                  {visibleSlices.map((slice, idx) => (
                    <div
                      key={`${slice.label}-${idx}`}
                      style={{
                        width: `${slice.pct}%`,
                        backgroundColor: slice.color,
                      }}
                      className="h-full transition-all duration-500 border-e border-[var(--surface)]/80 last:border-e-0"
                      title={`${slice.label}: ${slice.pct}% (${slice.officialLimit})`}
                    />
                  ))}
                </div>
                <div className="flex justify-between text-[11px] text-[var(--ink-muted)] num-ltr px-0.5 mt-1.5 mb-5">
                  <span>0%</span>
                  <span>25%</span>
                  <span>50%</span>
                  <span>75%</span>
                  <span>100%</span>
                </div>

                <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
                  {visibleSlices.map((slice, idx) => (
                    <div key={`${slice.label}-${idx}`} className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-2.5">
                      <div className="flex items-center justify-between gap-2">
                        <div className="flex items-center gap-2 min-w-0">
                          <span className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: slice.color }} />
                          <strong className="text-[13.5px] leading-snug">{slice.label}</strong>
                        </div>
                        <span className="num-ltr text-[13px] font-extrabold text-[var(--accent)] shrink-0">
                          {slice.pct}%
                        </span>
                      </div>

                      {/* Animated Live Allocation Bar */}
                      <div className="relative h-1.5 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
                        <div
                          className="h-full rounded-full transition-all duration-500"
                          style={{
                            width: `${slice.pct}%`,
                            backgroundColor: slice.color,
                          }}
                        />
                      </div>

                      {slice.mergedDetails ? (
                        <div className="flex flex-col gap-1 text-[11.5px] text-[var(--ink-muted)]">
                          <span>{modeLabel}: <strong className="num-ltr text-[var(--ink)]">{slice.pct}%</strong> موزعة بين:</span>
                          {slice.mergedDetails.map((d, di) => (
                            <div key={di} className="flex items-center justify-between gap-2">
                              <span className="truncate">• {d.label}</span>
                              <strong className="num-ltr text-[var(--ink-secondary)] shrink-0">{d.officialLimit}</strong>
                            </div>
                          ))}
                        </div>
                      ) : (
                        <>
                          <div className="flex items-center justify-between gap-2 text-[11.5px] text-[var(--ink-muted)]">
                            <span>{modeLabel}: <strong className="num-ltr text-[var(--ink)]">{slice.pct}%</strong></span>
                            <span>حد النشرة: <strong className="num-ltr text-[var(--ink-secondary)]">{slice.officialLimit}</strong></span>
                          </div>
                          {slice.note && <p className="text-[11.5px] text-[var(--ink-muted)] m-0">{slice.note}</p>}
                        </>
                      )}
                    </div>
                  ))}
                </div>
              </div>
            );
          })()}

          {parsedDesc.introParagraphs.length > 0 && (
            <div className={parsedDesc.allocations.length > 0 ? 'pt-5 border-t border-[var(--border)]' : ''}>
              <h2 className="text-lg font-extrabold m-0 mb-2.5">نبذة عن الصندوق والسياسة الاستثمارية</h2>
              <div className="flex flex-col gap-2.5 text-[14.5px] text-[var(--ink-secondary)] leading-relaxed">
                {parsedDesc.introParagraphs.map((p, idx) => (
                  <p key={idx} className="m-0">{p}</p>
                ))}
              </div>
            </div>
          )}

          {parsedDesc.otherBullets.length > 0 && (
            <div className="pt-5 border-t border-[var(--border)]">
              <h3 className="text-[15.5px] font-extrabold m-0 mb-2">ضوابط وتفاصيل إضافية</h3>
              <ul className="space-y-1.5 pr-5 text-[13.5px] text-[var(--ink-secondary)] m-0">
                {parsedDesc.otherBullets.map((b, i) => (
                  <li key={i}>{b}</li>
                ))}
              </ul>
            </div>
          )}
        </div>
      )}
    </div>
  );
}

function MetricBox({ label, val }: { label: string; val: string }) {
  return (
    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
      <span className="block text-[12px] text-[var(--ink-muted)] mb-1">{label}</span>
      <strong className="num-ltr text-[17px] font-extrabold">{val}</strong>
    </div>
  );
}
