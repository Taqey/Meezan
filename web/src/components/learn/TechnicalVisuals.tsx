'use client';

import React, { useState } from 'react';

type CandleCat = 'all' | 'bullish' | 'bearish' | 'neutral';

interface CandleDef {
  id: string;
  nameAr: string;
  nameEn: string;
  cat: Exclude<CandleCat, 'all'>;
  meaning: string;
  candles: Array<{ x: number; o: number; c: number; h: number; l: number; bull: boolean }>;
}

const CANDLES_23: CandleDef[] = [
  // 9 Bullish Reversal
  { id: 'hammer', nameAr: 'المطرقة', nameEn: 'Hammer', cat: 'bullish', meaning: 'رفض هبوط قوي عند دعم: ذيل سفلي طويل وجسم صغير بالأعلى.', candles: [{ x: 35, o: 28, c: 22, h: 18, l: 74, bull: true }] },
  { id: 'inv-hammer', nameAr: 'المطرقة المقلوبة', nameEn: 'Inverted Hammer', cat: 'bullish', meaning: 'محاولة صعود بعد هبوط؛ يتأكد بإغلاق أخضر تالي.', candles: [{ x: 35, o: 62, c: 54, h: 16, l: 68, bull: true }] },
  { id: 'bull-engulf', nameAr: 'الابتلاع الشرائي', nameEn: 'Bullish Engulfing', cat: 'bullish', meaning: 'شمعة خضراء ضخمة تبتلع جسم الشمعة الحمراء السابقة بالكامل.', candles: [{ x: 24, o: 38, c: 58, h: 32, l: 64, bull: false }, { x: 46, o: 64, c: 22, h: 16, l: 70, bull: true }] },
  { id: 'piercing', nameAr: 'الخط الثاقب', nameEn: 'Piercing Line', cat: 'bullish', meaning: 'تفتح بفجوة هابطة وتغلق فوق منتصف الشمعة الحمراء السابقة.', candles: [{ x: 24, o: 24, c: 62, h: 18, l: 68, bull: false }, { x: 46, o: 70, c: 38, h: 32, l: 74, bull: true }] },
  { id: 'morning-star', nameAr: 'نجمة الصباح', nameEn: 'Morning Star', cat: 'bullish', meaning: '3 شموع: هبوط قوي، ثم شمعة حيرة صغيرة، ثم صعود قوي.', candles: [{ x: 16, o: 22, c: 56, h: 16, l: 62, bull: false }, { x: 35, o: 62, c: 65, h: 56, l: 72, bull: true }, { x: 54, o: 58, c: 24, h: 18, l: 64, bull: true }] },
  { id: 'three-white', nameAr: 'الجنود الثلاثة البيض', nameEn: 'Three White Soldiers', cat: 'bullish', meaning: '3 شموع خضراء متتالية قوية بأجسام كبيرة وذيول قصيرة.', candles: [{ x: 16, o: 72, c: 54, h: 50, l: 76, bull: true }, { x: 35, o: 56, c: 38, h: 34, l: 60, bull: true }, { x: 54, o: 40, c: 20, h: 16, l: 44, bull: true }] },
  { id: 'bull-harami', nameAr: 'الحرامي الشرائي', nameEn: 'Bullish Harami', cat: 'bullish', meaning: 'شمعة خضراء صغيرة تقع بالكامل داخل جسم حمراء كبيرة.', candles: [{ x: 24, o: 20, c: 68, h: 14, l: 74, bull: false }, { x: 46, o: 52, c: 38, h: 34, l: 56, bull: true }] },
  { id: 'tweezer-bot', nameAr: 'قاع الملقط', nameEn: 'Tweezer Bottom', cat: 'bullish', meaning: 'شمعتان متتاليتان بنفس القاع تماماً عند مستوى دعم.', candles: [{ x: 24, o: 34, c: 62, h: 28, l: 72, bull: false }, { x: 46, o: 60, c: 30, h: 24, l: 72, bull: true }] },
  { id: 'dragonfly', nameAr: 'دوجي اليعسوب', nameEn: 'Dragonfly Doji', cat: 'bullish', meaning: 'افتتاح وإغلاق عند القمة مع ذيل سفلي طويل جداً.', candles: [{ x: 35, o: 22, c: 23, h: 20, l: 74, bull: true }] },

  // 9 Bearish Reversal
  { id: 'hanging', nameAr: 'الرجل المشنوق', nameEn: 'Hanging Man', cat: 'bearish', meaning: 'تظهر في قمة صاعدة وتحذر من ضعف المشترين.', candles: [{ x: 35, o: 22, c: 28, h: 18, l: 74, bull: false }] },
  { id: 'shooting', nameAr: 'الشهاب', nameEn: 'Shooting Star', cat: 'bearish', meaning: 'رفض صعود عند مقاومة: ذيل علوي طويل وجسم صغير بالأسفل.', candles: [{ x: 35, o: 60, c: 66, h: 14, l: 72, bull: false }] },
  { id: 'bear-engulf', nameAr: 'الابتلاع البيعي', nameEn: 'Bearish Engulfing', cat: 'bearish', meaning: 'شمعة حمراء ضخمة تبتلع جسم الخضراء السابقة بالكامل.', candles: [{ x: 24, o: 56, c: 36, h: 30, l: 62, bull: true }, { x: 46, o: 22, c: 66, h: 16, l: 72, bull: false }] },
  { id: 'dark-cloud', nameAr: 'السحابة القاتمة', nameEn: 'Dark Cloud Cover', cat: 'bearish', meaning: 'تفتح أعلى القمة وتغلق تحت منتصف الشمعة الخضراء السابقة.', candles: [{ x: 24, o: 64, c: 26, h: 20, l: 70, bull: true }, { x: 46, o: 18, c: 50, h: 14, l: 56, bull: false }] },
  { id: 'evening-star', nameAr: 'نجمة المساء', nameEn: 'Evening Star', cat: 'bearish', meaning: '3 شموع: صعود، ثم حيرة في القمة، ثم هبوط قوي.', candles: [{ x: 16, o: 64, c: 28, h: 22, l: 70, bull: true }, { x: 35, o: 20, c: 24, h: 14, l: 30, bull: false }, { x: 54, o: 28, c: 64, h: 24, l: 70, bull: false }] },
  { id: 'three-crows', nameAr: 'الغربان الثلاثة السود', nameEn: 'Three Black Crows', cat: 'bearish', meaning: '3 شموع حمراء هابطة متتالية تعكس سيطرة البيع.', candles: [{ x: 16, o: 20, c: 38, h: 16, l: 42, bull: false }, { x: 35, o: 36, c: 54, h: 32, l: 58, bull: false }, { x: 54, o: 52, c: 72, h: 48, l: 76, bull: false }] },
  { id: 'bear-harami', nameAr: 'الحرامي البيعي', nameEn: 'Bearish Harami', cat: 'bearish', meaning: 'شمعة حمراء صغيرة محصورة داخل جسم خضراء كبيرة.', candles: [{ x: 24, o: 68, c: 20, h: 14, l: 74, bull: true }, { x: 46, o: 36, c: 50, h: 32, l: 54, bull: false }] },
  { id: 'tweezer-top', nameAr: 'قمة الملقط', nameEn: 'Tweezer Top', cat: 'bearish', meaning: 'شمعتان متتاليتان بنفس القمة تماماً عند مقاومة.', candles: [{ x: 24, o: 60, c: 28, h: 18, l: 64, bull: true }, { x: 46, o: 28, c: 60, h: 18, l: 64, bull: false }] },
  { id: 'gravestone', nameAr: 'دوجي شاهد القبر', nameEn: 'Gravestone Doji', cat: 'bearish', meaning: 'افتتاح وإغلاق عند القاع مع ذيل علوي طويل.', candles: [{ x: 35, o: 68, c: 69, h: 16, l: 72, bull: false }] },

  // 5 Continuation / Indecision
  { id: 'doji', nameAr: 'الدوجي القياسية', nameEn: 'Standard Doji', cat: 'neutral', meaning: 'تساوي الافتتاح والإغلاق: توازن وحيرة بين المشترين والبائعين.', candles: [{ x: 35, o: 45, c: 46, h: 22, l: 68, bull: true }] },
  { id: 'long-doji', nameAr: 'دوجي طويلة الأرجل', nameEn: 'Long-Legged Doji', cat: 'neutral', meaning: 'تذبذب عنيف صعوداً وهبوطاً ينتهي بحيرة عند نقطة البداية.', candles: [{ x: 35, o: 45, c: 46, h: 10, l: 80, bull: true }] },
  { id: 'spinning', nameAr: 'القمة الدوارة', nameEn: 'Spinning Top', cat: 'neutral', meaning: 'جسم صغير في المنتصف وذيلان متقاربان: ضعف الزخم الحالي.', candles: [{ x: 35, o: 40, c: 50, h: 18, l: 72, bull: true }] },
  { id: 'marubozu', nameAr: 'الماروبوزو', nameEn: 'Marubozu', cat: 'neutral', meaning: 'جسم كامل بدون ذيول: سيطرة مطلقة للمشترين أو البائعين.', candles: [{ x: 24, o: 72, c: 18, h: 18, l: 72, bull: true }, { x: 46, o: 18, c: 72, h: 18, l: 72, bull: false }] },
  { id: 'three-methods', nameAr: 'الطرق الثلاث', nameEn: 'Three Methods', cat: 'neutral', meaning: 'استراحة هادئة بـ 3 شموع صغيرة داخل اتجاه قوي ثم استكمال المسار.', candles: [{ x: 14, o: 70, c: 22, h: 18, l: 74, bull: true }, { x: 28, o: 32, c: 42, h: 28, l: 46, bull: false }, { x: 42, o: 40, c: 50, h: 36, l: 54, bull: false }, { x: 56, o: 46, c: 14, h: 10, l: 50, bull: true }] },
];

