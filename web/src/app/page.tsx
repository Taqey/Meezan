'use client';

import React, { useEffect, useMemo, useRef, useState } from 'react';
import Link from 'next/link';
import gsap from 'gsap';
import { motion } from 'framer-motion';
import { ArrowLeft, ChevronLeft } from 'lucide-react';
import { apiFetch } from '@/lib/api';

type SimProfile = 'conservative' | 'balanced' | 'growth';

interface OverviewFund {
  id: number;
  slug: string;
  nameAr: string;
  displayName?: string;
  assetManagerName?: string;
  assetManagerNameAr?: string;
  managerNameAr?: string;
  typeNameAr?: string;
  category?: string;
  return1Y?: number | null;
  isIslamic?: boolean;
  shariahCompliant?: boolean;
}

interface OverviewIndex {
  code: string;
  nameAr: string;
  lastValue?: number | null;
  changePct?: number | null;
}

interface OverviewData {
  totalFunds: number;
  totalStocks: number;
  totalIndices: number;
  topFunds: OverviewFund[];
  indices: OverviewIndex[];
}

const MANIFESTO_WORDS =
  'الفلوس في مصر مش محتاجة تخمين ولا نصايح عشوائية؛ محتاجة خطة واضحة تحسبلك الكاش والقسط والشقة، وتحمي مدخراتك من التضخم بأفضل الصناديق الشرعية.'.split(' ');

