'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { AnimatePresence, motion } from 'framer-motion';
import {
  ArrowLeft,
  ArrowRight,
  CheckCircle2,
  Compass,
  HelpCircle,
  LayoutDashboard,
  ShieldCheck,
  SkipForward,
  Sparkles,
  TrendingUp,
} from 'lucide-react';
import type { FinancialInput, FinancialPlanResult } from '@/lib/finance-engine';
import type { MetricKey, RecommendedItem } from '@/components/assistant/types';
import { FundLogoBox } from '@/components/assistant/FundLogoBox';
import { resolveFundLogo, resolveFundShortName } from '@/lib/fund-display';

interface AssistantStoryTourProps {
  input: FinancialInput;
  plan: FinancialPlanResult;
  recommendations: RecommendedItem[];
  onExplain: (key: MetricKey) => void;
  onFinish: () => void;
}

const TOTAL_CHAPTERS = 4;

export function AssistantStoryTour({
  input,
  plan,
  recommendations,
  onExplain,
  onFinish,
}: AssistantStoryTourProps) {
  const [chapter, setChapter] = useState(0);

  return (
    <div className="min-h-screen bg-[var(--bg)] flex flex-col pb-24 lg:pb-10">
      {/* Top Tour Header with Skip */}
      <header className="no-print sticky top-0 z-30 border-b border-[var(--border)] bg-[var(--surface)]/95 backdrop-blur-md px-4 sm:px-8 py-3">
        <div className="max-w-3xl mx-auto flex items-center justify-between gap-3">
          <div className="flex items-center gap-2 min-w-0">
            <span className="w-8 h-8 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] grid place-items-center shrink-0">
              <Compass className="w-4 h-4" />
            </span>
            <div className="min-w-0">
              <span className="block text-[11px] font-bold text-[var(--accent)]">
                جولة شرح خطتك · الفصل {chapter + 1} من {TOTAL_CHAPTERS}
              </span>
              <div className="w-32 sm:w-48 h-1.5 rounded-full bg-[var(--surface-subtle)] overflow-hidden mt-1">
                <motion.div
                  className="h-full bg-[var(--accent)] rounded-full"
                  initial={false}
                  animate={{ width: `${((chapter + 1) / TOTAL_CHAPTERS) * 100}%` }}
                  transition={{ duration: 0.25 }}
                />
              </div>
            </div>
          </div>

          <button
            type="button"
            onClick={onFinish}
            className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] hover:border-[var(--accent)] text-[12.5px] font-bold text-[var(--ink)] cursor-pointer shrink-0 transition-colors"
          >
            <span>تخطي إلى اللوحة الشاملة</span>
            <SkipForward className="w-3.5 h-3.5 text-[var(--accent)]" />
          </button>
        </div>
      </header>

      {/* Tour Stage */}
      <div className="flex-1 flex items-center justify-center p-4 sm:p-8">
        <div className="w-full max-w-2xl rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-8 shadow-lg min-w-0">
          <AnimatePresence mode="wait">
            <motion.div
              key={chapter}
              initial={{ opacity: 0, y: 12 }}
              animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, y: -12 }}
              transition={{ duration: 0.2 }}
              className="flex flex-col gap-5"
            >
              {chapter === 0 && (
                <>
                  <div className="flex items-start justify-between gap-3">
                    <div>
                      <span className="inline-flex items-center gap-1 text-[12px] font-bold text-[var(--accent)] mb-1">
                        <Sparkles className="w-3.5 h-3.5" />
                        <span>الفصل الأول · من أنت كمستثمر؟</span>
                      </span>
                      <h1 className="text-xl sm:text-2xl font-extrabold m-0">
                        شخصيتك المالية: {plan.investorTypeAr}
                      </h1>
                    </div>
                    <span className="num-ltr px-3 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] text-[14px] font-extrabold shrink-0">
                      {plan.sScore}/100
                    </span>
                  </div>

                  <p className="text-[14px] text-[var(--ink-secondary)] leading-relaxed m-0">
                    {plan.whyThisProfileAr}
                  </p>

                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                      <div className="flex items-center justify-between text-[12.5px] font-bold mb-2">
                        <span>رغبتك النفسية (Stol)</span>
                        <span className="num-ltr text-[var(--accent)]">{plan.stol}/100</span>
                      </div>
                      <div className="h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
                        <div className="h-full bg-[var(--accent)] rounded-full" style={{ width: `${plan.stol}%` }} />
                      </div>
                    </div>
                    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                      <div className="flex items-center justify-between text-[12.5px] font-bold mb-2">
                        <span>قدرتك الموضوعية (Cap)</span>
                        <span className="num-ltr text-[var(--good)]">{plan.cap}/100</span>
                      </div>
                      <div className="h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
                        <div className="h-full bg-[var(--good)] rounded-full" style={{ width: `${plan.cap}%` }} />
                      </div>
                    </div>
                  </div>

                  <button
                    type="button"
                    onClick={() => onExplain('risk_score')}
                    className="self-start inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] text-[12.5px] font-bold cursor-pointer"
                  >
                    <HelpCircle className="w-4 h-4" />
                    <span>كيف اتحسبت الدرجة دي؟ + المرجع العلمي</span>
                  </button>
                </>
              )}

              {chapter === 1 && (
                <>
                  <div>
                    <span className="inline-flex items-center gap-1 text-[12px] font-bold text-[var(--accent)] mb-1">
                      <ShieldCheck className="w-3.5 h-3.5" />
                      <span>الفصل الثاني · أمانك المالي أولاً</span>
                    </span>
                    <h2 className="text-xl sm:text-2xl font-extrabold m-0">
                      المتاح للاستثمار شهرياً:{' '}
                      <span className="num-ltr text-[var(--accent)]">
                        {plan.monthlyInvestableEgp.toLocaleString('en-US')} EGP
                      </span>
                    </h2>
                  </div>

                  <p className="text-[14px] text-[var(--ink-secondary)] leading-relaxed m-0">
                    قبل توجيه أي جنيه للسوق، راجعنا التزاماتك الشهرية ({plan.dtiPct}% نسبة الأقساط) وصندوق الطوارئ المطلوب لك ({plan.emergencyMonths} شهور أمان) حتى لا تضطر لكسر استثمارك وقت أي ظرف مفاجئ.
                  </p>

                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-2">
                      <span className="text-[12px] text-[var(--ink-muted)]">نسبة الأقساط للدخل (DTI)</span>
                      <strong className="num-ltr text-xl font-extrabold">{plan.dtiPct}%</strong>
                      <button
                        type="button"
                        onClick={() => onExplain('dti')}
                        className="self-start text-[12px] font-bold text-[var(--accent)] inline-flex items-center gap-1 cursor-pointer"
                      >
                        <HelpCircle className="w-3.5 h-3.5" />
                        <span>كيف اتحسبت؟</span>
                      </button>
                    </div>
                    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-2">
                      <span className="text-[12px] text-[var(--ink-muted)]">
                        تغطية الطوارئ ({plan.emergencyCoveragePct}%)
                      </span>
                      <strong className="num-ltr text-xl font-extrabold">
                        فجوة {plan.emergencyGapEgp.toLocaleString('en-US')} EGP
                      </strong>
                      <button
                        type="button"
                        onClick={() => onExplain('emergency_fund')}
                        className="self-start text-[12px] font-bold text-[var(--accent)] inline-flex items-center gap-1 cursor-pointer"
                      >
                        <HelpCircle className="w-3.5 h-3.5" />
                        <span>ليه {plan.emergencyMonths} شهور؟</span>
                      </button>
                    </div>
                  </div>

                  <button
                    type="button"
                    onClick={() => onExplain('monthly_investable')}
                    className="self-start inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] text-[12.5px] font-bold cursor-pointer"
                  >
                    <HelpCircle className="w-4 h-4" />
                    <span>اشرح معادلة المتاح شهرياً</span>
                  </button>
                </>
              )}

              {chapter === 2 && (
                <>
                  <div>
                    <span className="inline-flex items-center gap-1 text-[12px] font-bold text-[var(--accent)] mb-1">
                      <TrendingUp className="w-3.5 h-3.5" />
                      <span>الفصل الثالث · كيف تتوزع فلوسك؟</span>
                    </span>
                    <h2 className="text-xl sm:text-2xl font-extrabold m-0">
                      استراتيجية التوزيع: {plan.selectedRuleName}
                    </h2>
                  </div>

                  <div className="flex h-4 rounded-full overflow-hidden gap-0.5 bg-[var(--surface-subtle)]">
                    {plan.buckets.map((b) => (
                      <div key={b.key} style={{ flexGrow: b.pct, backgroundColor: b.color }} title={`${b.labelAr}: ${b.pct}%`} />
                    ))}
                  </div>

                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-2.5">
                    {plan.buckets.map((b) => (
                      <div key={b.key} className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex items-center justify-between gap-2">
                        <span className="inline-flex items-center gap-2 text-[13px] font-bold">
                          <i className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: b.color }} />
                          <span>{b.labelAr}</span>
                        </span>
                        <span className="num-ltr text-[13px] font-extrabold text-[var(--accent)] shrink-0">
                          {b.pct}% ({b.amountEgp.toLocaleString('en-US')} EGP)
                        </span>
                      </div>
                    ))}
                  </div>

                  <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-wrap items-center justify-between gap-2">
                    <span className="text-[13px] text-[var(--ink-secondary)]">
                      العائد المتوقع:{' '}
                      <strong className="num-ltr text-[var(--ink)]">{plan.expectedReturnNominal}% اسمي</strong>
                      {' / '}
                      <strong className={`num-ltr ${plan.expectedReturnReal >= 0 ? 'text-[var(--good)]' : 'text-[var(--bad)]'}`}>
                        {plan.expectedReturnReal}% حقيقي بعد التضخم
                      </strong>
                    </span>
                    <div className="flex items-center gap-2">
                      <button
                        type="button"
                        onClick={() => onExplain('allocation_rule')}
                        className="text-[12px] font-bold text-[var(--accent)] cursor-pointer"
                      >
                        القاعدة؟
                      </button>
                      <button
                        type="button"
                        onClick={() => onExplain('real_return')}
                        className="text-[12px] font-bold text-[var(--accent)] cursor-pointer"
                      >
                        العائد الحقيقي؟
                      </button>
                    </div>
                  </div>
                </>
              )}

              {chapter === 3 && (
                <>
                  <div>
                    <span className="inline-flex items-center gap-1 text-[12px] font-bold text-[var(--accent)] mb-1">
                      <CheckCircle2 className="w-3.5 h-3.5" />
                      <span>الفصل الرابع · خطوتك العملية الآن</span>
                    </span>
                    <h2 className="text-xl sm:text-2xl font-extrabold m-0">
                      {input.experienceMode === 'hands_off'
                        ? 'أفضل الصناديق المرشحة لتنفيذ خطتك'
                        : 'خريطة التنفيذ للمستثمر المتمرس'}
                    </h2>
                  </div>

                  {input.experienceMode === 'hands_off' ? (
                    <div className="flex flex-col gap-2.5">
                      {recommendations.slice(0, 4).map((rec) => {
                        const bInfo = plan.buckets.find((x) => x.key === rec.bucket);
                        const title = resolveFundShortName({
                          slug: rec.fund.slug,
                          displayName: rec.fund.displayName,
                          nameAr: rec.fund.nameAr,
                        });
                        const logo = resolveFundLogo({
                          slug: rec.fund.slug,
                          assetManagerName: rec.fund.assetManagerName ?? rec.fund.assetManagerNameAr,
                          assetManagerNameAr: rec.fund.assetManagerNameAr,
                          logoUrl: rec.fund.logoUrl ?? rec.fund.localLogoPath,
                        });
                        return (
                          <Link
                            key={rec.bucket}
                            href={`/markets/funds/${rec.fund.slug}`}
                            className="no-underline text-inherit p-3 rounded-2xl bg-[var(--bg)] border border-[var(--border)] hover:border-[var(--accent)] flex items-center justify-between gap-3"
                          >
                            <div className="flex items-center gap-3 min-w-0">
                              <FundLogoBox src={logo} title={title} />
                              <div className="min-w-0">
                                <span className="block text-[11px] font-bold text-[var(--accent)]">
                                  {bInfo?.labelAr ?? rec.bucket}
                                </span>
                                <strong className="block text-[13.5px] truncate">{title}</strong>
                              </div>
                            </div>
                            <span className="num-ltr text-[13px] font-extrabold text-[var(--good)] shrink-0">
                              {bInfo?.amountEgp.toLocaleString('en-US') ?? 0} EGP
                            </span>
                          </Link>
                        );
                      })}
                      {recommendations.length === 0 && (
                        <p className="text-[13px] text-[var(--ink-secondary)] m-0">
                          ستجد الصناديق المرشحة وتفاصيل كل فئة داخل اللوحة الشاملة في الخطوة التالية.
                        </p>
                      )}
                    </div>
                  ) : (
                    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-3">
                      <p className="text-[13.5px] text-[var(--ink-secondary)] m-0 leading-relaxed">
                        بنفس النسب أعلاه، يمكنك تنفيذ خطتك عبر الصناديق الجاهزة أو بناء محفظة أسهم بنفسك بمنهجية{' '}
                        <strong className="text-[var(--ink)]">Core-Satellite</strong> واختبار أوزانها بأدوات{' '}
                        <span className="num-ltr font-bold">SIM / CCM</span> في بوابة الأدوات.
                      </p>
                      <div className="flex flex-wrap gap-2">
                        <Link
                          href="/tools?tab=optimizer"
                          className="no-underline px-3.5 py-2 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] text-[12.5px] font-bold"
                        >
                          أداة SIM / CCM
                        </Link>
                        <Link
                          href="/markets"
                          className="no-underline px-3.5 py-2 rounded-xl border border-[var(--border)] text-[var(--ink)] text-[12.5px] font-bold"
                        >
                          استكشاف الأسهم والقطاعات
                        </Link>
                      </div>
                    </div>
                  )}

                  <button
                    type="button"
                    onClick={() => onExplain('fund_scoring')}
                    className="self-start inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl bg-[var(--surface-subtle)] text-[var(--ink)] text-[12.5px] font-bold cursor-pointer"
                  >
                    <HelpCircle className="w-4 h-4 text-[var(--accent)]" />
                    <span>كيف نختار ونقيّم الصناديق؟</span>
                  </button>
                </>
              )}
            </motion.div>
          </AnimatePresence>

          {/* Bottom Tour Controls */}
          <div className="mt-7 pt-5 border-t border-[var(--border)] flex items-center justify-between gap-3">
            <button
              type="button"
              disabled={chapter === 0}
              onClick={() => setChapter((c) => Math.max(0, c - 1))}
              className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-full border border-[var(--border-strong)] font-bold text-[13.5px] disabled:opacity-40 cursor-pointer"
            >
              <ArrowRight className="w-4 h-4" />
              <span>السابق</span>
            </button>

            {chapter < TOTAL_CHAPTERS - 1 ? (
              <button
                type="button"
                onClick={() => setChapter((c) => Math.min(TOTAL_CHAPTERS - 1, c + 1))}
                className="inline-flex items-center gap-1.5 px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14px] cursor-pointer"
              >
                <span>التالي</span>
                <ArrowLeft className="w-4 h-4" />
              </button>
            ) : (
              <button
                type="button"
                onClick={onFinish}
                className="inline-flex items-center gap-2 px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14px] cursor-pointer"
              >
                <LayoutDashboard className="w-4 h-4" />
                <span>افتح اللوحة الشاملة والأدوات</span>
              </button>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
