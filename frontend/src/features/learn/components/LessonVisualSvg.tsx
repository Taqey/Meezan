'use client';

import React from 'react';
import { Num } from '@/components/ui/Num';
import type { LessonVisualKey } from '../data/types';

export interface LessonVisualSvgProps {
  visualKey: LessonVisualKey;
}

export function LessonVisualSvg({ visualKey }: LessonVisualSvgProps) {
  switch (visualKey) {
    case 'inflation-erosion':
      return (
        <figure className="space-y-4 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
            قيمة <Num>100,000</Num> جنيه كاش مع تضخم <Num>25%</Num> سنوياً
          </figcaption>
          <div className="space-y-3" role="img" aria-label="تآكل القوة الشرائية مع التضخم">
            {[
              { year: 'اليوم', val: '100,000 ج.م', pct: 100, color: 'bg-[#06281E]', valColor: 'text-[#06150F]' },
              { year: 'سنة 1', val: '80,000 ج.م', pct: 80, color: 'bg-[#0A6B4C]', valColor: 'text-[#06150F]' },
              { year: 'سنة 2', val: '64,000 ج.م', pct: 64, color: 'bg-[#10B981]', valColor: 'text-[#06150F]' },
              { year: 'سنة 3', val: '51,200 ج.م', pct: 51.2, color: 'bg-[#B42318]', valColor: 'text-[#B42318]' },
            ].map((row) => (
              <div
                key={row.year}
                className="grid grid-cols-[62px_minmax(0,1fr)_96px] items-center gap-3 sm:grid-cols-[72px_minmax(0,1fr)_108px]"
              >
                <span className="text-[13px] font-semibold text-[#06150F] sm:text-[14px]">
                  {row.year}
                </span>
                <div className="h-5 overflow-hidden rounded-full bg-white/85">
                  <div
                    className={`h-full rounded-full ${row.color}`}
                    style={{ width: `${row.pct}%` }}
                  />
                </div>
                <Num className={`text-end text-[13px] font-semibold sm:text-[14px] ${row.valColor}`}>
                  {row.val}
                </Num>
              </div>
            ))}
          </div>
        </figure>
      );

    case 'emergency-ladder':
      return (
        <figure className="space-y-5 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
            مقياس نسبة الأقساط للدخل (DTI)
          </figcaption>
          <div
            className="grid gap-2.5 sm:grid-cols-3"
            role="img"
            aria-label="مقياس نسبة الأقساط DTI: آمن حتى 36%، حذر من 36% إلى 43%، ضغط عالي فوق 43%"
          >
            <div className="rounded-[14px] bg-[#10B981] px-3 py-3 text-center font-heading text-[14px] font-semibold text-[#06150F]">
              آمن <Num>≤ 36%</Num>
            </div>
            <div className="rounded-[14px] bg-[#F59E0B] px-3 py-3 text-center font-heading text-[14px] font-semibold text-[#06150F]">
              حذر <Num>36%–43%</Num>
            </div>
            <div className="rounded-[14px] bg-[#B42318] px-3 py-3 text-center font-heading text-[14px] font-semibold text-white">
              ضغط عالي <Num>&gt; 43%</Num>
            </div>
          </div>

          <div className="space-y-2 border-t border-[#C4D3CB]/70 pt-4">
            <p className="text-[14px] font-semibold text-[#06150F]">
              صندوق الطوارئ المطلوب حسب نوع دخلك:
            </p>
            <div className="grid gap-2 sm:grid-cols-3">
              {[
                { label: 'موظف ثابت', months: '3 شهور' },
                { label: 'يعول أسرة', months: '6 شهور' },
                { label: 'دخل حر / متغير', months: '9–12 شهر' },
              ].map((tier) => (
                <div
                  key={tier.label}
                  className="flex items-center justify-between gap-2 rounded-[14px] bg-white px-3.5 py-2.5 text-[13px]"
                >
                  <span className="font-medium text-[#06150F]/80">{tier.label}</span>
                  <span className="shrink-0 font-heading font-semibold text-[#06281E]">
                    {tier.months}
                  </span>
                </div>
              ))}
            </div>
          </div>
        </figure>
      );

    case 'apr-trap':
      return (
        <figure className="space-y-4 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
            الرقم المعلن مقابل التكلفة الفعلية (APR) على <Num>3</Num> سنين
          </figcaption>
          <div className="space-y-3.5" role="img" aria-label="مقارنة الفايدة الثابتة بالمتناقصة الحقيقية">
            {[
              { label: 'فايدة ثابتة معلنة', val: '14%', pct: 54, bar: 'bg-[#0A6B4C]', tone: 'text-[#06150F]' },
              { label: 'التكلفة الحقيقية APR', val: '≈ 26%', pct: 100, bar: 'bg-[#B42318]', tone: 'text-[#B42318]' },
            ].map((row) => (
              <div key={row.label} className="space-y-1.5">
                <div className="flex items-center justify-between gap-3 text-[14px]">
                  <span className="font-semibold text-[#06150F]">{row.label}</span>
                  <Num className={`shrink-0 font-heading text-[15px] font-semibold ${row.tone}`}>
                    {row.val}
                  </Num>
                </div>
                <div className="h-5 overflow-hidden rounded-full bg-white/85">
                  <div
                    className={`h-full rounded-full ${row.bar}`}
                    style={{ width: `${row.pct}%` }}
                  />
                </div>
              </div>
            ))}
          </div>
          <p className="text-[13px] leading-relaxed text-[#06150F]/75">
            شامل تأثير السداد الشهري المتناقص + المصاريف الإدارية والتأمين الإجباري
          </p>
        </figure>
      );

    case 'tbills-vs-cd':
      return (
        <figure className="space-y-4 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
            أذون الخزانة (قبل وبعد ضريبة <Num>20%</Num>) مقابل الشهادة والدهب
          </figcaption>
          <div className="space-y-3" role="img" aria-label="أذون الخزانة بعد ضريبة 20% مقابل الشهادة والدهب">
            {[
              { label: 'إذن خزانة (معلن)', val: '27.0%', pct: 100, bar: 'bg-[#9CB4A8]', tone: 'text-[#06150F]' },
              { label: 'إذن خزانة (صافي)', val: '21.6%', pct: 80, bar: 'bg-[#06281E]', tone: 'text-[#06281E]' },
              { label: 'شهادة 3 سنين', val: '≈ 21%', pct: 77, bar: 'bg-[#0A6B4C]', tone: 'text-[#0A6B4C]' },
              { label: 'دهب (حفظ قيمة)', val: '3+ سنين', pct: 64, bar: 'bg-[#D97706]', tone: 'text-[#92400E]' },
            ].map((row) => (
              <div key={row.label} className="space-y-1">
                <div className="flex items-center justify-between gap-3 text-[13px] sm:text-[14px]">
                  <span className="font-semibold text-[#06150F]">{row.label}</span>
                  <span className={`shrink-0 font-heading font-semibold ${row.tone}`}>
                    <Num>{row.val}</Num>
                  </span>
                </div>
                <div className="h-4 overflow-hidden rounded-full bg-white/85">
                  <div
                    className={`h-full rounded-full ${row.bar}`}
                    style={{ width: `${row.pct}%` }}
                  />
                </div>
              </div>
            ))}
          </div>
        </figure>
      );

    case 'shariah-screen':
      return (
        <figure className="space-y-4 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
            حدود الفرز الشرعي القصوى (AAOIFI مقابل EGX 33)
          </figcaption>
          <div
            className="grid gap-3 sm:grid-cols-3"
            role="img"
            aria-label="حدود الفرز الشرعي AAOIFI و EGX 33"
          >
            {[
              { title: 'إيراد غير متوافق', aaoifi: '≤ 5%', egx: '≤ 10%' },
              { title: 'ديون ربوية', aaoifi: '≤ 30%', egx: '≤ 33%' },
              { title: 'استثمارات محرمة', aaoifi: '≤ 30%', egx: '≤ 33%' },
            ].map((card) => (
              <div
                key={card.title}
                className="space-y-2.5 rounded-[18px] border border-[#C4D3CB] bg-white p-4 text-center"
              >
                <p className="font-heading text-[14px] font-semibold text-[#06150F]">
                  {card.title}
                </p>
                <div className="space-y-1.5 text-[14px]">
                  <p className="font-semibold text-[#0A6B4C]">
                    AAOIFI <Num>{card.aaoifi}</Num>
                  </p>
                  <p className="font-semibold text-[#06281E]">
                    EGX 33 <Num>{card.egx}</Num>
                  </p>
                </div>
              </div>
            ))}
          </div>
        </figure>
      );

    case 'graham-peg':
      return (
        <figure className="space-y-4 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
            القيمة العادلة مقابل سعر السوق (هامش الأمان)
          </figcaption>
          <div
            className="flex flex-col gap-2 sm:flex-row sm:gap-1.5"
            role="img"
            aria-label="القيمة العادلة التقديرية 47.4 جنيه مقابل سعر السوق 35 جنيه بهامش أمان 26%"
          >
            <div className="flex min-h-[44px] flex-[74] items-center justify-center rounded-[14px] bg-[#06281E] px-3 py-2 text-center font-heading text-[14px] font-semibold text-white">
              سعر السوق: <Num className="ms-1">35 ج.م</Num>
            </div>
            <div className="flex min-h-[44px] flex-[26] items-center justify-center rounded-[14px] bg-[#10B981] px-3 py-2 text-center font-heading text-[13px] font-semibold text-[#06150F]">
              هامش أمان <Num className="ms-1">26%</Num>
            </div>
          </div>
          <div className="space-y-1">
            <p className="font-heading text-[14px] font-semibold text-[#06281E]">
              القيمة العادلة التقديرية <Num>≈ 47.4 ج.م</Num>
            </p>
            <p className="text-[13px] leading-relaxed text-[#06150F]/75">
              هامش الأمان يحميك لو أرباح الشركة كانت أقل من المتوقع
            </p>
          </div>
        </figure>
      );

    case 'ex-date-timeline':
      return (
        <figure className="space-y-4 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
            رحلة كوبون <Num>2</Num> ج.م على سهم سعره <Num>20</Num> ج.م
          </figcaption>
          <ol
            className="grid gap-3 sm:grid-cols-3"
            aria-label="الجدول الزمني لتاريخ الاستحقاق Ex-Date"
          >
            {[
              { step: '1', top: 'نهاية الحق', bottom: 'السعر 20 ج.م (تستحق الكوبون)', dot: 'bg-[#10B981] text-[#06150F]' },
              { step: '2', top: 'يوم Ex-Date', bottom: 'يفتح ≈ 18 ج.م (بدون حق)', dot: 'bg-[#B42318] text-white' },
              { step: '3', top: 'يوم الصرف', bottom: 'الكاش ينزل حسابك', dot: 'bg-[#06281E] text-white' },
            ].map((node) => (
              <li
                key={node.top}
                className="flex flex-col items-start gap-2 rounded-[18px] border border-[#C4D3CB]/80 bg-white p-4"
              >
                <span
                  aria-hidden="true"
                  className={`inline-flex h-7 w-7 items-center justify-center rounded-full text-[13px] font-semibold leading-none ${node.dot}`}
                >
                  <Num>{node.step}</Num>
                </span>
                <p className="font-heading text-[15px] font-semibold text-[#06150F]">{node.top}</p>
                <p className="text-[13px] leading-relaxed text-[#06150F]/75">{node.bottom}</p>
              </li>
            ))}
          </ol>
        </figure>
      );

    case 'candlestick-ohlc':
      return (
        <figure className="space-y-4 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
            الشمعة الصاعدة (خضراء) مقابل الهابطة (حمراء) والمطرقة
          </figcaption>
          <div className="grid grid-cols-3 gap-3">
            {[
              {
                label: 'صاعدة',
                sub: 'إغلاق أعلى',
                wick: '#0A6B4C',
                body: '#10B981',
                bodyY: 26,
                bodyH: 52,
              },
              {
                label: 'هابطة',
                sub: 'إغلاق أقل',
                wick: '#B42318',
                body: '#FF5B47',
                bodyY: 26,
                bodyH: 52,
              },
              {
                label: 'مطرقة',
                sub: 'رفض هبوط',
                wick: '#06281E',
                body: '#06281E',
                bodyY: 16,
                bodyH: 22,
              },
            ].map((candle) => (
              <div
                key={candle.label}
                className="flex flex-col items-center rounded-[18px] border border-[#C4D3CB]/80 bg-white px-2 py-4 text-center"
              >
                <svg
                  direction="ltr"
                  viewBox="0 0 60 110"
                  className="h-[96px] w-[54px]"
                  aria-hidden="true"
                >
                  <line
                    x1="30"
                    y1="8"
                    x2="30"
                    y2="102"
                    stroke={candle.wick}
                    strokeWidth="3"
                    strokeLinecap="round"
                  />
                  <rect
                    x="14"
                    y={candle.bodyY}
                    width="32"
                    height={candle.bodyH}
                    rx="6"
                    fill={candle.body}
                  />
                </svg>
                <p className="mt-2 font-heading text-[14px] font-semibold text-[#06150F]">
                  {candle.label}
                </p>
                <p className="text-[12px] text-[#06150F]/70">{candle.sub}</p>
              </div>
            ))}
          </div>
        </figure>
      );

    case 'support-resistance':
    case 'moving-averages':
      return (
        <figure className="space-y-3 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
              مستويات المقاومة (R1) والدعم (S1) واختراق السعر
            </figcaption>
            <div className="flex flex-wrap items-center gap-2 text-[12px] font-semibold">
              <span className="rounded-full bg-[#FFEBE8] px-2.5 py-0.5 text-[#B42318]">
                مقاومة R1
              </span>
              <span className="rounded-full bg-[#E6F7F0] px-2.5 py-0.5 text-[#0A6B4C]">
                دعم S1
              </span>
            </div>
          </div>
          <div className="rounded-[18px] bg-white p-3" dir="ltr">
            <svg
              direction="ltr"
              viewBox="0 0 520 140"
              className="h-auto w-full"
              role="img"
              aria-label="الدعوم والمقاومات واختراق السعر"
            >
              <line x1="20" y1="36" x2="468" y2="36" stroke="#B42318" strokeWidth="2" strokeDasharray="6 4" />
              <text x="476" y="40" textAnchor="start" fill="#B42318" fontSize="12" fontWeight="700">
                R1
              </text>
              <line x1="20" y1="114" x2="468" y2="114" stroke="#0A6B4C" strokeWidth="2" strokeDasharray="6 4" />
              <text x="476" y="118" textAnchor="start" fill="#0A6B4C" fontSize="12" fontWeight="700">
                S1
              </text>
              <polyline
                fill="none"
                stroke="#06281E"
                strokeWidth="3"
                strokeLinecap="round"
                strokeLinejoin="round"
                points="28,108 90,48 148,110 218,42 280,104 348,28 408,38 462,12"
              />
            </svg>
          </div>
        </figure>
      );

    case 'rsi-macd':
      return (
        <figure className="space-y-3 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
              مؤشر القوة النسبية <Num>RSI (14)</Num> — مناطق التشبع
            </figcaption>
            <div className="flex flex-wrap items-center gap-2 text-[12px] font-semibold">
              <span className="rounded-full bg-[#FFEBE8] px-2.5 py-0.5 text-[#B42318]">
                <Num>70</Num> تشبع شرائي
              </span>
              <span className="rounded-full bg-[#E6F7F0] px-2.5 py-0.5 text-[#0A6B4C]">
                <Num>30</Num> تشبع بيعي
              </span>
            </div>
          </div>
          <div className="rounded-[18px] bg-white p-3" dir="ltr">
            <svg
              direction="ltr"
              viewBox="0 0 520 140"
              className="h-auto w-full"
              role="img"
              aria-label="مؤشر RSI مناطق التشبع 30 و 70"
            >
              <rect x="20" y="12" width="452" height="28" rx="4" fill="#FF5B47" opacity="0.16" />
              <rect x="20" y="96" width="452" height="28" rx="4" fill="#10B981" opacity="0.2" />
              <line x1="20" y1="40" x2="472" y2="40" stroke="#B42318" strokeDasharray="5 4" />
              <line x1="20" y1="96" x2="472" y2="96" stroke="#0A6B4C" strokeDasharray="5 4" />
              <text x="480" y="44" textAnchor="start" fill="#B42318" fontSize="12" fontWeight="700">
                70
              </text>
              <text x="480" y="100" textAnchor="start" fill="#0A6B4C" fontSize="12" fontWeight="700">
                30
              </text>
              <polyline
                fill="none"
                stroke="#06281E"
                strokeWidth="2.8"
                strokeLinecap="round"
                strokeLinejoin="round"
                points="26,80 86,106 146,65 216,26 286,58 356,108 426,54 466,32"
              />
            </svg>
          </div>
        </figure>
      );

    case 'dca-rebalance':
    default:
      return (
        <figure className="space-y-4 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5 sm:p-6">
          <figcaption className="font-heading text-[15px] font-semibold text-[#06150F] sm:text-[16px]">
            مثال محفظة متوازنة (أسهم + نقدي + دهب)
          </figcaption>
          <div
            className="flex flex-col gap-2 sm:flex-row sm:gap-1.5"
            role="img"
            aria-label="توزيع المحفظة: 50% أسهم ومؤشرات، 40% نقدي ودخل ثابت، 10% دهب"
          >
            <div className="flex min-h-[44px] flex-[50] items-center justify-center rounded-[12px] bg-[#06281E] px-3 py-2 text-center font-heading text-[13px] font-semibold text-white">
              أسهم ومؤشرات <Num className="ms-1">50%</Num>
            </div>
            <div className="flex min-h-[44px] flex-[40] items-center justify-center rounded-[12px] bg-[#10B981] px-3 py-2 text-center font-heading text-[13px] font-semibold text-[#06150F]">
              نقدي ودخل ثابت <Num className="ms-1">40%</Num>
            </div>
            <div className="flex min-h-[44px] flex-[10] items-center justify-center rounded-[12px] bg-[#D97706] px-2.5 py-2 text-center font-heading text-[13px] font-semibold text-white">
              دهب <Num className="ms-1">10%</Num>
            </div>
          </div>
          <p className="text-[13px] leading-relaxed text-[#06150F]/75">
            الاستثمار الشهري الثابت (DCA) يبني النسب تدريجياً ويعيد التوازن بدون بيع
          </p>
        </figure>
      );
  }
}
