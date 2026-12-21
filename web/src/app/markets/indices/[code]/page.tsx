'use client';

import React, { use, useEffect, useMemo, useState } from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { ArrowRight } from 'lucide-react';
import { apiFetch, fetchStaticJson } from '@/lib/api';
import { MarketTreemap } from '@/components/MarketTreemap';
import { SortMenu } from '@/components/MarketControls';
import { StockLogo } from '@/components/StockLogo';
import { PageTransition, ScrollReveal } from '@/components/motion/MeezanMotion';
import { resolveEffectiveStockChangePct } from '@/lib/otc-stocks';
import type { TreemapItem } from '@/lib/treemap';
import type { SortDir } from '@/lib/stock-valuation';

interface ConstituentRow {
  ticker: string;
  nameAr?: string;
  weight?: number | null;
  closingPrice?: number | null;
  closePrice?: number | null;
  changePct?: number | null;
  marketCap?: number | null;
  shariahStatus?: string;
}

interface StockChangeLite {
  ticker: string;
  nameAr?: string;
  changePct?: number | null;
  closingPrice?: number | null;
  marketCap?: number | null;
}

function formatMarketCap(val: number | null | undefined): string | null {
  if (val == null || !Number.isFinite(val) || val <= 0) return null;
  if (val >= 1e9) return `${(val / 1e9).toFixed(1)} مليار`;
  if (val >= 1e6) return `${(val / 1e6).toFixed(0)} مليون`;
  return val.toLocaleString('en-US', { maximumFractionDigits: 0 });
}

