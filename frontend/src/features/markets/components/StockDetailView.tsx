'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { ChevronRight } from 'lucide-react';
import { AppPromoBanner } from '@/components/ui/AppPromoBanner';
import { Num } from '@/components/ui/Num';
import { SiteFooter } from '@/components/ui/SiteFooter';
import { SiteHeader } from '@/components/ui/SiteHeader';
import { useStockDetail } from '../hooks/useStockDetail';
import { formatIndexLabel } from '../lib/formatIndexLabel';
import {
  formatCompactEgp,
  formatPrice,
  formatSignedPct,
  getChangeTone,
} from '../lib/formatMarketNumber';
import { AssetAvatar } from './AssetAvatar';
import { MarketSkeleton } from './MarketSkeleton';
import { PriceChartSvg } from './PriceChartSvg';
import { ShariahDrawer } from './ShariahDrawer';

export interface StockDetailViewProps {
  ticker: string;
}

const SHARIAH_BADGE = {
  compliant: {
    label: 'متوافق شرعياً',
    className: 'bg-[#E6F7F0] text-[#0A6B4C] border-[#10B981]/40',
  },
  nonCompliant: {
    label: 'غير متوافق شرعياً',
    className: 'bg-[#FFEBE8] text-[#D93829] border-[#FF5B47]/40',
  },
  unknown: {
    label: 'مفيش حكم كفاية',
    className: 'bg-[#EFF5F1] text-[#06150F]/75 border-[#C4D3CB]',
  },
} as const;

