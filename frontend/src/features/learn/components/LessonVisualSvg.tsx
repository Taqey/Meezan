'use client';

import React from 'react';
import type { LessonVisualKey } from '../data/types';

export interface LessonVisualSvgProps {
  visualKey: LessonVisualKey;
}

export function LessonVisualSvg({ visualKey }: LessonVisualSvgProps) {
  switch (visualKey) {
    case 'inflation-erosion':
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 190" className="h-auto w-full" role="img" aria-label="تآكل القوة الشرائية مع التضخم">
            <text x="500" y="24" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              قيمة 100,000 جنيه كاش مع تضخم 25% سنوياً
            </text>
            {[
              { year: 'اليوم', val: '100,000', w: 380, color: '#06281E' },
              { year: 'سنة 1', val: '80,000', w: 304, color: '#0A6B4C' },
              { year: 'سنة 2', val: '64,000', w: 243, color: '#10B981' },
              { year: 'سنة 3', val: '51,200', w: 194, color: '#FF5B47' },
            ].map((row, idx) => (
              <g key={row.year} transform={`translate(0, ${44 + idx * 34})`}>
                <text x="500" y="18" textAnchor="end" fill="#06150F" fontSize="13" fontWeight="600">
                  {row.year}
                </text>
                <rect x={440 - row.w} y="4" width={row.w} height="20" rx="10" fill={row.color} />
                <text x={432 - row.w} y="18" textAnchor="end" fill="#06150F" fontSize="12" fontWeight="600">
                  {row.val}
                </text>
              </g>
            ))}
          </svg>
        </figure>
      );

    case 'emergency-ladder':
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 175" className="h-auto w-full" role="img" aria-label="مقياس نسبة الأقساط DTI">
            <text x="500" y="24" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              مقياس نسبة الأقساط للدخل (DTI)
            </text>
            <rect x="20" y="48" width="180" height="36" rx="12" fill="#10B981" />
            <text x="110" y="71" textAnchor="middle" fill="#06150F" fontSize="13" fontWeight="700">
              آمن ≤ 36%
            </text>
            <rect x="210" y="48" width="120" height="36" rx="12" fill="#F59E0B" />
            <text x="270" y="71" textAnchor="middle" fill="#06150F" fontSize="13" fontWeight="700">
              حذر 36%–43%
            </text>
            <rect x="340" y="48" width="160" height="36" rx="12" fill="#FF5B47" />
            <text x="420" y="71" textAnchor="middle" fill="#FFFFFF" fontSize="13" fontWeight="700">
              ضغط عالي &gt; 43%
            </text>
            <text x="500" y="122" textAnchor="end" fill="#06150F" fontSize="13" fontWeight="600">
              صندوق الطوارئ المطلوب: موظف ثابت (3 شهور) · يعول أسرة (6 شهور) · دخل حر (9–12 شهر)
            </text>
            <rect x="20" y="138" width="480" height="10" rx="5" fill="#C4D3CB" />
            <rect x="20" y="138" width="160" height="10" rx="5" fill="#06281E" />
          </svg>
        </figure>
      );

    case 'apr-trap':
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 175" className="h-auto w-full" role="img" aria-label="مقارنة الفايدة الثابتة بالمتناقصة الحقيقية">
            <text x="500" y="24" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              الرقم المعلن مقابل التكلفة الفعلية (APR) على 3 سنين
            </text>
            <text x="500" y="64" textAnchor="end" fill="#06150F" fontSize="13" fontWeight="600">
              فايدة ثابتة معلنة
            </text>
            <rect x="220" y="46" width="160" height="26" rx="13" fill="#0A6B4C" />
            <text x="210" y="64" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="700">
              14%
            </text>
            <text x="500" y="114" textAnchor="end" fill="#06150F" fontSize="13" fontWeight="600">
              التكلفة الحقيقية APR
            </text>
            <rect x="80" y="96" width="300" height="26" rx="13" fill="#FF5B47" />
            <text x="70" y="114" textAnchor="end" fill="#D93829" fontSize="14" fontWeight="700">
              ≈ 26%
            </text>
            <text x="500" y="156" textAnchor="end" fill="#06150F" opacity="0.7" fontSize="12">
              شامل تأثير السداد الشهري المتناقص + المصاريف الإدارية والتأمين الإجباري
            </text>
          </svg>
        </figure>
      );

    case 'tbills-vs-cd':
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 185" className="h-auto w-full" role="img" aria-label="أذون الخزانة بعد ضريبة 20% مقابل الشهادة والدهب">
            <text x="500" y="24" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              أذون الخزانة (قبل وبعد ضريبة 20%) مقابل الشهادة والدهب
            </text>
            {[
              { label: 'إذن خزانة (معلن)', val: '27.0%', w: 290, color: '#C4D3CB', text: '#06150F' },
              { label: 'إذن خزانة (صافي)', val: '21.6%', w: 232, color: '#06281E', text: '#06281E' },
              { label: 'شهادة 3 سنين', val: '≈ 21%', w: 225, color: '#0A6B4C', text: '#0A6B4C' },
              { label: 'دهب (حفظ قيمة)', val: '3+ سنين', w: 185, color: '#D97706', text: '#92400E' },
            ].map((row, idx) => (
              <g key={row.label} transform={`translate(0, ${44 + idx * 34})`}>
                <text x="500" y="18" textAnchor="end" fill="#06150F" fontSize="12" fontWeight="600">
                  {row.label}
                </text>
                <rect x={380 - row.w} y="4" width={row.w} height="20" rx="10" fill={row.color} />
                <text x={372 - row.w} y="18" textAnchor="end" fill={row.text} fontSize="12" fontWeight="700">
                  {row.val}
                </text>
              </g>
            ))}
          </svg>
        </figure>
      );

    case 'shariah-screen':
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 175" className="h-auto w-full" role="img" aria-label="حدود الفرز الشرعي AAOIFI و EGX 33">
            <text x="500" y="24" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              حدود الفرز الشرعي القصوى (AAOIFI مقابل EGX 33)
            </text>
            {[
              { x: 24, title: 'إيراد غير متوافق', aaoifi: '≤ 5%', egx: '≤ 10%' },
              { x: 188, title: 'ديون ربوية', aaoifi: '≤ 30%', egx: '≤ 33%' },
              { x: 352, title: 'استثمارات محرمة', aaoifi: '≤ 30%', egx: '≤ 33%' },
            ].map((card) => (
              <g key={card.title} transform={`translate(${card.x}, 44)`}>
                <rect width="144" height="110" rx="18" fill="#FFFFFF" stroke="#C4D3CB" />
                <text x="72" y="28" textAnchor="middle" fill="#06150F" fontSize="12" fontWeight="700">
                  {card.title}
                </text>
                <text x="72" y="60" textAnchor="middle" fill="#0A6B4C" fontSize="15" fontWeight="700">
                  AAOIFI {card.aaoifi}
                </text>
                <text x="72" y="88" textAnchor="middle" fill="#06281E" fontSize="14" fontWeight="600">
                  EGX 33 {card.egx}
                </text>
              </g>
            ))}
          </svg>
        </figure>
      );

    case 'graham-peg':
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 170" className="h-auto w-full" role="img" aria-label="القيمة العادلة وهامش الأمان">
            <text x="500" y="24" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              القيمة العادلة مقابل سعر السوق (هامش الأمان)
            </text>
            <rect x="40" y="54" width="440" height="32" rx="16" fill="#C4D3CB" />
            <rect x="40" y="54" width="320" height="32" rx="16" fill="#06281E" />
            <rect x="360" y="54" width="120" height="32" rx="16" fill="#10B981" />
            <text x="200" y="75" textAnchor="middle" fill="#FFFFFF" fontSize="13" fontWeight="700">
              سعر السوق: 35 ج.م
            </text>
            <text x="420" y="75" textAnchor="middle" fill="#06150F" fontSize="12" fontWeight="700">
              هامش أمان 26%
            </text>
            <text x="480" y="118" textAnchor="end" fill="#06281E" fontSize="13" fontWeight="700">
              القيمة العادلة التقديرية ≈ 47.4 ج.م
            </text>
            <text x="480" y="142" textAnchor="end" fill="#06150F" opacity="0.7" fontSize="12">
              هامش الأمان يحميك لو أرباح الشركة كانت أقل من المتوقع
            </text>
          </svg>
        </figure>
      );

    case 'ex-date-timeline':
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 170" className="h-auto w-full" role="img" aria-label="الجدول الزمني لتاريخ الاستحقاق Ex-Date">
            <text x="500" y="24" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              رحلة كوبون 2 ج.م على سهم سعره 20 ج.م
            </text>
            <line x1="60" y1="84" x2="460" y2="84" stroke="#06281E" strokeWidth="3" />
            {[
              { x: 420, top: 'نهاية الحق', bottom: 'السعر 20 ج.م (تستحق)', fill: '#10B981' },
              { x: 260, top: 'يوم Ex-Date', bottom: 'يفتح ≈ 18 ج.م (بدون حق)', fill: '#FF5B47' },
              { x: 100, top: 'يوم الصرف', bottom: 'الكاش ينزل حسابك', fill: '#06281E' },
            ].map((node) => (
              <g key={node.top}>
                <circle cx={node.x} cy="84" r="10" fill={node.fill} stroke="#FFFFFF" strokeWidth="3" />
                <text x={node.x} y="60" textAnchor="middle" fill="#06150F" fontSize="13" fontWeight="700">
                  {node.top}
                </text>
                <text x={node.x} y="118" textAnchor="middle" fill="#06150F" opacity="0.8" fontSize="11" fontWeight="600">
                  {node.bottom}
                </text>
              </g>
            ))}
          </svg>
        </figure>
      );

    case 'candlestick-ohlc':
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 190" className="h-auto w-full" role="img" aria-label="تشريح الشموع اليابانية OHLC">
            <text x="500" y="24" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              الشمعة الصاعدة (خضراء) مقابل الهابطة (حمراء) والمطرقة
            </text>
            {/* Bullish */}
            <line x1="110" y1="45" x2="110" y2="155" stroke="#0A6B4C" strokeWidth="3" />
            <rect x="92" y="70" width="36" height="60" rx="6" fill="#10B981" />
            <text x="110" y="176" textAnchor="middle" fill="#06150F" fontSize="12" fontWeight="700">
              صاعدة (إغلاق أعلى)
            </text>
            {/* Bearish */}
            <line x1="260" y1="45" x2="260" y2="155" stroke="#D93829" strokeWidth="3" />
            <rect x="242" y="70" width="36" height="60" rx="6" fill="#FF5B47" />
            <text x="260" y="176" textAnchor="middle" fill="#06150F" fontSize="12" fontWeight="700">
              هابطة (إغلاق أقل)
            </text>
            {/* Hammer */}
            <line x1="410" y1="55" x2="410" y2="155" stroke="#06281E" strokeWidth="3" />
            <rect x="394" y="60" width="32" height="22" rx="5" fill="#06281E" />
            <text x="410" y="176" textAnchor="middle" fill="#06150F" fontSize="12" fontWeight="700">
              مطرقة (رفض هبوط)
            </text>
          </svg>
        </figure>
      );

    case 'support-resistance':
    case 'moving-averages':
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 185" className="h-auto w-full" role="img" aria-label="الدعوم والمقاومات والمتوسطات">
            <text x="500" y="22" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              مستويات المقاومة (R1) والدعم (S1) واختراق السعر
            </text>
            <line x1="24" y1="62" x2="496" y2="62" stroke="#FF5B47" strokeWidth="2" strokeDasharray="6 4" />
            <text x="496" y="54" textAnchor="end" fill="#D93829" fontSize="12" fontWeight="700">
              مقاومة R1
            </text>
            <line x1="24" y1="142" x2="496" y2="142" stroke="#0A6B4C" strokeWidth="2" strokeDasharray="6 4" />
            <text x="496" y="160" textAnchor="end" fill="#0A6B4C" fontSize="12" fontWeight="700">
              دعم S1
            </text>
            <polyline
              fill="none"
              stroke="#06281E"
              strokeWidth="3"
              strokeLinecap="round"
              strokeLinejoin="round"
              points="36,136 98,74 156,138 228,68 290,132 360,54 420,64 486,34"
            />
          </svg>
        </figure>
      );

    case 'rsi-macd':
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 180" className="h-auto w-full" role="img" aria-label="مؤشر RSI مناطق التشبع 30 و 70">
            <text x="500" y="22" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              مؤشر القوة النسبية RSI (14) — مناطق التشبع
            </text>
            <rect x="24" y="42" width="472" height="28" fill="#FF5B47" opacity="0.16" />
            <rect x="24" y="126" width="472" height="28" fill="#10B981" opacity="0.2" />
            <line x1="24" y1="70" x2="496" y2="70" stroke="#D93829" strokeDasharray="5 4" />
            <line x1="24" y1="126" x2="496" y2="126" stroke="#0A6B4C" strokeDasharray="5 4" />
            <text x="34" y="60" fill="#D93829" fontSize="11" fontWeight="700">70 تشبع شرائي</text>
            <text x="34" y="144" fill="#0A6B4C" fontSize="11" fontWeight="700">30 تشبع بيعي</text>
            <polyline
              fill="none"
              stroke="#06281E"
              strokeWidth="2.8"
              points="30,110 90,136 150,95 220,56 290,88 360,138 430,84 490,62"
            />
          </svg>
        </figure>
      );

    case 'dca-rebalance':
    default:
      return (
        <figure className="rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-5">
          <svg viewBox="0 0 520 175" className="h-auto w-full" role="img" aria-label="توزيع المحفظة وإعادة التوازن">
            <text x="500" y="24" textAnchor="end" fill="#06150F" fontSize="14" fontWeight="600">
              مثال محفظة متوازنة (أسهم + نقدي + دهب)
            </text>
            <rect x="24" y="54" width="236" height="36" rx="10" fill="#06281E" />
            <text x="142" y="77" textAnchor="middle" fill="#FFFFFF" fontSize="13" fontWeight="700">
              أسهم ومؤشرات 50%
            </text>
            <rect x="266" y="54" width="180" height="36" rx="10" fill="#10B981" />
            <text x="356" y="77" textAnchor="middle" fill="#06150F" fontSize="13" fontWeight="700">
              نقدي ودخل ثابت 40%
            </text>
            <rect x="452" y="54" width="44" height="36" rx="10" fill="#D97706" />
            <text x="474" y="77" textAnchor="middle" fill="#FFFFFF" fontSize="12" fontWeight="700">
              10%
            </text>
            <text x="500" y="128" textAnchor="end" fill="#06150F" opacity="0.78" fontSize="12">
              الاستثمار الشهري الثابت (DCA) يبني النسب تدريجياً ويعيد التوازن بدون بيع
            </text>
          </svg>
        </figure>
      );
  }
}
