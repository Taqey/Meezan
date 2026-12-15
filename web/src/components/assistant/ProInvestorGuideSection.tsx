'use client';

import React from 'react';
import Link from 'next/link';
import { ChevronLeft } from 'lucide-react';
import type { FinancialInput, FinancialPlanResult } from '@/lib/finance-engine';

interface ProInvestorGuideSectionProps {
  input: FinancialInput;
  plan: FinancialPlanResult;
}

export function ProInvestorGuideSection({ input, plan }: ProInvestorGuideSectionProps) {
  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6 flex flex-col gap-4">
      <div>
        <span className="text-[11.5px] font-bold text-[var(--accent)] block mb-1">
          خيارات المستثمر المتمرس — الصناديق أو بناء محفظة أسهم بنفسك
        </span>
        <h3 className="text-lg font-extrabold m-0 mb-1.5">
          عندك خيارين لتنفيذ خطتك الاستثمارية
        </h3>
        <p className="text-[13.5px] text-[var(--ink-secondary)] m-0">
          تقدر تعتمد على <strong className="text-[var(--ink)]">ترشيحات الصناديق وأفضل 5 بدائل</strong> بالأسفل، أو تبني{' '}
          <strong className="text-[var(--ink)]">محفظة أسهم مباشرة</strong> بالتركيب العلمي التالي وتختبر أوزانها بأدوات{' '}
          <span className="num-ltr font-bold">SIM / CCM</span>:
        </p>
      </div>

      {/* 2 Options Summary Cards */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
        <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
          <span className="inline-block px-2 py-0.5 rounded-md bg-[var(--good-soft)] text-[var(--good)] text-[11px] font-bold mb-1.5">
            الخيار 1 — الصناديق الجاهزة
          </span>
          <h4 className="text-[14.5px] font-extrabold m-0 mb-1">تنفيذ سريع بالصناديق المرشحة</h4>
          <p className="text-[12.5px] text-[var(--ink-secondary)] m-0">
            استخدم الصندوق #1 أو افتح مودال أعلى 5 بدائل في كل فئة لتوزيع المبلغ الشهري فوراً بدون متابعة يومية للأسهم.
          </p>
        </div>
        <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
          <span className="inline-block px-2 py-0.5 rounded-md bg-[var(--accent-soft)] text-[var(--accent)] text-[11px] font-bold mb-1.5">
            الخيار 2 — بناء محفظة أسهم (SIM / CCM)
          </span>
          <h4 className="text-[14.5px] font-extrabold m-0 mb-1">انتقاء الأسهم وتوزيع الأوزان علمياً</h4>
          <p className="text-[12.5px] text-[var(--ink-secondary)] m-0">
            اختر أسهمك من القطاعات بالأسفل، ثم ادخل على أداة <strong className="num-ltr">SIM / CCM</strong> لحساب التوزيع الأمثل والمخاطرة والعائد المتوقع لمحفظتك.
          </p>
        </div>
      </div>

      {/* Core-Satellite Mapping */}
      <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-3">
        <div className="flex flex-wrap items-center justify-between gap-2">
          <strong className="text-[14px]">
            هيكلة الأسهم بمنهجية Core-Satellite ({plan.investorTypeAr} · {plan.selectedRuleName})
          </strong>
          <span className="text-[11.5px] text-[var(--ink-muted)]">
            Core للقياديات القوية + Satellite للقطاعات
          </span>
        </div>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-2.5 text-[12.5px]">
          <div className="p-3.5 rounded-xl bg-[var(--surface)] border border-[var(--border)] flex flex-col gap-1.5">
            <div className="flex items-center justify-between gap-1">
              <strong className="text-[var(--ink)]">1. Core — الأسهم القيادية القوية مالياً</strong>
              <span className="num-ltr font-extrabold text-[var(--good)]">
                {plan.profileKey === 'conservative' ? '80%' : plan.profileKey === 'balanced' ? '70%' : '60%'} من الأسهم
              </span>
            </div>
            <p className="text-[11.5px] text-[var(--ink-secondary)] m-0">
              العمود الفقري للمحفظة: شركات قيادية بميزانيات قوية وتدفقات مستقرة (أو صندوق مؤشر EGX33/EGX30).
            </p>
            <div className="text-[11px] font-bold text-[var(--accent)]">
              التكنيك: <span className="num-ltr">SIM</span> (Single Index Model) لقياس حساسية السهم للمؤشر واختيار القائد.
            </div>
          </div>

          <div className="p-3.5 rounded-xl bg-[var(--surface)] border border-[var(--border)] flex flex-col gap-1.5">
            <div className="flex items-center justify-between gap-1">
              <strong className="text-[var(--ink)]">
                2. Satellite —{' '}
                {plan.profileKey === 'conservative'
                  ? 'قطاعات دفاعية فقط'
                  : plan.profileKey === 'balanced'
                    ? 'مزيج دفاعي + هجومي (50/50)'
                    : 'قطاعات هجومية / نمو فقط'}
              </strong>
              <span className="num-ltr font-extrabold text-[var(--warn)]">
                {plan.profileKey === 'conservative' ? '20%' : plan.profileKey === 'balanced' ? '30%' : '40%'} من الأسهم
              </span>
            </div>
            <p className="text-[11.5px] text-[var(--ink-secondary)] m-0">
              {plan.profileKey === 'conservative'
                ? 'دفاعي فقط (100%): سلع استهلاكية أساسية، رعاية صحية وأدوية، ومرافق للحماية وقت الهبوط.'
                : plan.profileKey === 'balanced'
                  ? 'مزيج متوازن (50% دفاعي + 50% هجومي): يجمع بين الاستهلاكي/الدوائي وقطاعات النمو كالعقاري والصناعي.'
                  : 'هجومي/نمو فقط (100%): العقاري ومواد البناء، الصناعي، التكنولوجي، والخدمات المالية لتعظيم العائد.'}
            </p>
            <div className="text-[11px] font-bold text-[var(--accent)]">
              التكنيك: <span className="num-ltr">Sector Champions + CCM</span> لاختيار بطل كل قطاع وتوزيع الأوزان بأقل ارتباط.
            </div>
          </div>
        </div>

        {/* Target EGX Sectors */}
        <div className="pt-2 border-t border-[var(--border)] flex flex-col gap-2">
          <span className="text-[12px] font-bold text-[var(--ink)]">
            القطاعات المستهدفة لجزء الـ Satellite في البورصة المصرية:
          </span>
          <div className="flex flex-wrap gap-1.5 text-[11.5px]">
            {[
              ...(plan.profileKey !== 'aggressive'
                ? [
                    { label: 'الأغذية والمشروبات (دفاعي)', tone: 'good' },
                    { label: 'الرعاية الصحية والأدوية (دفاعي)', tone: 'good' },
                    { label: 'المرافق والاتصالات (دفاعي)', tone: 'good' },
                  ]
                : []),
              ...(plan.profileKey !== 'conservative'
                ? [
                    { label: 'العقارات ومواد البناء (هجومي/نمو)', tone: 'accent' },
                    { label: 'الصناعة والكيماويات (هجومي/نمو)', tone: 'accent' },
                    { label: 'التكنولوجيا والمدفوعات (هجومي/نمو)', tone: 'accent' },
                    { label: 'الموارد الأساسية والتعدين (هجومي/نمو)', tone: 'accent' },
                    ...(!input.halalOnly
                      ? [{ label: 'الخدمات المالية والبنوك (هجومي)', tone: 'accent' }]
                      : []),
                  ]
                : []),
            ].map((sec) => (
              <Link
                key={sec.label}
                href="/markets"
                className={`no-underline px-2.5 py-1 rounded-lg font-bold border transition-colors ${
                  sec.tone === 'good'
                    ? 'bg-[var(--good-soft)] text-[var(--good)] border-transparent hover:border-[var(--good)]'
                    : 'bg-[var(--surface)] text-[var(--ink)] border-[var(--border)] hover:border-[var(--accent)] hover:text-[var(--accent)]'
                }`}
              >
                {sec.label}
              </Link>
            ))}
          </div>
          {input.halalOnly && (
            <p className="text-[11.5px] text-[var(--warn)] font-bold m-0">
              ملحوظة شرعية: فعّل فلتر «متوافق مع الشريعة» داخل بوابة الأسواق عند اختيار الأسهم الفردية لتجنب البنوك والتمويل التقليدي.
            </p>
          )}
        </div>
      </div>

      {/* Direct Action Buttons */}
      <div className="flex flex-wrap gap-2.5">
        <Link
          href="/tools?tab=optimizer"
          className="no-underline px-4 py-2.5 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] text-[13px] font-bold inline-flex items-center gap-1.5"
        >
          <span>بناء وحساب المحفظة بـ (SIM / CCM)</span>
          <ChevronLeft className="w-4 h-4" />
        </Link>
        <Link
          href="/markets"
          className="no-underline px-4 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] hover:border-[var(--accent)] text-[13px] font-bold inline-flex items-center gap-1.5"
        >
          <span>اختيار الأسهم من بوابة الأسواق</span>
          <ChevronLeft className="w-4 h-4" />
        </Link>
        {input.halalOnly && (
          <Link
            href="/tools?tab=purification"
            className="no-underline px-4 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] hover:border-[var(--accent)] text-[13px] font-bold inline-flex items-center gap-1.5"
          >
            <span>حاسبة التطهير الشرعي</span>
          </Link>
        )}
      </div>
    </section>
  );
}