export default function IndexDetailPage({ params }: { params: Promise<{ code: string }> }) {
  const { code: rawCode } = use(params);
  // Next hands params URL-encoded (e.g. "EGX%2033"); decode once so we don't double-encode below.
  const code = (() => {
    try {
      return decodeURIComponent(rawCode);
    } catch {
      return rawCode;
    }
  })();
  const [items, setItems] = useState<ConstituentRow[]>([]);
  const [stockMap, setStockMap] = useState<Record<string, StockChangeLite>>({});
  const [dailyChangeMap, setDailyChangeMap] = useState<Record<string, number>>({});
  const [tvLiveMap, setTvLiveMap] = useState<
    Record<
      string,
      { price?: number | null; changePct?: number | null; marketCap?: number | null; hasLogo?: boolean }
    >
  >({});
  const [sortField, setSortField] = useState<'changePct' | 'weight'>('changePct');
  const [sortDir, setSortDir] = useState<SortDir>('desc');
  const [loading, setLoading] = useState(true);
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    let active = true;
    setLoading(true);
    setFailed(false);
    (async () => {
      try {
        const [res, p1, p2, p3, chgRes, tvRes] = await Promise.all([
          apiFetch<{ items?: ConstituentRow[] }>(
            `/api/indices/${encodeURIComponent(code)}/constituents?page=1&pageSize=100`
          ),
          apiFetch<{ items?: StockChangeLite[] }>('/api/stocks?page=1&pageSize=100').catch(() => ({ items: [] })),
          apiFetch<{ items?: StockChangeLite[] }>('/api/stocks?page=2&pageSize=100').catch(() => ({ items: [] })),
          apiFetch<{ items?: StockChangeLite[] }>('/api/stocks?page=3&pageSize=100').catch(() => ({ items: [] })),
          fetchStaticJson<{ changes?: Record<string, number> }>('/data/stock-daily-changes.json').catch(() => null),
          fetchStaticJson<{
            stocks?: Record<
              string,
              { price?: number | null; changePct?: number | null; marketCap?: number | null; hasLogo?: boolean }
            >;
          }>('/data/tv-live-quotes.json').catch(() => null),
        ]);
        if (!active) return;
        const map: Record<string, StockChangeLite> = {};
        for (const s of [...(p1.items ?? []), ...(p2.items ?? []), ...(p3.items ?? [])]) {
          map[s.ticker.toUpperCase()] = s;
        }
        setStockMap(map);
        if (chgRes?.changes) setDailyChangeMap(chgRes.changes);
        if (tvRes?.stocks) setTvLiveMap(tvRes.stocks);
        setItems(res?.items ?? []);
      } catch {
        if (active) setFailed(true);
      } finally {
        if (active) setLoading(false);
      }
    })();
    return () => {
      active = false;
    };
  }, [code]);

  const enrichedItems = useMemo(() => {
    const mult = sortDir === 'asc' ? 1 : -1;
    return items
      .map((row) => {
        const key = row.ticker.toUpperCase();
        const stk = stockMap[key];
        const tv = tvLiveMap[key];
        const price = row.closingPrice ?? row.closePrice ?? stk?.closingPrice ?? tv?.price ?? null;
        const rawChangePct = row.changePct ?? stk?.changePct ?? tv?.changePct ?? dailyChangeMap[key] ?? null;
        const changePct = resolveEffectiveStockChangePct(row.ticker, rawChangePct);
        const marketCap = row.marketCap ?? stk?.marketCap ?? tv?.marketCap ?? null;
        return {
          ...row,
          nameAr: row.nameAr || stk?.nameAr || row.ticker,
          effPrice: price,
          effChangePct: changePct,
          effMarketCap: marketCap,
        };
      })
      .sort((a, b) => {
        const va = sortField === 'changePct' ? a.effChangePct : a.weight ?? null;
        const vb = sortField === 'changePct' ? b.effChangePct : b.weight ?? null;
        if (va == null && vb == null) return 0;
        if (va == null) return 1;
        if (vb == null) return -1;
        return (va - vb) * mult;
      });
  }, [items, stockMap, dailyChangeMap, sortField, sortDir]);

  const treemapItems = useMemo<TreemapItem[]>(() => {
    return enrichedItems.map((row) => {
      const cap = row.effMarketCap;
      const capLabel = formatMarketCap(cap);
      return {
        id: `idx-detail-${row.ticker}`,
        label: row.nameAr || row.ticker,
        sublabel: row.ticker,
        value: cap != null && cap > 0 ? cap : row.weight != null && row.weight > 0 ? row.weight : 1,
        changePct: row.effChangePct,
        badge:
          row.weight != null
            ? `${capLabel ? `${capLabel} • ` : ''}الوزن ${row.weight.toFixed(1)}%`
            : capLabel
            ? capLabel
            : row.effPrice != null
            ? `${row.effPrice.toFixed(2)} ج.م`
            : undefined,
        href: `/markets/stocks/${row.ticker}`,
      };
    });
  }, [enrichedItems, stockMap]);

  return (
    <PageTransition className="max-w-[1040px] mx-auto px-4 sm:px-6 py-9">
      <Link href="/markets" className="inline-flex items-center gap-1.5 text-[13.5px] font-bold text-[var(--ink-muted)] no-underline mb-5 hover:text-[var(--accent)]">
        <ArrowRight className="w-4 h-4" />
        <span>العودة لبوابة الأسواق</span>
      </Link>

      <div className="flex flex-wrap items-center justify-between gap-3 mb-6">
        <h1 className="text-2xl sm:text-3xl font-extrabold m-0 num-ltr">{code.toUpperCase()} — مكونات المؤشر</h1>
        <SortMenu
          field={sortField}
          dir={sortDir}
          options={[
            { value: 'changePct', label: 'الأعلى صعوداً' },
            { value: 'weight', label: 'الوزن في المؤشر' },
          ]}
          onChangeField={setSortField}
          onToggleDir={() => setSortDir((d) => (d === 'desc' ? 'asc' : 'desc'))}
        />
      </div>

      <div className="mb-6">
        <MarketTreemap
          loading={loading}
          items={treemapItems}
          layoutKey={`idx-page-${code}-${treemapItems.length}`}
          title="الخريطة الحرارية لمكونات المؤشر"
          subtitle="حجم كل مربع يمثل وزن السهم في المؤشر، واللون يمثل نسبة التغير اليومي"
          emptyMessage={failed ? 'تعذر تحميل مكونات المؤشر، حاول مرة أخرى.' : 'لا توجد مكونات لهذا المؤشر.'}
          heightClass="h-[360px] sm:h-[440px]"
        />
      </div>

      <ScrollReveal className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] overflow-x-auto">
        <table className="w-full border-collapse text-[13.5px]">
          <thead>
            <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
              <th className="py-3 px-4 text-start">السهم</th>
              <th className="py-3 px-4 text-start">الرمز</th>
              <th className="py-3 px-4 text-start">السعر</th>
              <th className="py-3 px-4 text-start">التغير %</th>
              <th className="py-3 px-4 text-start">الوزن</th>
            </tr>
          </thead>
          <motion.tbody
            key={`idx-tbl-${loading ? 'sk' : 'data'}-${sortField}:${sortDir}-${enrichedItems.length}`}
            initial={{ opacity: 0, y: 12 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.28, ease: [0.16, 1, 0.3, 1] }}
          >
            {loading &&
              Array.from({ length: 8 }).map((_, i) => (
                <motion.tr
                  key={`sk-${i}`}
                  initial={{ opacity: 0, y: 10 }}
                  animate={{ opacity: 1, y: 0 }}
                  transition={{ duration: 0.24, delay: i * 0.032, ease: [0.16, 1, 0.3, 1] }}
                  className="border-b border-[var(--border)] last:border-b-0"
                >
                  {[40, 14, 14, 14, 14].map((w, j) => (
                    <td key={j} className="py-3.5 px-4">
                      <div className="h-4 rounded-lg bg-[var(--surface-subtle)] animate-pulse" style={{ width: `${w * 2}%`, maxWidth: '100%' }} />
                    </td>
                  ))}
                </motion.tr>
              ))}
            {!loading &&
              enrichedItems.map((row) => (
                <tr key={row.ticker} className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]">
                  <td className="py-3 px-4">
                    <Link href={`/markets/stocks/${row.ticker}`} className="inline-flex items-center gap-2.5 font-bold text-[var(--ink)] no-underline hover:text-[var(--accent)]">
                      <StockLogo
                        ticker={row.ticker}
                        hasLogo={tvLiveMap[row.ticker.toUpperCase()]?.hasLogo ?? true}
                        size={28}
                      />
                      <span>{row.nameAr}</span>
                    </Link>
                  </td>
                  <td className="py-3 px-4 num-ltr font-bold">{row.ticker}</td>
                  <td className="py-3 px-4 num-ltr">{row.effPrice != null ? row.effPrice.toFixed(2) : '—'}</td>
                  <td
                    className={`py-3 px-4 num-ltr font-extrabold ${
                      row.effChangePct != null && row.effChangePct > 0
                        ? 'text-[var(--good)]'
                        : row.effChangePct != null && row.effChangePct < 0
                        ? 'text-[var(--bad)]'
                        : 'text-[var(--ink-muted)]'
                    }`}
                  >
                    {row.effChangePct != null
                      ? `${row.effChangePct > 0 ? '+' : ''}${row.effChangePct.toFixed(2)}%`
                      : '—'}
                  </td>
                  <td className="py-3 px-4 num-ltr">{row.weight != null ? `${row.weight.toFixed(2)}%` : '—'}</td>
                </tr>
              ))}
            {!loading && enrichedItems.length === 0 && (
              <tr>
                <td colSpan={5} className="py-8 px-4 text-center text-[var(--ink-muted)]">
                  {failed ? 'تعذر تحميل مكونات المؤشر، حاول مرة أخرى.' : 'لا توجد مكونات لهذا المؤشر.'}
                </td>
              </tr>
            )}
          </motion.tbody>
        </table>
      </ScrollReveal>
    </PageTransition>
  );
}