export function StockDetailView({ ticker }: StockDetailViewProps) {
  const {
    stock,
    loading,
    error,
    range,
    setRange,
    chart,
    chartLoading,
    shariahReport,
    shariahLoading,
    loadShariahReport,
    retry,
  } = useStockDetail(ticker);
  const [drawerOpen, setDrawerOpen] = useState(false);

  const openShariahDrawer = () => {
    setDrawerOpen(true);
    if (!stock?.hasBoard) {
      loadShariahReport();
    }
  };

  const tone = getChangeTone(stock?.changePct);

  return (
    <div className="min-h-screen bg-white text-[#06150F]">
      <SiteHeader active="markets" />

      <main className="pb-16 pt-6">
        <div className="meezan-wrap space-y-6">
          <nav aria-label="مسار التنقل" className="text-[14px] font-medium text-[#06150F]/65">
            <Link
              href="/markets"
              className="inline-flex min-h-[40px] items-center gap-1 hover:text-[#06281E]"
            >
              <ChevronRight size={16} aria-hidden="true" />
              <span>العودة إلى الأسواق</span>
            </Link>
          </nav>

          {loading ? (
            <MarketSkeleton rows={6} label={`جاري تحميل بيانات سهم ${ticker}...`} />
          ) : error || !stock ? (
            <div className="rounded-[28px] border border-[#FF5B47]/40 bg-[#FFF5F4] p-8 text-center">
              <p className="text-[17px] font-medium text-[#06150F]">
                {error ?? 'لم يتم العثور على هذا السهم.'}
              </p>
              <button
                type="button"
                onClick={retry}
                className="mt-4 inline-flex min-h-[44px] items-center justify-center rounded-full bg-[#06281E] px-6 text-[15px] font-semibold text-white"
              >
                إعادة المحاولة
              </button>
            </div>
          ) : (
            <>
              <section className="rounded-[32px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-6 sm:p-8">
                <div className="flex flex-col justify-between gap-6 md:flex-row md:items-start">
                  <div className="flex items-start gap-4">
                    <AssetAvatar
                      kind="stock"
                      code={stock.ticker}
                      name={stock.name}
                      logo={stock.logo}
                      size="lg"
                    />
                    <div className="space-y-2">
                      <div className="flex flex-wrap items-center gap-2">
                        <h1 className="font-heading text-[26px] font-semibold leading-snug text-[#06150F] sm:text-[34px]">
                          {stock.name}
                        </h1>
                        <span className="rounded-full bg-white px-3 py-1 text-[14px] font-semibold text-[#06281E]">
                          <Num>{stock.ticker}</Num>
                        </span>
                      </div>
                      <div className="flex flex-wrap items-center gap-2 text-[14px] text-[#06150F]/70">
                        {stock.sector && <span>{stock.sector}</span>}
                        {stock.indices.length > 0 && (
                          <span>
                            · {stock.indices.map((ix) => formatIndexLabel(ix)).join(' · ')}
                          </span>
                        )}
                      </div>
                      <div className="pt-1">
                        <button
                          type="button"
                          onClick={openShariahDrawer}
                          className={`inline-flex min-h-[40px] items-center gap-2 rounded-full border px-4 text-[14px] font-semibold transition-opacity hover:opacity-85 ${
                            SHARIAH_BADGE[stock.shariah].className
                          }`}
                        >
                          <span>{SHARIAH_BADGE[stock.shariah].label}</span>
                          <span className="underline underline-offset-4">عرض المصادر</span>
                        </button>
                      </div>
                    </div>
                  </div>

                  <div className="text-start md:text-end">
                    <Num className="block font-heading text-[34px] font-semibold text-[#06150F] sm:text-[42px]">
                      {formatPrice(stock.price)} ج.م
                    </Num>
                    {stock.changePct !== undefined && (
                      <Num
                        className={`mt-1 block text-[18px] font-semibold ${
                          tone === 'positive'
                            ? 'text-[#0A6B4C]'
                            : tone === 'negative'
                              ? 'text-[#D93829]'
                              : 'text-[#06150F]/65'
                        }`}
                      >
                        {formatSignedPct(stock.changePct)}
                      </Num>
                    )}
                    {(stock.low !== undefined || stock.high !== undefined) && (
                      <p className="mt-2 text-[13px] text-[#06150F]/65">
                        مدى اليوم: <Num>{formatPrice(stock.low)}</Num> —{' '}
                        <Num>{formatPrice(stock.high)}</Num>
                      </p>
                    )}
                  </div>
                </div>
              </section>

              {stock.chartRanges.length > 0 && (
                <PriceChartSvg
                  chart={chart}
                  loading={chartLoading}
                  ranges={stock.chartRanges}
                  selectedRange={range}
                  onSelectRange={setRange}
                />
              )}

              {stock.fair.length > 0 && (
                <section className="space-y-3">
                  <h2 className="font-heading text-[22px] font-semibold text-[#06150F]">
                    القيمة العادلة التقديرية
                  </h2>
                  <div className="grid gap-4 sm:grid-cols-2">
                    {stock.fair.map((fv) => {
                      const undervalued = fv.gapPct > 0;
                      return (
                        <article
                          key={fv.method}
                          className="rounded-[28px] border border-[#C4D3CB]/80 bg-white p-6"
                        >
                          <div className="flex items-center justify-between gap-2">
                            <h3 className="font-heading text-[17px] font-semibold text-[#06150F]">
                              {fv.method === 'peg'
                                ? 'القيمة العادلة بمعامل النمو (PEG)'
                                : 'القيمة العادلة لجراهام (Graham)'}
                            </h3>
                            <span
                              className={`rounded-full px-3 py-1 text-[13px] font-semibold ${
                                undervalued
                                  ? 'bg-[#E6F7F0] text-[#0A6B4C]'
                                  : 'bg-[#FFEBE8] text-[#D93829]'
                              }`}
                            >
                              <Num>{formatSignedPct(fv.gapPct, 1)}</Num>
                            </span>
                          </div>
                          <Num className="mt-3 block font-heading text-[30px] font-semibold text-[#06281E]">
                            {formatPrice(fv.value)} ج.م
                          </Num>
                          {fv.method === 'peg' && fv.growthPct !== undefined && (
                            <p className="mt-2 text-[14px] text-[#06150F]/65">
                              بافتراض نمو أرباح سنوي <Num>{formatPrice(fv.growthPct, 1)}%</Num>
                            </p>
                          )}
                          {fv.method === 'graham' && stock.isFinancial && (
                            <p className="mt-2 text-[13px] text-[#B45309]">
                              ملحوظة: معادلة جراهام لا تناسب البنوك والشركات المالية بشكل دقيق.
                            </p>
                          )}
                        </article>
                      );
                    })}
                  </div>
                </section>
              )}

              <section className="space-y-3">
                <h2 className="font-heading text-[22px] font-semibold text-[#06150F]">
                  المؤشرات المالية الأساسية
                </h2>
                <div className="grid grid-cols-2 gap-3 sm:grid-cols-4">
                  {[
                    { label: 'مضاعف الربحية P/E', value: formatPrice(stock.pe, 2) },
                    { label: 'مضاعف القيمة الدفترية P/B', value: formatPrice(stock.pb, 2) },
                    { label: 'معامل النمو PEG', value: formatPrice(stock.peg, 2) },
                    { label: 'ربحية السهم EPS', value: formatPrice(stock.eps, 2) },
                    { label: 'القيمة الدفترية BVPS', value: formatPrice(stock.bvps, 2) },
                    { label: 'القيمة السوقية', value: formatCompactEgp(stock.marketCap) },
                    {
                      label: 'نمو الأرباح',
                      value:
                        stock.earningsGrowth !== undefined
                          ? formatSignedPct(stock.earningsGrowth, 1)
                          : '—',
                    },
                    {
                      label: 'نمو الإيرادات',
                      value:
                        stock.revenueGrowth !== undefined
                          ? formatSignedPct(stock.revenueGrowth, 1)
                          : '—',
                    },
                  ].map((metric) => (
                    <div
                      key={metric.label}
                      className="rounded-[22px] border border-[#C4D3CB]/70 bg-[#EFF5F1]/60 p-4"
                    >
                      <span className="block text-[13px] text-[#06150F]/65">{metric.label}</span>
                      <Num className="mt-1.5 block font-heading text-[20px] font-semibold text-[#06150F]">
                        {metric.value}
                      </Num>
                    </div>
                  ))}
                </div>
              </section>

              {stock.levels && (
                <section className="space-y-3">
                  <h2 className="font-heading text-[22px] font-semibold text-[#06150F]">
                    مستويات الدعم والمقاومة اليومية
                  </h2>
                  <div className="grid grid-cols-2 gap-3 sm:grid-cols-5">
                    {[
                      { label: 'دعم ثاني S2', val: stock.levels.s2, tone: 'text-[#0A6B4C]' },
                      { label: 'دعم أول S1', val: stock.levels.s1, tone: 'text-[#0A6B4C]' },
                      { label: 'نقطة الارتكاز', val: stock.levels.pivot, tone: 'text-[#06150F]' },
                      { label: 'مقاومة أولى R1', val: stock.levels.r1, tone: 'text-[#D93829]' },
                      { label: 'مقاومة ثانية R2', val: stock.levels.r2, tone: 'text-[#D93829]' },
                    ].map((lvl) => (
                      <div
                        key={lvl.label}
                        className="rounded-[20px] border border-[#C4D3CB]/70 bg-white p-4 text-center"
                      >
                        <span className="block text-[13px] text-[#06150F]/65">{lvl.label}</span>
                        <Num className={`mt-1 block font-heading text-[20px] font-semibold ${lvl.tone}`}>
                          {formatPrice(lvl.val)}
                        </Num>
                      </div>
                    ))}
                  </div>
                </section>
              )}

              {stock.dividends && stock.dividends.length > 0 && (
                <section className="space-y-3">
                  <h2 className="font-heading text-[22px] font-semibold text-[#06150F]">
                    توزيعات الأرباح النقدية
                  </h2>
                  <div className="overflow-hidden rounded-[24px] border border-[#C4D3CB]/80 bg-white">
                    <table className="w-full text-start text-[15px]">
                      <thead>
                        <tr className="border-b border-[#C4D3CB]/60 bg-[#EFF5F1]/70 text-[13px] text-[#06150F]/70">
                          <th className="px-5 py-3 text-start font-semibold">تاريخ الاستحقاق (Ex-Date)</th>
                          <th className="px-5 py-3 text-end font-semibold">القيمة للسهم</th>
                          <th className="px-5 py-3 text-end font-semibold">تاريخ الصرف</th>
                          <th className="px-5 py-3 text-end font-semibold">العائد</th>
                        </tr>
                      </thead>
                      <tbody className="divide-y divide-[#C4D3CB]/50">
                        {stock.dividends.map((div, i) => (
                          <tr key={`${div.exDay}-${i}`}>
                            <td className="px-5 py-3.5 font-medium">
                              <Num>{div.exDay}</Num>
                            </td>
                            <td className="px-5 py-3.5 text-end font-semibold text-[#06281E]">
                              <Num>{formatPrice(div.amount)} ج.م</Num>
                            </td>
                            <td className="px-5 py-3.5 text-end text-[#06150F]/70">
                              <Num>{div.paidOn ?? '—'}</Num>
                            </td>
                            <td className="px-5 py-3.5 text-end font-semibold text-[#0A6B4C]">
                              <Num>
                                {div.yieldPct !== undefined ? `${formatPrice(div.yieldPct, 1)}%` : '—'}
                              </Num>
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </section>
              )}

              <p className="rounded-[20px] bg-[#EFF5F1] px-5 py-4 text-[14px] leading-relaxed text-[#06150F]/75">
                إخلاء مسؤولية (الهيئة العامة للرقابة المالية): الأرقام والقيم العادلة والحكم
                الشرعي أدوات تحليل ومساعدة فقط وليست توصية بشراء أو بيع هذا السهم.
              </p>

              <AppPromoBanner
                title="استلم تنبيه فوري لما السهم ينزل تحت القيمة العادلة"
                subtitle="أضف السهم للمفضلة في تطبيق ميزان، وتابع توزيعات الأرباح وتغيّر الحكم الشرعي ومبسّط المحفظة من مكان واحد."
              />

              <ShariahDrawer
                open={drawerOpen}
                onClose={() => setDrawerOpen(false)}
                stockName={stock.name}
                ticker={stock.ticker}
                state={stock.shariah}
                hasBoard={stock.hasBoard}
                report={shariahReport}
                loading={shariahLoading}
              />
            </>
          )}
        </div>
      </main>

      <SiteFooter />
    </div>
  );
}
