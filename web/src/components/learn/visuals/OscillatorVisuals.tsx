'use client';

import React from 'react';

export function RsiDiagram() {
  return (
    <div className="mt-5 grid grid-cols-1 md:grid-cols-2 gap-4">
      <div className="p-4 rounded-2xl bg-[#0b1320] text-white">
        <strong className="block text-[13.5px] mb-2 text-[#10b981]">1. مناطق التشبع البيعي (30) والشرائي (70)</strong>
        <svg viewBox="0 0 280 120" style={{ direction: 'ltr' }} className="w-full h-36">
          <rect x="10" y="14" width="260" height="22" fill="rgba(248,113,113,0.12)" />
          <rect x="10" y="84" width="260" height="22" fill="rgba(16,185,129,0.12)" />
          <line x1="10" y1="36" x2="270" y2="36" stroke="#f87171" strokeDasharray="4 3" />
          <line x1="10" y1="84" x2="270" y2="84" stroke="#10b981" strokeDasharray="4 3" />
          <text x="14" y="32" fill="#f87171" fontSize="9">70 (تشبع شرائي)</text>
          <text x="14" y="96" fill="#10b981" fontSize="9">30 (تشبع بيعي)</text>
          <path d="M 20 65 L 65 96 L 110 52 L 165 22 L 210 62 L 255 30" fill="none" stroke="#38bdf8" strokeWidth="2.4" />
          <circle cx="65" cy="96" r="4.5" fill="#10b981" />
          <circle cx="165" cy="22" r="4.5" fill="#f87171" />
        </svg>
        <p className="text-[12px] text-[#cbd5e1] m-0">الارتداد صعوداً من تحت 30 عند دعم قوي يعطي إشارة دخول عالية الجودة.</p>
      </div>
      <div className="p-4 rounded-2xl bg-[#0b1320] text-white">
        <strong className="block text-[13.5px] mb-2 text-[#d4a14a]">2. الانحراف الإيجابي (Bullish Divergence)</strong>
        <svg viewBox="0 0 280 120" style={{ direction: 'ltr' }} className="w-full h-36">
          {/* Price making lower low */}
          <path d="M 25 22 L 85 48 L 130 30 L 185 60 L 255 24" fill="none" stroke="#e2e8f0" strokeWidth="2" />
          <line x1="85" y1="48" x2="185" y2="60" stroke="#f87171" strokeDasharray="3 2" />
          <text x="15" y="16" fill="#cbd5e1" fontSize="8">السعر: قاع أقل</text>
          {/* RSI making higher low */}
          <path d="M 25 82 L 85 106 L 130 88 L 185 92 L 255 72" fill="none" stroke="#10b981" strokeWidth="2.3" />
          <line x1="85" y1="106" x2="185" y2="92" stroke="#10b981" strokeDasharray="3 2" />
          <text x="15" y="77" fill="#10b981" fontSize="8">RSI: قاع أعلى (انحراف إيجابي)</text>
        </svg>
        <p className="text-[12px] text-[#cbd5e1] m-0">السعر يسجل قاعاً أدنى بينما RSI يسجل قاعاً أعلى = ضعف البائعين وقرب الانعكاس.</p>
      </div>
    </div>
  );
}

export function MacdDiagram() {
  return (
    <div className="mt-5 p-5 rounded-2xl bg-[#0b1320] text-white">
      <strong className="block text-[14px] mb-2 text-[#d4a14a]">مؤشر الماكد (MACD): تقاطع الإشارة + خط الصفر + الهيستوجرام</strong>
      <svg viewBox="0 0 400 130" style={{ direction: 'ltr' }} className="w-full h-36">
        <line x1="15" y1="70" x2="385" y2="70" stroke="#475569" strokeWidth="1.2" />
        <text x="355" y="66" fill="#94a3b8" fontSize="9">Zero</text>
        {[35, 55, 75, 95, 115, 135, 155, 175, 195, 215, 235, 255, 275, 295, 315, 335].map((x, idx) => {
          const h = idx < 5 ? -(14 + idx * 3) : idx < 7 ? -(12 - (idx - 5) * 5) : 6 + (idx - 7) * 4;
          return <rect key={x} x={x} y={h >= 0 ? 70 - h : 70} width="10" height={Math.abs(h)} fill={h >= 0 ? '#10b981' : '#f87171'} opacity="0.7" />;
        })}
        <path d="M 20 98 Q 115 104 175 68 T 365 24" fill="none" stroke="#38bdf8" strokeWidth="2.4" />
        <path d="M 20 88 Q 125 100 190 74 T 365 36" fill="none" stroke="#d4a14a" strokeWidth="2" strokeDasharray="4 3" />
        <circle cx="152" cy="82" r="4.5" fill="#10b981" />
        <text x="128" y="116" fill="#10b981" fontSize="9" fontWeight="bold">تقاطع صاعد</text>
      </svg>
      <p className="text-[12px] text-[#cbd5e1] m-0">
        اختراق خط <span className="text-[#38bdf8] font-bold">MACD</span> فوق خط <span className="text-[#d4a14a] font-bold">Signal</span> مع تحول الهيستوجرام للأخضر فوق خط الصفر يؤكد تسارع الزخم الصاعد.
      </p>
    </div>
  );
}

