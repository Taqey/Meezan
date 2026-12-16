'use client';

import React, { useState } from 'react';

export function SupportResistanceDiagram() {
  const [breakout, setBreakout] = useState(false);

  return (
    <div className="mt-5 p-5 rounded-2xl bg-[#0b1320] text-white">
      <div className="flex flex-wrap items-center justify-between gap-3 mb-3">
        <strong className="text-[14px]">رسم تفاعلي: الدعم والمقاومة وتبادل الأدوار</strong>
        <button
          type="button"
          onClick={() => setBreakout((v) => !v)}
          className="px-3.5 py-1.5 rounded-full bg-[#10b981] text-[#052e20] text-[12px] font-bold cursor-pointer"
        >
          {breakout ? 'إعادة الوضع الأساسي' : 'اختبر اختراق المقاومة (تبادل الأدوار)'}
        </button>
      </div>
      <svg viewBox="0 0 400 150" style={{ direction: 'ltr' }} className="w-full h-44">
        {/* Resistance Zone */}
        <rect x="20" y="42" width="360" height="10" fill={breakout ? 'rgba(16,185,129,0.22)' : 'rgba(248,113,113,0.22)'} />
        <line x1="20" y1="47" x2="380" y2="47" stroke={breakout ? '#10b981' : '#f87171'} strokeDasharray="5 4" strokeWidth="1.5" />
        {/* Support Zone */}
        <rect x="20" y="112" width="360" height="10" fill="rgba(16,185,129,0.2)" />
        <line x1="20" y1="117" x2="380" y2="117" stroke="#10b981" strokeDasharray="5 4" strokeWidth="1.5" />
        {/* Price Path */}
        <path
          d={
            breakout
              ? 'M 30 115 L 85 50 L 145 114 L 210 49 L 250 18 L 295 46 L 365 14'
              : 'M 30 115 L 95 50 L 165 114 L 235 50 L 305 113 L 360 64'
          }
          fill="none"
          stroke="#38bdf8"
          strokeWidth="2.8"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
      </svg>
      <p className="text-[12.5px] text-[#cbd5e1] m-0">
        {breakout
          ? 'بعد الاختراق القوي للمقاومة، تحوّلت المقاومة السابقة إلى منطقة دعم جديدة يرتد منها السعر.'
          : 'السعر يرتد صعوداً من منطقة الدعم (قاعين+) ويهبط من منطقة المقاومة (قمتين+).'}
      </p>
    </div>
  );
}

export function PriceChannelDiagram() {
  return (
    <div className="mt-5 grid grid-cols-1 md:grid-cols-3 gap-4">
      <div className="p-4 rounded-2xl bg-[#0b1320] text-white">
        <strong className="block text-[13.5px] mb-2 text-[#10b981]">1. القناة السعرية الصاعدة</strong>
        <svg viewBox="0 0 260 120" className="w-full h-32">
          <line x1="20" y1="100" x2="240" y2="40" stroke="#10b981" strokeWidth="2" />
          <line x1="20" y1="62" x2="240" y2="8" stroke="#f87171" strokeWidth="2" strokeDasharray="4 3" />
          <path d="M 28 96 L 68 54 L 110 75 L 155 32 L 192 52 L 232 14" fill="none" stroke="#38bdf8" strokeWidth="2.4" strokeLinecap="round" strokeLinejoin="round" />
          <circle cx="28" cy="96" r="3.5" fill="#10b981" />
          <circle cx="110" cy="75" r="3.5" fill="#10b981" />
          <circle cx="192" cy="52" r="3.5" fill="#10b981" />
        </svg>
        <p className="text-[12px] text-[#cbd5e1] m-0">قيعان وقمم صاعدة: اشترِ عند ارتداد السعر من الخط السفلي الأخضر.</p>
      </div>

      <div className="p-4 rounded-2xl bg-[#0b1320] text-white">
        <strong className="block text-[13.5px] mb-2 text-[#f87171]">2. القناة السعرية الهابطة</strong>
        <svg viewBox="0 0 260 120" className="w-full h-32">
          <line x1="20" y1="18" x2="240" y2="76" stroke="#f87171" strokeWidth="2" />
          <line x1="20" y1="54" x2="240" y2="112" stroke="#10b981" strokeWidth="2" strokeDasharray="4 3" />
          <path d="M 28 22 L 72 64 L 112 42 L 156 88 L 196 66 L 234 106" fill="none" stroke="#38bdf8" strokeWidth="2.4" strokeLinecap="round" strokeLinejoin="round" />
          <circle cx="28" cy="22" r="3.5" fill="#f87171" />
          <circle cx="112" cy="42" r="3.5" fill="#f87171" />
          <circle cx="196" cy="66" r="3.5" fill="#f87171" />
        </svg>
        <p className="text-[12px] text-[#cbd5e1] m-0">قمم وقيعان هابطة: تجنب الشراء قبل اختراق السقف العلوي الأحمر.</p>
      </div>

      <div className="p-4 rounded-2xl bg-[#0b1320] text-white">
        <strong className="block text-[13.5px] mb-2 text-[#d4a14a]">3. القناة العرضية (التجميع)</strong>
        <svg viewBox="0 0 260 120" className="w-full h-32">
          <line x1="20" y1="30" x2="240" y2="30" stroke="#f87171" strokeWidth="2" strokeDasharray="4 3" />
          <line x1="20" y1="92" x2="240" y2="92" stroke="#10b981" strokeWidth="2" />
          <path d="M 28 90 L 66 33 L 106 89 L 148 33 L 188 88 L 222 32 L 242 14" fill="none" stroke="#38bdf8" strokeWidth="2.4" strokeLinecap="round" strokeLinejoin="round" />
        </svg>
        <p className="text-[12px] text-[#cbd5e1] m-0">حركة أفقية بين دعم ومقاومة ثابتين حتى يحدث اختراق قوي.</p>
      </div>
    </div>
  );
}