export default function LandingPage() {
  const heroRef = useRef<HTMLDivElement>(null);
  const manifestoRef = useRef<HTMLElement>(null);

  const [surplus, setSurplus] = useState(25000);
  const [profile, setProfile] = useState<SimProfile>('balanced');
  const [hoveredYear, setHoveredYear] = useState<number | null>(null);
  const [litCount, setLitCount] = useState(MANIFESTO_WORDS.length);

  const [overview, setOverview] = useState<OverviewData>({
    totalFunds: 172,
    totalStocks: 261,
    totalIndices: 8,
    topFunds: [],
    indices: [],
  });

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const res = await apiFetch<OverviewData>('/api/public/overview');
        if (active && res) setOverview(res);
      } catch {
        // Fallback to existing endpoints if remote backend is pre-Phase1
        try {
          const [stats, funds, indices, stocks, snapshots] = await Promise.all([
            apiFetch<{ totalCount?: number }>('/api/funds/stats').catch(() => ({})),
            apiFetch<{ items?: OverviewFund[] }>('/api/funds?page=1&pageSize=6&sortBy=return1Y&sortDir=desc').catch(() => ({ items: [] })),
            apiFetch<OverviewIndex[]>('/api/indices').catch(() => []),
            apiFetch<{ totalCount?: number }>('/api/stocks?page=1&pageSize=1').catch(() => ({})),
            apiFetch<Array<{ code: string; value?: number | null; changePct?: number | null }>>('/api/market-snapshots').catch(() => []),
          ]);
          if (!active) return;
          const norm = (v: string) => v.replace(/\s+/g, '').toLowerCase();
          const snapMap = new Map(
            (Array.isArray(snapshots) ? snapshots : []).map((s) => [norm(s.code), s])
          );
          const mergedIndices = (Array.isArray(indices) ? indices : []).map((idx) => {
            const snap = snapMap.get(norm(idx.code));
            return {
              ...idx,
              lastValue: idx.lastValue ?? snap?.value ?? null,
              changePct: idx.changePct ?? snap?.changePct ?? null,
            };
          });
          setOverview({
            totalFunds: (stats as { totalCount?: number }).totalCount ?? 172,
            totalStocks: (stocks as { totalCount?: number }).totalCount ?? 261,
            totalIndices: mergedIndices.length || 8,
            topFunds: (funds as { items?: OverviewFund[] }).items ?? [],
            indices: mergedIndices,
          });
        } catch {
          // keep baseline defaults
        }
      }
    })();
    return () => {
      active = false;
    };
  }, []);

  // GSAP Word-Mask Hero Entrance (once on load)
  useEffect(() => {
    const prefersReduced =
      typeof window !== 'undefined' &&
      window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    if (prefersReduced || !heroRef.current) return;

    const lines = heroRef.current.querySelectorAll('.h1-mask-line');
    gsap.fromTo(
      lines,
      { yPercent: 108 },
      { yPercent: 0, duration: 0.72, stagger: 0.09, ease: 'power3.out', force3D: true, clearProps: 'transform' }
    );
  }, []);

  // Native 60fps Scroll-Lit Manifesto (zero scroll-jacking)
  useEffect(() => {
    const prefersReduced =
      typeof window !== 'undefined' &&
      window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    if (prefersReduced) {
      setLitCount(MANIFESTO_WORDS.length);
      return;
    }

    let raf = 0;
    const update = () => {
      raf = 0;
      const el = manifestoRef.current;
      if (!el) return;
      const rect = el.getBoundingClientRect();
      const vh = window.innerHeight || 900;
      const start = vh * 0.85;
      const end = vh * 0.35;
      const span = Math.max(1, rect.height + (start - end));
      const progress = Math.max(0, Math.min(1, (start - rect.top) / span));
      setLitCount(Math.max(4, Math.round(progress * MANIFESTO_WORDS.length)));
    };

    const onScroll = () => {
      if (!raf) raf = requestAnimationFrame(update);
    };

    update();
    window.addEventListener('scroll', onScroll, { passive: true });
    window.addEventListener('resize', onScroll, { passive: true });
    return () => {
      if (raf) cancelAnimationFrame(raf);
      window.removeEventListener('scroll', onScroll);
      window.removeEventListener('resize', onScroll);
    };
  }, []);

  const buckets = useMemo(() => {
    const map: Record<SimProfile, { eq: number; fi: number; gold: number; cash: number }> = {
      conservative: { eq: 15, fi: 50, gold: 20, cash: 15 },
      balanced: { eq: 40, fi: 30, gold: 20, cash: 10 },
      growth: { eq: 60, fi: 15, gold: 15, cash: 10 },
    };
    const w = map[profile];
    return [
      { key: 'eq', label: 'أسهم شرعية', pct: w.eq, amount: Math.round((surplus * w.eq) / 100), color: '#10b981' },
      { key: 'fi', label: 'نقدي وعائد يومي', pct: w.fi, amount: Math.round((surplus * w.fi) / 100), color: '#38bdf8' },
      { key: 'gold', label: 'ذهب وتحوط', pct: w.gold, amount: Math.round((surplus * w.gold) / 100), color: '#d4a14a' },
      { key: 'cash', label: 'طوارئ', pct: w.cash, amount: Math.round((surplus * w.cash) / 100), color: '#64748b' },
    ];
  }, [profile, surplus]);

  const chartPoints = useMemo(() => {
    const annual = surplus * 12;
    const rate = profile === 'growth' ? 0.28 : profile === 'balanced' ? 0.25 : 0.22;
    const pts: Array<{ year: number; label: string; planned: number; idle: number }> = [];
    let acc = 0;
    for (let y = 1; y <= 5; y++) {
      acc = (acc + annual) * (1 + rate);
      const idle = Math.round(annual * y * Math.pow(0.84, y));
      pts.push({ year: y, label: `سنة ${y}`, planned: Math.round(acc), idle });
    }
    const maxVal = Math.max(1, pts[pts.length - 1].planned);
    return pts.map((p, i) => ({
      ...p,
      x: 16 + i * 67,
      y: 74 - Math.round((p.planned / maxVal) * 58),
    }));
  }, [profile, surplus]);

  const linePath = chartPoints.map((p, i) => `${i === 0 ? 'M' : 'L'} ${p.x} ${p.y}`).join(' ');
  const areaPath = chartPoints.length
    ? `${linePath} L ${chartPoints[chartPoints.length - 1].x} 82 L ${chartPoints[0].x} 82 Z`
    : '';
  const activePoint = chartPoints.find((p) => p.year === hoveredYear) ?? chartPoints[chartPoints.length - 1];
  const idleCash5Y = chartPoints[chartPoints.length - 1]?.idle ?? 0;
  const planned5Y = chartPoints[chartPoints.length - 1]?.planned ?? 0;

  return (
    <div>
      {/* 1. Asymmetric FinTech Hero + Interactive Wealth Cockpit */}
      <section className="relative overflow-hidden border-b border-[var(--border)] py-12 lg:py-16">
        <div
          className="pointer-events-none absolute inset-0"
          aria-hidden="true"
          style={{
            background:
              'radial-gradient(640px circle at 86% 12%, var(--accent-soft), transparent 62%), radial-gradient(480px circle at 10% 85%, var(--gold-soft), transparent 60%)',
          }}
        />
        <div ref={heroRef} className="relative max-w-[1240px] mx-auto px-4 sm:px-6 grid grid-cols-1 lg:grid-cols-12 gap-10 items-center">
          <div className="lg:col-span-6">
            <h1 className="text-[clamp(32px,4.2vw,52px)] font-extrabold leading-[1.15] tracking-tight text-[var(--ink)] mb-5">
              <span className="block overflow-hidden">
                <span className="h1-mask-line block">قراراتك المالية في مصر</span>
              </span>
              <span className="block overflow-hidden text-[var(--accent)]">
                <span className="h1-mask-line block">بميزان واضح، مش تخمين</span>
              </span>
            </h1>

            <p className="text-[17px] leading-relaxed text-[var(--ink-secondary)] max-w-xl mb-7">
              رتّب ميزانيتك وطوارئك، قارن الكاش بالتقسيط وشراء الشقة بالإيجار، وتعلّم البورصة واختر أفضل الصناديق الشرعية بخطة مبنية على أرقامك.
            </p>

            <div className="flex flex-wrap gap-3 mb-7">
              <Link
                href="/assistant"
                className="inline-flex items-center gap-2 px-6 py-3 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[15px] no-underline shadow-sm transition-transform hover:-translate-y-0.5 active:scale-[0.98]"
              >
                <span>ابدأ خطتك المالية الآن</span>
                <ArrowLeft className="w-4 h-4" />
              </Link>
              <Link
                href="/markets"
                className="inline-flex items-center gap-2 px-5 py-3 rounded-full bg-[var(--surface)] border border-[var(--border-strong)] text-[var(--ink)] font-bold text-[15px] no-underline transition-transform hover:-translate-y-0.5 hover:border-[var(--accent)]"
              >
                <span>تصفح بوابة الأسواق</span>
                <ChevronLeft className="w-4 h-4" />
              </Link>
            </div>

            <div className="flex flex-wrap items-center gap-3 text-[13.5px] text-[var(--ink-muted)]">
              <span>
                <strong className="num-ltr text-[var(--ink)] text-[16px]">{overview.totalFunds}</strong> صندوق مصري
              </span>
              <span aria-hidden="true">·</span>
              <span>
                <strong className="num-ltr text-[var(--ink)] text-[16px]">{overview.totalStocks}</strong> سهم بالبورصة
              </span>
              <span aria-hidden="true">·</span>
              <span>
                <strong className="num-ltr text-[var(--ink)] text-[16px]">{overview.totalIndices}</strong> مؤشرات رسمية
              </span>
            </div>
          </div>

          {/* Interactive Obsidian Wealth Cockpit */}
          <div className="lg:col-span-6">
            <div className="rounded-3xl bg-[#0b1320] text-[#f8fafc] p-6 border border-white/10 shadow-2xl">
              <div className="flex flex-wrap items-start justify-between gap-3 mb-4">
                <div>
                  <span className="block text-[12px] text-[#94a3b8] mb-0.5">
                    صافي المحفظة المتوقع ({activePoint?.label})
                  </span>
                  <div className="num-ltr text-[28px] font-extrabold text-white">
                    {(activePoint?.planned ?? 0).toLocaleString('en-US')}{' '}
                    <span className="text-[13px] text-[#10b981]">EGP</span>
                  </div>
                </div>

                <div className="inline-flex p-1 rounded-full bg-white/10" role="group" aria-label="مستوى المخاطرة">
                  {(
                    [
                      { id: 'conservative', label: 'متحفظ' },
                      { id: 'balanced', label: 'متوازن' },
                      { id: 'growth', label: 'نمو' },
                    ] as const
                  ).map((p) => (
                    <button
                      key={p.id}
                      type="button"
                      onClick={() => setProfile(p.id)}
                      className={`relative px-3 py-1 rounded-full text-[12px] font-bold cursor-pointer transition-colors ${
                        profile === p.id ? 'text-[#052e20]' : 'text-[#cbd5e1]'
                      }`}
                    >
                      {profile === p.id && (
                        <motion.span
                          layoutId="hero-profile-pill"
                          transition={{ type: 'spring', stiffness: 380, damping: 30 }}
                          className="absolute inset-0 rounded-full bg-[#10b981]"
                        />
                      )}
                      <span className="relative z-10">{p.label}</span>
                    </button>
                  ))}
                </div>
              </div>

              {/* Interactive SVG Spline Chart */}
              <div className="mb-4" onMouseLeave={() => setHoveredYear(null)}>
                <svg viewBox="0 0 300 88" preserveAspectRatio="none" className="w-full h-[92px] block">
                  <defs>
                    <linearGradient id="cockpitGrad" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="0%" stopColor="#10b981" stopOpacity="0.38" />
                      <stop offset="100%" stopColor="#10b981" stopOpacity="0" />
                    </linearGradient>
                  </defs>
                  <path d={areaPath} fill="url(#cockpitGrad)" />
                  <path d={linePath} fill="none" stroke="#10b981" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round" />
                  {chartPoints.map((pt) => (
                    <g key={pt.year}>
                      <circle
                        cx={pt.x}
                        cy={pt.y}
                        r={hoveredYear === pt.year ? 5 : 3}
                        fill="#10b981"
                        stroke="#0b1320"
                        strokeWidth="1.5"
                      />
                      <rect
                        x={pt.x - 24}
                        y={0}
                        width={48}
                        height={88}
                        fill="transparent"
                        className="cursor-pointer"
                        onMouseEnter={() => setHoveredYear(pt.year)}
                      />
                    </g>
                  ))}
                </svg>
                <div className="flex justify-between text-[11px] text-[#94a3b8] px-1.5 mt-1">
                  {chartPoints.map((pt) => (
                    <span
                      key={pt.year}
                      className={hoveredYear === pt.year ? 'text-[#10b981] font-bold' : ''}
                    >
                      {pt.label}
                    </span>
                  ))}
                </div>
              </div>

              {/* Monthly Surplus Slider */}
              <div className="mb-4">
                <div className="flex justify-between text-[12.5px] text-[#cbd5e1] mb-1.5">
                  <span>الفائض الشهري</span>
                  <strong className="num-ltr text-white">{surplus.toLocaleString('en-US')} EGP</strong>
                </div>
                <input
                  type="range"
                  min={5000}
                  max={100000}
                  step={1000}
                  value={surplus}
                  onChange={(e) => setSurplus(Number(e.target.value))}
                  aria-label="الفائض الشهري بالجنيه المصري"
                  className="w-full accent-[#10b981] cursor-pointer"
                />
              </div>

              {/* Allocation Number-Line */}
              <div className="flex h-2.5 rounded-full overflow-hidden gap-0.5 bg-white/10 mb-3.5">
                {buckets.map((b) => (
                  <span
                    key={b.key}
                    style={{ flexGrow: b.pct, backgroundColor: b.color }}
                    className="block h-full transition-[flex-grow] duration-300"
                  />
                ))}
              </div>

              <div className="grid grid-cols-2 gap-2">
                {buckets.map((b) => (
                  <div
                    key={b.key}
                    className="flex items-center justify-between gap-2 px-3 py-2 rounded-xl bg-white/[0.06] text-[12px]"
                  >
                    <span className="inline-flex items-center gap-1.5 text-[#cbd5e1]">
                      <i className="w-2 h-2 rounded-full inline-block" style={{ backgroundColor: b.color }} />
                      {b.label}
                    </span>
                    <strong className="num-ltr text-white">{b.amount.toLocaleString('en-US')} EGP</strong>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* 2. Scroll-Lit Manifesto */}
      <section ref={manifestoRef} className="bg-[var(--surface)] border-b border-[var(--border)] py-20">
        <div className="max-w-[1240px] mx-auto px-4 sm:px-6">
          <p className="text-[clamp(24px,3.3vw,40px)] font-extrabold leading-[1.45] max-w-4xl m-0">
            {MANIFESTO_WORDS.map((word, idx) => (
              <span
                key={idx}
                className={`transition-colors duration-200 ${
                  idx < litCount ? 'text-[var(--ink)]' : 'text-[var(--ink-muted)]'
                }`}
              >
                {word}{' '}
              </span>
            ))}
          </p>
        </div>
      </section>

      {/* 3. Asymmetric Bento Grid */}
      <section className="py-16">
        <div className="max-w-[1240px] mx-auto px-4 sm:px-6">
          <h2 className="text-[clamp(24px,3vw,34px)] font-extrabold mb-7">أدوات القرار والترشيح الذكي</h2>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <Link
              href="/assistant?mode=financing"
              className="md:col-span-2 rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-6 no-underline text-inherit flex flex-col gap-3 transition-transform hover:-translate-y-0.5 hover:border-[var(--accent)]"
            >
              <div className="flex items-center justify-between gap-2">
                <h3 className="text-[19px] font-extrabold m-0">كاش vs تقسيط vs مرابحة</h3>
                <span className="px-3 py-1 rounded-full text-[11.5px] font-bold bg-[var(--good-soft)] text-[var(--good)]">
                  الفرصة البديلة
                </span>
              </div>
              <p className="text-[14.5px] text-[var(--ink-secondary)] m-0">
                تحسبلك تكلفة القسط مقارنة باستثمار الكاش في وعاء عائد يومي أو متوازن.
              </p>
              <div className="mt-auto pt-2 flex flex-col gap-2.5 text-[12.5px] font-semibold">
                <div>
                  <div className="mb-1">تقسيط 0% + استثمار الكاش</div>
                  <div className="h-2.5 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
                    <div className="h-full rounded-full bg-[var(--accent)] w-[86%]" />
                  </div>
                </div>
                <div>
                  <div className="mb-1">الدفع كاش مباشرة</div>
                  <div className="h-2.5 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
                    <div className="h-full rounded-full bg-[var(--ink-muted)] w-[62%]" />
                  </div>
                </div>
              </div>
            </Link>

            <Link
              href="/assistant?mode=realestate"
              className="rounded-2xl bg-[#0b1320] text-white border border-white/10 p-6 no-underline flex flex-col gap-3 transition-transform hover:-translate-y-0.5"
            >
              <h3 className="text-[19px] font-extrabold m-0">شراء شقة vs إيجار</h3>
              <p className="text-[14px] text-[#cbd5e1] m-0">
                مقارنة المقدم والأقساط مقابل الإيجار واستثمار الفارق على 5–15 سنة.
              </p>
              <div className="mt-auto p-3.5 rounded-xl bg-white/[0.07]">
                <span className="block text-[12px] text-[#94a3b8]">نقطة التعادل التقديرية</span>
                <strong className="num-ltr text-[22px] text-[#10b981]">8.5 Years</strong>
              </div>
            </Link>

            <Link
              href="/assistant?mode=inflation"
              className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-6 no-underline text-inherit flex flex-col gap-3 transition-transform hover:-translate-y-0.5 hover:border-[var(--accent)]"
            >
              <h3 className="text-[19px] font-extrabold m-0">حاسبة الغلا والتضخم</h3>
              <p className="text-[14px] text-[var(--ink-secondary)] m-0">
                شوف القوة الشرائية لمدخراتك بعد 5 سنين مقارنة بخطة ميزان.
              </p>
              <div className="mt-auto grid grid-cols-2 gap-2.5">
                <div className="p-3 rounded-xl bg-[var(--surface-subtle)]">
                  <small className="block text-[11.5px] text-[var(--ink-muted)]">كاش راكد</small>
                  <strong className="num-ltr text-[15px] text-[var(--bad)]">{idleCash5Y.toLocaleString('en-US')}</strong>
                </div>
                <div className="p-3 rounded-xl bg-[var(--surface-subtle)]">
                  <small className="block text-[11.5px] text-[var(--ink-muted)]">خطة ميزان</small>
                  <strong className="num-ltr text-[15px] text-[var(--good)]">{planned5Y.toLocaleString('en-US')}</strong>
                </div>
              </div>
            </Link>

            <Link
              href="/assistant"
              className="md:col-span-2 rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-6 no-underline text-inherit flex flex-col gap-3 transition-transform hover:-translate-y-0.5 hover:border-[var(--accent)]"
            >
              <div className="flex items-center justify-between gap-2">
                <h3 className="text-[19px] font-extrabold m-0">خطة حسب خبرتك: بدون ترشيح أسهم فردية</h3>
                <span className="px-3 py-1 rounded-full text-[11.5px] font-bold bg-[var(--gold-soft)] text-[var(--gold)]">
                  تخصيص ذكي
                </span>
              </div>
              <p className="text-[14.5px] text-[var(--ink-secondary)] m-0">
                المبتدئ يحصل على أفضل صندوق شرعي لكل فئة؛ والمحترف يحصل على نسب الفئات والأوزان فقط.
              </p>
              <div className="mt-auto grid grid-cols-1 sm:grid-cols-2 gap-2.5">
                <div className="p-3.5 rounded-xl bg-[var(--surface-subtle)]">
                  <strong className="block text-[14px]">مبتدئ / غير متفرغ</strong>
                  <span className="text-[12.5px] text-[var(--ink-secondary)]">ترشيح أفضل #1 صندوق في كل فئة</span>
                </div>
                <div className="p-3.5 rounded-xl bg-[var(--surface-subtle)]">
                  <strong className="block text-[14px]">مستثمر محترف</strong>
                  <span className="text-[12.5px] text-[var(--ink-secondary)]">نسب الفئات والأوزان فقط (بدون أسهم)</span>
                </div>
              </div>
            </Link>
          </div>
        </div>
      </section>

      {/* 4. Live Market Ledger */}
      <section className="py-16 bg-[var(--surface)] border-y border-[var(--border)]">
        <div className="max-w-[1240px] mx-auto px-4 sm:px-6">
          <div className="flex flex-wrap items-center justify-between gap-4 mb-6">
            <h2 className="text-[clamp(22px,2.8vw,32px)] font-extrabold m-0">المؤشرات وأعلى الصناديق أداءً الآن</h2>
            <Link
              href="/markets"
              className="inline-flex items-center gap-1.5 px-4 py-2 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] text-[13.5px] font-bold no-underline hover:border-[var(--accent)]"
            >
              <span>فتح بوابة الأسواق</span>
              <ChevronLeft className="w-4 h-4" />
            </Link>
          </div>

          {overview.indices.length > 0 && (
            <div className="flex flex-wrap gap-2.5 mb-5">
              {overview.indices
                .filter((idx) => {
                  const code = idx.code.replace(/\s+/g, '').toUpperCase();
                  return !code.includes('SECTORAL') && code !== 'EGX30TR';
                })
                .slice(0, 5)
                .map((idx) => (
                <Link
                  key={idx.code}
                  href={`/markets/indices/${idx.code}`}
                  className="inline-flex items-center gap-2.5 px-4 py-2.5 rounded-xl bg-[var(--bg)] border border-[var(--border)] no-underline hover:border-[var(--accent)]"
                >
                  <strong className="num-ltr text-[13px]">{idx.code}</strong>
                  {idx.lastValue != null && (
                    <span className="num-ltr text-[13px] text-[var(--ink-secondary)]">
                      {idx.lastValue.toLocaleString('en-US', { maximumFractionDigits: 2 })}
                    </span>
                  )}
                  {idx.changePct != null && (
                    <span
                      className={`num-ltr text-[12px] font-bold ${
                        idx.changePct >= 0 ? 'text-[var(--good)]' : 'text-[var(--bad)]'
                      }`}
                    >
                      {idx.changePct >= 0 ? '+' : ''}
                      {idx.changePct.toFixed(2)}%
                    </span>
                  )}
                </Link>
              ))}
            </div>
          )}

          {overview.topFunds.length > 0 && (
            <div className="rounded-2xl border border-[var(--border)] bg-[var(--bg)] overflow-x-auto">
              <table className="w-full border-collapse text-[14px]">
                <thead>
                  <tr className="border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)] text-start">
                    <th className="py-3.5 px-4 text-start">الصندوق</th>
                    <th className="py-3.5 px-4 text-start hidden sm:table-cell">التصنيف</th>
                    <th className="py-3.5 px-4 text-start">الشرعية</th>
                    <th className="py-3.5 px-4 text-start">العائد السنوي</th>
                    <th className="py-3.5 px-4"></th>
                  </tr>
                </thead>
                <tbody>
                  {overview.topFunds.map((f) => {
                    const islamic = Boolean(f.isIslamic ?? f.shariahCompliant);
                    return (
                      <tr key={f.id} className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]">
                        <td className="py-3.5 px-4">
                          <Link href={`/markets/funds/${f.slug}`} className="no-underline flex flex-col">
                            <strong className="text-[var(--ink)]">{f.displayName || f.nameAr}</strong>
                            <small className="text-[12px] text-[var(--ink-muted)]">
                              {f.assetManagerName || f.assetManagerNameAr || f.managerNameAr}
                            </small>
                          </Link>
                        </td>
                        <td className="py-3.5 px-4 hidden sm:table-cell">
                          <span className="px-2.5 py-1 rounded-full text-[11.5px] font-bold bg-[var(--surface-subtle)] text-[var(--ink-secondary)]">
                            {f.typeNameAr || f.category || 'صندوق'}
                          </span>
                        </td>
                        <td className="py-3.5 px-4">
                          <span
                            className={`px-2.5 py-1 rounded-full text-[11.5px] font-bold ${
                              islamic ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--surface-subtle)] text-[var(--ink-secondary)]'
                            }`}
                          >
                            {islamic ? 'شرعي' : 'تقليدي'}
                          </span>
                        </td>
                        <td className="py-3.5 px-4 num-ltr font-extrabold text-[var(--good)]">
                          {f.return1Y != null ? `+${f.return1Y.toFixed(2)}%` : '—'}
                        </td>
                        <td className="py-3.5 px-4 text-end">
                          <Link href={`/markets/funds/${f.slug}`} className="inline-grid place-items-center w-8 h-8 rounded-lg text-[var(--ink-muted)] hover:text-[var(--accent)]">
                            <ChevronLeft className="w-4 h-4" />
                          </Link>
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </section>

      {/* 5. Closing Statement */}
      <section className="py-12">
        <div className="max-w-[1240px] mx-auto px-4 sm:px-6">
          <div className="rounded-3xl bg-[#0b1320] text-white p-8 sm:p-10 flex flex-wrap items-center justify-between gap-6">
            <h2 className="text-[clamp(22px,2.8vw,32px)] font-extrabold m-0">
              ابدأ خطتك المالية في أقل من دقيقتين
            </h2>
            <Link
              href="/assistant"
              className="inline-flex items-center gap-2 px-6 py-3.5 rounded-full bg-[#10b981] text-[#052e20] font-bold text-[15px] no-underline"
            >
              <span>افتح المساعد الاقتصادي</span>
              <ArrowLeft className="w-4 h-4" />
            </Link>
          </div>
        </div>
      </section>
    </div>
  );
}