export function StochasticDiagram() {
  return (
    <div className="mt-5 p-5 rounded-2xl bg-[#0b1320] text-white">
      <strong className="block text-[14px] mb-2 text-[#38bdf8]">مؤشر Stochastic: تقاطع %K و %D داخل مناطق 20 و 80</strong>
      <svg viewBox="0 0 400 120" className="w-full h-36">
        <line x1="15" y1="24" x2="385" y2="24" stroke="#f87171" strokeDasharray="4 3" />
        <line x1="15" y1="96" x2="385" y2="96" stroke="#10b981" strokeDasharray="4 3" />
        <text x="18" y="20" fill="#f87171" fontSize="9">80 (تشبع شرائي)</text>
        <text x="18" y="108" fill="#10b981" fontSize="9">20 (تشبع بيعي)</text>
        <path d="M 25 88 Q 65 108 100 94 T 190 22 T 270 96 T 365 26" fill="none" stroke="#38bdf8" strokeWidth="2.3" />
        <path d="M 25 82 Q 70 105 110 96 T 202 28 T 282 92 T 365 34" fill="none" stroke="#f87171" strokeWidth="1.8" strokeDasharray="4 2" />
        <circle cx="96" cy="96" r="4.5" fill="#10b981" />
        <circle cx="272" cy="94" r="4.5" fill="#10b981" />
      </svg>
      <p className="text-[12px] text-[#cbd5e1] m-0">
        عندما يقطع الخط السريع <span className="text-[#38bdf8] font-bold">%K</span> الخط البطيء <span className="text-[#f87171] font-bold">%D</span> لأعلى تحت مستوى 20، تكون إشارة ارتداد سريعة ممتازة عند الدعم.
      </p>
    </div>
  );
}

export function VolumeObvDiagram() {
  return (
    <div className="mt-5 grid grid-cols-1 md:grid-cols-2 gap-4">
      <div className="p-4 rounded-2xl bg-[#0b1320] text-white">
        <strong className="block text-[13.5px] mb-2 text-[#10b981]">1. اختراق حقيقي (Volume ضخم)</strong>
        <svg viewBox="0 0 260 120" className="w-full h-32">
          <line x1="15" y1="44" x2="245" y2="44" stroke="#f87171" strokeDasharray="4 3" />
          <path d="M 20 62 L 75 46 L 125 56 L 175 24 L 235 14" fill="none" stroke="#38bdf8" strokeWidth="2.3" />
          {[25, 55, 85, 115, 145, 175, 205, 230].map((x, i) => (
            <rect key={x} x={x} y={110 - (i >= 5 ? 36 : 12 + (i % 2) * 5)} width="14" height={i >= 5 ? 36 : 12 + (i % 2) * 5} fill={i >= 5 ? '#10b981' : '#64748b'} opacity="0.8" />
          ))}
        </svg>
        <p className="text-[12px] text-[#cbd5e1] m-0">اختراق المقاومة مصحوباً بـ Volume ضعف المتوسط = دخول سيولة حقيقية.</p>
      </div>
      <div className="p-4 rounded-2xl bg-[#0b1320] text-white">
        <strong className="block text-[13.5px] mb-2 text-[#8b5cf6]">2. تجميع صامت يكشفه مؤشر OBV</strong>
        <svg viewBox="0 0 260 120" className="w-full h-32">
          <path d="M 20 42 L 80 46 L 140 40 L 200 44 L 245 18" fill="none" stroke="#cbd5e1" strokeWidth="1.8" />
          <path d="M 20 96 L 80 86 L 140 74 L 200 60 L 245 46" fill="none" stroke="#8b5cf6" strokeWidth="2.5" />
          <text x="18" y="34" fill="#cbd5e1" fontSize="8">السعر: عرضي</text>
          <text x="18" y="84" fill="#8b5cf6" fontSize="8">OBV: يصعد بقوة (تجميع)</text>
        </svg>
        <p className="text-[12px] text-[#cbd5e1] m-0">السعر يتحرك أفقياً بينما OBV يتصاعد باستمرار = تجميع هادئ قبل الانطلاقة.</p>
      </div>
    </div>
  );
}