export function MovingAveragesDiagram() {
  return (
    <div className="mt-5 flex flex-col gap-4">
      {/* Multi-period MA ribbon */}
      <div className="p-5 rounded-2xl bg-[#0b1320] text-white">
        <strong className="block text-[14px] mb-1">
          مقارنة الفترات الزمنية المتعارف عليها للمتوسطات (9 · 20 · 55 · 200 جلسة)
        </strong>
        <p className="text-[12px] text-[#94a3b8] m-0 mb-3">
          رقم المتوسط = عدد جلسات التداول السابقة الداخلة في الحساب (مثلاً 55 = متوسط آخر ~55 جلسة تداول ≈ شهرين ونصف).
        </p>
        <svg viewBox="0 0 420 140" style={{ direction: 'ltr' }} className="w-full h-40">
          {/* Price */}
          <path d="M 15 118 L 55 104 L 85 112 L 130 82 L 165 92 L 215 58 L 250 70 L 305 34 L 345 46 L 402 18" fill="none" stroke="#e2e8f0" strokeWidth="1.5" opacity="0.65" />
          {/* EMA 9 (fast) */}
          <path d="M 15 115 Q 90 100 165 82 T 305 42 T 402 22" fill="none" stroke="#38bdf8" strokeWidth="2.2" />
          {/* EMA 20 */}
          <path d="M 15 118 Q 100 106 185 88 T 325 54 T 402 36" fill="none" stroke="#10b981" strokeWidth="2.2" />
          {/* EMA 55 (Fibonacci medium) */}
          <path d="M 15 122 Q 130 112 220 94 T 402 58" fill="none" stroke="#d4a14a" strokeWidth="2.4" />
          {/* SMA 200 (long-term) */}
          <path d="M 15 126 Q 170 120 270 108 T 402 88" fill="none" stroke="#f87171" strokeWidth="2.4" strokeDasharray="5 3" />
        </svg>
        <div className="flex flex-wrap gap-3 mt-2 text-[11.5px]">
          <span className="text-[#38bdf8] font-bold">● EMA 9 (~أسبوعين: سريع جداً للمضارب)</span>
          <span className="text-[#10b981] font-bold">● EMA 20 (~شهر: دعم ارتداد قصير)</span>
          <span className="text-[#d4a14a] font-bold">● EMA 55 (رقم فيبوناتشي ~ربع سنة: دعم متوسط قوي)</span>
          <span className="text-[#f87171] font-bold">● SMA 200 (~سنة تداول: خط الاتجاه الرئيسي للمؤسسات)</span>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div className="p-4 rounded-2xl bg-[#0b1320] text-white">
          <strong className="block text-[13.5px] mb-2">التقاطع الذهبي vs تقاطع الموت (SMA 50 / 200)</strong>
          <svg viewBox="0 0 280 130" style={{ direction: 'ltr' }} className="w-full h-36">
            <path d="M 15 88 Q 100 84 150 72 T 265 62" fill="none" stroke="#d4a14a" strokeWidth="2.2" strokeDasharray="5 3" />
            <path d="M 15 106 Q 75 96 112 74 T 195 26 Q 230 34 265 82" fill="none" stroke="#10b981" strokeWidth="2.5" />
            <circle cx="112" cy="76" r="5" fill="#10b981" />
            <text x="88" y="64" fill="#10b981" fontSize="9" fontWeight="bold">Golden Cross</text>
            <circle cx="246" cy="64" r="5" fill="#f87171" />
            <text x="198" y="102" fill="#f87171" fontSize="9" fontWeight="bold">Death Cross</text>
          </svg>
          <p className="text-[12px] text-[#cbd5e1] m-0">
            صعود <span className="text-[#10b981] font-bold">SMA 50</span> فوق <span className="text-[#d4a14a] font-bold">SMA 200</span> إشارة صعود طويلة، والعكس إشارة ضعف.
          </p>
        </div>

        <div className="p-4 rounded-2xl bg-[#0b1320] text-white">
          <strong className="block text-[13.5px] mb-2">الارتداد على EMA 20/55 وخط المؤسسات VWAP</strong>
          <svg viewBox="0 0 280 130" style={{ direction: 'ltr' }} className="w-full h-36">
            <path d="M 15 96 L 265 44" fill="none" stroke="#8b5cf6" strokeWidth="2" strokeDasharray="4 3" />
            <path d="M 15 92 Q 95 76 155 56 T 265 24" fill="none" stroke="#10b981" strokeWidth="2.2" />
            <path d="M 20 90 L 55 72 L 82 78 L 122 52 L 152 57 L 195 34 L 222 39 L 260 16" fill="none" stroke="#38bdf8" strokeWidth="2.4" />
            <circle cx="82" cy="78" r="3.5" fill="#10b981" />
            <circle cx="152" cy="57" r="3.5" fill="#10b981" />
            <circle cx="222" cy="39" r="3.5" fill="#10b981" />
          </svg>
          <p className="text-[12px] text-[#cbd5e1] m-0">
            في الاتجاه الصاعد يعمل <span className="text-[#10b981] font-bold">EMA 20 / 55</span> كدعم متحرك، وبقاء السعر فوق <span className="text-[#8b5cf6] font-bold">VWAP</span> يؤكد سيولة المؤسسات.
          </p>
        </div>
      </div>
    </div>
  );
}