export function CandlestickAtlas() {
  const [cat, setCat] = useState<CandleCat>('all');
  const list = cat === 'all' ? CANDLES_23 : CANDLES_23.filter((c) => c.cat === cat);

  return (
    <div className="mt-5">
      {/* Candle Anatomy Mini Banner */}
      <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] mb-4 flex flex-wrap items-center justify-between gap-4">
        <div className="text-[13.5px] leading-relaxed">
          <strong className="block mb-1">تشريح الشمعة اليابانية:</strong>
          الجسم يوضح المسافة بين <strong>الافتتاح (Open)</strong> و<strong>الإغلاق (Close)</strong>، والذيل يوضح أعلى قمة (High) وأدنى قاع (Low). الذيل الطويل يعني رفض السعر في ذلك الاتجاه.
        </div>
        <svg viewBox="0 0 120 76" className="w-28 h-20 flex-shrink-0">
          <line x1="35" y1="8" x2="35" y2="68" stroke="#10b981" strokeWidth="2" />
          <rect x="27" y="22" width="16" height="30" rx="2" fill="#10b981" />
          <line x1="85" y1="8" x2="85" y2="68" stroke="#ef4444" strokeWidth="2" />
          <rect x="77" y="24" width="16" height="28" rx="2" fill="#ef4444" />
        </svg>
      </div>

      {/* Category Filter */}
      <div className="flex flex-wrap gap-2 mb-4">
        {[
          { id: 'all', label: 'كل الأنماط (23)' },
          { id: 'bullish', label: 'انعكاس صاعد (9)' },
          { id: 'bearish', label: 'انعكاس هابط (9)' },
          { id: 'neutral', label: 'استمرار وحيرة (5)' },
        ].map((f) => (
          <button
            key={f.id}
            type="button"
            onClick={() => setCat(f.id as CandleCat)}
            className={`px-3.5 py-1.5 rounded-full text-[12.5px] font-bold border cursor-pointer ${
              cat === f.id
                ? 'bg-[var(--accent)] text-[var(--accent-fg)] border-[var(--accent)]'
                : 'bg-[var(--bg)] border-[var(--border)] text-[var(--ink-secondary)]'
            }`}
          >
            {f.label}
          </button>
        ))}
      </div>

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
        {list.map((p) => (
          <div key={p.id} className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex gap-3 items-center">
            <svg viewBox="0 0 70 88" className="w-16 h-20 flex-shrink-0 rounded-xl bg-[#0b1320] p-1">
              {p.candles.map((c, idx) => {
                const top = Math.min(c.o, c.c);
                const height = Math.max(3, Math.abs(c.c - c.o));
                const color = c.bull ? '#10b981' : '#f87171';
                return (
                  <g key={idx}>
                    <line x1={c.x} y1={c.h} x2={c.x} y2={c.l} stroke={color} strokeWidth="1.8" />
                    <rect x={c.x - 5} y={top} width="10" height={height} rx="1.5" fill={color} />
                  </g>
                );
              })}
            </svg>
            <div>
              <strong className="block text-[14px]">{p.nameAr}</strong>
              <span className="num-ltr block text-[11px] text-[var(--accent)] font-bold mb-1">{p.nameEn}</span>
              <p className="text-[12px] text-[var(--ink-secondary)] m-0 leading-snug">{p.meaning}</p>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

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
      <svg viewBox="0 0 400 150" className="w-full h-44">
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
    <div className="mt-5 grid grid-cols-1 md:grid-cols-2 gap-4">
      <div className="p-4 rounded-2xl bg-[#0b1320] text-white">
        <strong className="block text-[13.5px] mb-2">التقاطع الذهبي vs تقاطع الموت (SMA 50 / 200)</strong>
        <svg viewBox="0 0 280 130" className="w-full h-36">
          {/* SMA 200 */}
          <path d="M 15 88 Q 100 84 150 72 T 265 62" fill="none" stroke="#d4a14a" strokeWidth="2.2" strokeDasharray="5 3" />
          {/* SMA 50 */}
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
        <strong className="block text-[13.5px] mb-2">الارتداد على EMA 9 / 20 وخط المؤسسات VWAP</strong>
        <svg viewBox="0 0 280 130" className="w-full h-36">
          {/* VWAP */}
          <path d="M 15 96 L 265 44" fill="none" stroke="#8b5cf6" strokeWidth="2" strokeDasharray="4 3" />
          {/* EMA 20 */}
          <path d="M 15 92 Q 95 76 155 56 T 265 24" fill="none" stroke="#10b981" strokeWidth="2.2" />
          {/* Price */}
          <path d="M 20 90 L 55 72 L 82 78 L 122 52 L 152 57 L 195 34 L 222 39 L 260 16" fill="none" stroke="#38bdf8" strokeWidth="2.4" />
          <circle cx="82" cy="78" r="3.5" fill="#10b981" />
          <circle cx="152" cy="57" r="3.5" fill="#10b981" />
          <circle cx="222" cy="39" r="3.5" fill="#10b981" />
        </svg>
        <p className="text-[12px] text-[#cbd5e1] m-0">
          في الاتجاه الصاعد يعمل <span className="text-[#10b981] font-bold">EMA 20</span> كدعم متحرك، وبقاء السعر فوق <span className="text-[#8b5cf6] font-bold">VWAP</span> يؤكد سيولة المؤسسات.
        </p>
      </div>
    </div>
  );
}

export function IndicatorsGallery() {
  const items = [
    {
      name: 'RSI (14)',
      desc: 'فوق 70 تشبع شرائي، تحت 30 تشبع بيعي، والانحراف (Divergence) يكشف ضعف الاتجاه.',
      color: '#10b981',
      svg: (
        <svg viewBox="0 0 220 72" className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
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
        <svg viewBox="0 0 220 72" className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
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
        <svg viewBox="0 0 220 72" className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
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
        <svg viewBox="0 0 220 72" className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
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
        <svg viewBox="0 0 220 72" className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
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
        <svg viewBox="0 0 220 72" className="w-full h-20 rounded-xl bg-[#070d16] mb-2.5">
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