export function BollingerDiagram() {
  return (
    <div className="mt-5 p-5 rounded-2xl bg-[#0b1320] text-white">
      <strong className="block text-[14px] mb-2 text-[#10b981]">بولينجر باند (Bollinger Bands): الانضغاط (Squeeze) ثم الانفجار السعري</strong>
      <svg viewBox="0 0 400 130" style={{ direction: 'ltr' }} className="w-full h-36">
        <path d="M 15 24 Q 100 48 185 48 T 385 16" fill="none" stroke="#f87171" strokeWidth="1.8" />
        <path d="M 15 64 L 185 64 Q 285 62 385 44" fill="none" stroke="#d4a14a" strokeWidth="1.5" strokeDasharray="4 3" />
        <path d="M 15 104 Q 100 80 185 80 T 385 112" fill="none" stroke="#10b981" strokeWidth="1.8" />
        <path d="M 20 66 L 75 56 L 130 72 L 185 62 L 245 42 L 315 26 L 378 18" fill="none" stroke="#38bdf8" strokeWidth="2.4" />
        <rect x="145" y="42" width="60" height="44" rx="8" fill="none" stroke="#d4a14a" strokeDasharray="3 2" />
        <text x="155" y="36" fill="#d4a14a" fontSize="9" fontWeight="bold">Squeeze</text>
      </svg>
      <p className="text-[12px] text-[#cbd5e1] m-0">
        عندما يضيق الحدان العلوي والسفلي بشدة (Squeeze)، يهدأ السهم قبل حركة انفجارية قوية تحددها شمعة الاختراق.
      </p>
    </div>
  );
}

export function AtrDiagram() {
  return (
    <div className="mt-5 p-5 rounded-2xl bg-[#0b1320] text-white">
      <strong className="block text-[14px] mb-2 text-[#38bdf8]">مؤشر ATR: تحديد وقف الخسارة الذكي بعيداً عن الضوضاء اليومية</strong>
      <svg viewBox="0 0 400 130" style={{ direction: 'ltr' }} className="w-full h-36">
        {/* Support line */}
        <line x1="20" y1="68" x2="380" y2="68" stroke="#10b981" strokeWidth="2" />
        <text x="24" y="62" fill="#10b981" fontSize="9" fontWeight="bold">منطقة الدعم (50.00 ج.م)</text>
        {/* Stop Loss line */}
        <line x1="20" y1="104" x2="380" y2="104" stroke="#f87171" strokeWidth="2" strokeDasharray="5 3" />
        <text x="24" y="117" fill="#f87171" fontSize="9" fontWeight="bold">وقف الخسارة الذكي = الدعم - (1.5 × ATR) = 47.75 ج.م</text>
        {/* Price bouncing safely without hitting ATR stop */}
        <path d="M 40 34 L 95 66 L 135 50 L 185 76 L 235 42 L 300 26 L 365 16" fill="none" stroke="#38bdf8" strokeWidth="2.4" />
        <circle cx="185" cy="76" r="4" fill="#d4a14a" />
        <text x="194" y="84" fill="#d4a14a" fontSize="8.5">ذيل كسر وهمي لم يضرب وقف ATR</text>
      </svg>
      <p className="text-[12px] text-[#cbd5e1] m-0">
        مثال عملي: لو الدعم 50 ج.م ومتوسط التذبذب اليومي ATR = 1.5 ج.م، ضع وقف الخسارة عند 47.75 ج.م لتحمي صفقتك من الذيول الوهمية.
      </p>
    </div>
  );
}
