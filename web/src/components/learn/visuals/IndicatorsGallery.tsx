'use client';

import React from 'react';

export function IndicatorsGallery() {
  const items = [
    {
      name: 'RSI (14)',
      desc: 'فوق 70 تشبع شرائي، تحت 30 تشبع بيعي، والانحراف (Divergence) يكشف ضعف الاتجاه.',
      color: '#10b981',
      svg: (
        <svg viewBox="0 0 220 72" style={{ direction: 'ltr' }} className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
          <line x1="10" y1="18" x2="210" y2="18" stroke="#f87171" strokeWidth="1" strokeDasharray="3 3" />
          <line x1="10" y1="54" x2="210" y2="54" stroke="#10b981" strokeWidth="1" strokeDasharray="3 3" />
          <text x="14" y="15" fill="#f87171" fontSize="8">70</text>
          <text x="14" y="64" fill="#10b981" fontSize="8">30</text>
          <path d="M 25 46 L 62 60 L 98 34 L 138 14 L 175 40 L 205 24" fill="none" stroke="#10b981" strokeWidth="2.2" />
          <circle cx="62" cy="60" r="3.5" fill="#10b981" />
          <circle cx="138" cy="14" r="3.5" fill="#f87171" />
        </svg>
      ),
    },
    {
      name: 'MACD',
      desc: 'تقاطع خط الماكد مع خط الإشارة + أعمدة الهيستوجرام لقياس الزخم.',
      color: '#d4a14a',
      svg: (
        <svg viewBox="0 0 220 72" style={{ direction: 'ltr' }} className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
          <line x1="10" y1="40" x2="210" y2="40" stroke="#475569" strokeWidth="1" />
          {[28, 42, 56, 70, 84, 98, 112, 126, 140, 154, 168, 182].map((x, idx) => {
            const h = idx < 4 ? -(10 + idx * 3) : 6 + (idx - 4) * 3.2;
            return (
              <rect
                key={x}
                x={x}
                y={h >= 0 ? 40 - h : 40}
                width="7"
                height={Math.abs(h)}
                fill={h >= 0 ? '#10b981' : '#f87171'}
                opacity="0.7"
              />
            );
          })}
          <path d="M 20 56 Q 90 48 135 28 T 205 16" fill="none" stroke="#38bdf8" strokeWidth="2" />
          <path d="M 20 50 Q 95 50 140 34 T 205 24" fill="none" stroke="#d4a14a" strokeWidth="1.8" strokeDasharray="3 2" />
        </svg>
      ),
    },
    {
      name: 'Stochastic',
      desc: 'تقاطع %K و %D عند مناطق 20 و 80 لتحديد نقاط الدخول القصيرة.',
      color: '#38bdf8',
      svg: (
        <svg viewBox="0 0 220 72" style={{ direction: 'ltr' }} className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
          <line x1="10" y1="16" x2="210" y2="16" stroke="#f87171" strokeWidth="1" strokeDasharray="3 3" />
          <line x1="10" y1="56" x2="210" y2="56" stroke="#10b981" strokeWidth="1" strokeDasharray="3 3" />
          <path d="M 20 58 Q 60 62 95 22 T 165 54 T 205 18" fill="none" stroke="#38bdf8" strokeWidth="2" />
          <path d="M 20 54 Q 65 64 102 28 T 170 50 T 205 24" fill="none" stroke="#f87171" strokeWidth="1.6" strokeDasharray="3 2" />
        </svg>
      ),
    },
    {
      name: 'Volume + OBV',
      desc: 'تأكيد الاختراق الحقيقي بحجم تداول مرتفع وكشف التجميع الصامت.',
      color: '#8b5cf6',
      svg: (
        <svg viewBox="0 0 220 72" style={{ direction: 'ltr' }} className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
          {[18, 32, 46, 60, 74, 88, 102, 116, 130, 144, 158, 172, 186].map((x, idx) => {
            const h = idx === 8 || idx === 9 ? 34 : 10 + (idx % 4) * 4;
            return <rect key={x} x={x} y={64 - h} width="8" height={h} fill={idx >= 8 ? '#10b981' : '#64748b'} opacity="0.75" />;
          })}
          <path d="M 18 46 L 74 44 L 116 40 L 144 20 L 195 14" fill="none" stroke="#8b5cf6" strokeWidth="2.2" />
        </svg>
      ),
    },
    {
      name: 'Bollinger Bands',
      desc: 'ضيق النطاق (Squeeze) يسبق غالباً حركة سعرية قوية.',
      color: '#10b981',
      svg: (
        <svg viewBox="0 0 220 72" style={{ direction: 'ltr' }} className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
          <path d="M 15 14 Q 80 28 125 28 T 205 10" fill="none" stroke="#f87171" strokeWidth="1.5" />
          <path d="M 15 58 Q 80 44 125 44 T 205 62" fill="none" stroke="#10b981" strokeWidth="1.5" />
          <path d="M 15 36 L 65 34 L 115 37 L 155 32 L 205 14" fill="none" stroke="#38bdf8" strokeWidth="2.2" />
          <text x="92" y="23" fill="#cbd5e1" fontSize="8">Squeeze</text>
        </svg>
      ),
    },
    {
      name: 'ATR + Fibonacci',
      desc: 'ATR لتحديد وقف الخسارة بذكاء، وفيبوناتشي لمستويات التصحيح 38.2% و 61.8%.',
      color: '#38bdf8',
      svg: (
        <svg viewBox="0 0 220 72" style={{ direction: 'ltr' }} className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
          <line x1="15" y1="26" x2="205" y2="26" stroke="#10b981" strokeWidth="1" strokeDasharray="3 3" />
          <line x1="15" y1="46" x2="205" y2="46" stroke="#d4a14a" strokeWidth="1" strokeDasharray="3 3" />
          <text x="170" y="23" fill="#10b981" fontSize="8">38.2%</text>
          <text x="170" y="43" fill="#d4a14a" fontSize="8">61.8%</text>
          <path d="M 20 62 L 85 14 L 135 46 L 195 16" fill="none" stroke="#38bdf8" strokeWidth="2.2" />
        </svg>
      ),
    },
  ];

  return (
    <div className="mt-5 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
      {items.map((ind) => (
        <div key={ind.name} className="p-4 rounded-2xl bg-[#0b1320] text-white">
          {ind.svg}
          <strong className="num-ltr block text-[14px] mb-1" style={{ color: ind.color }}>{ind.name}</strong>
          <p className="text-[12.5px] text-[#cbd5e1] m-0 leading-relaxed">{ind.desc}</p>
        </div>
      ))}
    </div>
  );
}

