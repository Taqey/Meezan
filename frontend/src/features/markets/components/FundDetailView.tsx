'use client';

import React from 'react';
import Link from 'next/link';
import { ChevronRight, ExternalLink } from 'lucide-react';
import { AppPromoBanner } from '@/components/ui/AppPromoBanner';
import { Num } from '@/components/ui/Num';
import { SiteFooter } from '@/components/ui/SiteFooter';
import { SiteHeader } from '@/components/ui/SiteHeader';
import { useFundDetail } from '../hooks/useFundDetail';
import { formatPrice, formatSignedPct, getChangeTone } from '../lib/formatMarketNumber';
import { isSectorFund } from '../lib/isSectorFund';
import { AssetAvatar } from './AssetAvatar';
import { MarketSkeleton } from './MarketSkeleton';
import { PriceChartSvg } from './PriceChartSvg';
import { SectorFundDisclaimer } from './SectorFundDisclaimer';

export interface FundDetailViewProps {
  code: string;
}

export function FundDetailView({ code }: FundDetailViewProps) {
  const { fund, about, loading, error, range, setRange, chart, chartLoading, retry } =
    useFundDetail(code);

  const sectorFlag = fund ? isSectorFund(fund.category) : false;
  const ytdTone = getChangeTone(fund?.returnYtd);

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
            <MarketSkeleton rows={6} label={`جاري تحميل بيانات الصندوق ${code}...`} />
          ) : error || !fund ? (
            <div className="rounded-[28px] border border-[#FF5B47]/40 bg-[#FFF5F4] p-8 text-center">
              <p className="text-[17px] font-medium text-[#06150F]">
                {error ?? 'لم يتم العثور على هذا الصندوق.'}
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
              {sectorFlag && <SectorFundDisclaimer />}

              <section className="rounded-[32px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-6 sm:p-8">
                <div className="flex flex-col justify-between gap-6 md:flex-row md:items-start">
                  <div className="flex items-start gap-4">
                    <AssetAvatar
                      kind="fund"
                      code={fund.code}
                      name={fund.name}
                      logo={fund.logo}
                      size="lg"
                    />
                    <div className="space-y-2">
                      <div className="flex flex-wrap items-center gap-2">
                        <h1 className="font-heading text-[26px] font-semibold leading-snug text-[#06150F] sm:text-[32px]">
                          {fund.name}
                        </h1>
                        <span className="rounded-full bg-white px-3 py-1 text-[14px] font-semibold text-[#06281E]">
                          <Num>{fund.code}</Num>
                        </span>
                      </div>
                      <div className="flex flex-wrap items-center gap-2 text-[14px] text-[#06150F]/70">
                        <span>{fund.category}</span>
                        <span>· {fund.manager}</span>
                        <span>· العملة: {fund.currency}</span>
                      </div>
                      {fund.isShariah && (
                        <div className="pt-1">
                          <span className="inline-flex min-h-[34px] items-center rounded-full border border-[#10B981]/40 bg-[#E6F7F0] px-3.5 text-[13px] font-semibold text-[#0A6B4C]">
                            صندوق متوافق مع الضوابط الشرعية
                          </span>
                        </div>
                      )}
                    </div>
                  </div>

                  <div className="text-start md:text-end">
                    <Num className="block font-heading text-[34px] font-semibold text-[#06150F] sm:text-[40px]">
                      {formatPrice(fund.price)} {fund.currency}
                    </Num>
                    {fund.priceOn && (
                      <p className="mt-1 text-[13px] text-[#06150F]/65">
                        سعر الوثيقة بتاريخ <Num>{fund.priceOn}</Num>
                      </p>
                    )}
                    <div className="mt-2 flex flex-wrap items-center gap-3 md:justify-end">
                      {fund.returnYtd !== undefined && (
                        <span className="text-[15px] font-semibold">
                          عائد السنة:{' '}
                          <Num
                            className={
                              ytdTone === 'positive'
                                ? 'text-[#0A6B4C]'
                                : ytdTone === 'negative'
                                  ? 'text-[#B42318]'
                                  : 'text-[#06150F]'
                            }
                          >
                            {formatSignedPct(fund.returnYtd)}
                          </Num>
                        </span>
                      )}
                      {fund.fee !== undefined && (
                        <span className="text-[14px] text-[#06150F]/70">
                          مصاريف الإدارة: <Num className="font-semibold">{formatPrice(fund.fee, 2)}%</Num>
                        </span>
                      )}
                    </div>
                  </div>
                </div>
              </section>

              {fund.chartRanges.length > 0 && (
                <PriceChartSvg
                  chart={chart}
                  loading={chartLoading}
                  ranges={fund.chartRanges}
                  selectedRange={range}
                  onSelectRange={setRange}
                  unitLabel={fund.currency}
                />
              )}

              {about && (
                <div className="grid gap-6 lg:grid-cols-3">
                  <div className="space-y-6 lg:col-span-2">
                    {about.description && (
                      <section className="rounded-[28px] border border-[#C4D3CB]/80 bg-white p-6">
                        <h2 className="font-heading text-[20px] font-semibold text-[#06150F]">
                          عن الصندوق
                        </h2>
                        <div className="mt-3 space-y-3 text-[16px] leading-relaxed text-[#06150F]/80">
                          {about.description.split(/\n\s*\n/).map((para, i) => (
                            <p key={i}>{para}</p>
                          ))}
                        </div>
                      </section>
                    )}

                    {about.limits.length > 0 && (
                      <section className="rounded-[28px] border border-[#C4D3CB]/80 bg-white p-6">
                        <h2 className="font-heading text-[20px] font-semibold text-[#06150F]">
                          حدود الاستثمار حسب نشرة الاكتتاب
                        </h2>
                        <div className="mt-4 space-y-4">
                          {about.limits.map((lim, i) => (
                            <div key={`${lim.name}-${i}`} className="space-y-1.5">
                              <div className="flex items-center justify-between gap-3 text-[15px]">
                                <span className="min-w-0 font-semibold text-[#06150F]">
                                  {lim.name}
                                  {lim.isDefensive && (
                                    <span className="ms-2 rounded-full bg-[#EFF5F1] px-2.5 py-0.5 text-[12px] text-[#0A6B4C]">
                                      دفاعي
                                    </span>
                                  )}
                                </span>
                                <Num className="shrink-0 text-[14px] font-semibold text-[#06281E]">
                                  {lim.min}% — {lim.max}%
                                </Num>
                              </div>
                              <div className="relative h-2.5 overflow-hidden rounded-full bg-[#EFF5F1]">
                                <div
                                  className="absolute inset-y-0 rounded-full bg-[#10B981]"
                                  style={{
                                    left: `${Math.max(0, Math.min(100, lim.min))}%`,
                                    width: `${Math.max(4, Math.min(100, lim.max - lim.min))}%`,
                                  }}
                                />
                              </div>
                              {lim.note && (
                                <p className="text-[13px] text-[#06150F]/65">{lim.note}</p>
                              )}
                            </div>
                          ))}
                        </div>
                      </section>
                    )}

                    {about.rules.length > 0 && (
                      <section className="rounded-[28px] border border-[#C4D3CB]/80 bg-white p-6">
                        <h2 className="font-heading text-[20px] font-semibold text-[#06150F]">
                          ضوابط إضافية
                        </h2>
                        <ul className="mt-3 list-disc space-y-2 ps-5 text-[15px] text-[#06150F]/80">
                          {about.rules.map((rule, i) => (
                            <li key={i}>{rule}</li>
                          ))}
                        </ul>
                      </section>
                    )}
                  </div>

                  <div className="space-y-6">
                    {about.documents.length > 0 && (
                      <section className="rounded-[28px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-6">
                        <h2 className="font-heading text-[18px] font-semibold text-[#06150F]">
                          نشرة الاكتتاب والمستندات
                        </h2>
                        <ul className="mt-3 space-y-2.5">
                          {about.documents.map((doc, i) => (
                            <li key={`${doc.url}-${i}`}>
                              <a
                                href={doc.url}
                                target="_blank"
                                rel="noopener noreferrer"
                                className="flex min-h-[46px] items-center justify-between gap-2 rounded-[16px] bg-white px-4 py-2.5 text-[15px] font-semibold text-[#06281E] transition-colors hover:bg-[#E5F0E9]"
                              >
                                <span>{doc.name || 'نشرة الاكتتاب الرسمية'}</span>
                                <ExternalLink size={16} aria-hidden="true" />
                              </a>
                            </li>
                          ))}
                        </ul>
                      </section>
                    )}

                    {about.similar.length > 0 && (
                      <section className="rounded-[28px] border border-[#C4D3CB]/80 bg-white p-6">
                        <h2 className="font-heading text-[18px] font-semibold text-[#06150F]">
                          صناديق مشابهة من نفس النوع
                        </h2>
                        <ul className="mt-3 divide-y divide-[#C4D3CB]/60">
                          {about.similar.map((sim) => (
                            <li key={sim.code}>
                              <Link
                                href={`/markets/funds/${encodeURIComponent(sim.code)}`}
                                className="flex items-center justify-between gap-3 py-3 transition-colors hover:text-[#0A6B4C]"
                              >
                                <div className="min-w-0">
                                  <p className="truncate font-semibold text-[#06150F]">{sim.name}</p>
                                  <p className="text-[12px] text-[#06150F]/65">
                                    <Num>{sim.code}</Num>
                                  </p>
                                </div>
                                {sim.returnYtd !== undefined && (
                                  <Num
                                    className={`shrink-0 text-[14px] font-semibold ${
                                      sim.returnYtd >= 0 ? 'text-[#0A6B4C]' : 'text-[#B42318]'
                                    }`}
                                  >
                                    {formatSignedPct(sim.returnYtd)}
                                  </Num>
                                )}
                              </Link>
                            </li>
                          ))}
                        </ul>
                      </section>
                    )}
                  </div>
                </div>
              )}

              <p className="rounded-[20px] bg-[#EFF5F1] px-5 py-4 text-[14px] leading-relaxed text-[#06150F]/75">
                إخلاء مسؤولية (الهيئة العامة للرقابة المالية): الأداء السابق للصناديق لا يضمن
                الأداء المستقبلي، وهذه الصفحة للعرض والتحليل فقط وليست توصية استثمارية.
              </p>

              <AppPromoBanner
                title="قارن بين الصناديق وابني خطتك الشهرية بذكاء"
                subtitle="في تطبيق ميزان، المساعد المالي يرشّح لك أنسب الصناديق حسب خطتك وأفقك الزمني وتفضيلك الشرعي."
              />
            </>
          )}
        </div>
      </main>

      <SiteFooter />
    </div>
  );
}
