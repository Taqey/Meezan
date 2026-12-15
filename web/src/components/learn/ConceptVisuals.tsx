'use client';

import React from 'react';
import { motion } from 'framer-motion';
import { AlertTriangle, Coins, Layers, Scale, ShieldCheck, TrendingUp } from 'lucide-react';
import { MEEZAN_SPRING } from '@/components/motion/MeezanMotion';

export type ConceptVisualKey =
  | 'concept_inflation'
  | 'concept_emergency'
  | 'concept_debt'
  | 'concept_stock'
  | 'concept_fund_index'
  | 'concept_invest_vs_spec'
  | 'concept_fundamental_peg'
  | 'concept_market_maker';

export function ConceptVisualCard({ visualKey }: { visualKey: ConceptVisualKey }) {
  if (visualKey === 'concept_inflation') {
    return (
      <motion.div
        initial={{ opacity: 0, y: 10 }}
        animate={{ opacity: 1, y: 0 }}
        transition={MEEZAN_SPRING}
        className="mt-5 rounded-2xl overflow-hidden border border-[var(--border)] bg-[#0b1320] text-white"
      >
        <div className="grid grid-cols-1 md:grid-cols-12 items-center">
          <div className="md:col-span-5 h-44 md:h-full bg-[#071019]">
            <img
              src="/learn/inflation-egypt.jpg"
              alt="حماية القوة الشرائية من التضخم"
              className="w-full h-full object-cover"
              onError={(e) => {
                (e.currentTarget as HTMLImageElement).style.display = 'none';
              }}
            />
          </div>
          <div className="md:col-span-7 p-5">
            <strong className="flex items-center gap-2 text-[14px] text-[#e6b85c] mb-3">
              <Coins className="w-4 h-4" />
              <span>أثر التضخم على 100,000 ج.م خلال 3 سنوات</span>
            </strong>
            <svg viewBox="0 0 340 115" style={{ direction: 'ltr' }} className="w-full h-28">
              <rect x="12" y="18" width="135" height="20" rx="6" fill="#334155" />
              <text x="155" y="32" textAnchor="start" fill="#94a3b8" fontSize="10.5">كاش راكد (قيمة تتآكل)</text>
              <rect x="12" y="48" width="165" height="20" rx="6" fill="#0d7a5f" />
              <text x="185" y="62" textAnchor="start" fill="#34d399" fontSize="10.5">صندوق نقدي + ذهب</text>
              <rect x="12" y="78" width="310" height="20" rx="6" fill="#c5963e" />
              <text x="12" y="110" textAnchor="start" fill="#e6b85c" fontSize="10">الأسهم القوية + الذهب تحفظ القوة الشرائية</text>
            </svg>
          </div>
        </div>
      </motion.div>
    );
  }

  if (visualKey === 'concept_emergency') {
    return (
      <motion.div
        initial={{ opacity: 0, y: 10 }}
        animate={{ opacity: 1, y: 0 }}
        transition={MEEZAN_SPRING}
        className="mt-5 rounded-2xl overflow-hidden border border-[var(--border)] bg-[#0b1320] text-white"
      >
        <div className="grid grid-cols-1 md:grid-cols-12 items-center">
          <div className="md:col-span-5 h-44 md:h-full bg-[#071019]">
            <img
              src="/learn/emergency-fund.jpg"
              alt="صندوق الطوارئ"
              className="w-full h-full object-cover"
              onError={(e) => {
                (e.currentTarget as HTMLImageElement).style.display = 'none';
              }}
            />
          </div>
          <div className="md:col-span-7 p-5 space-y-2.5">
            <strong className="flex items-center gap-2 text-[14px] text-[#34d399]">
              <ShieldCheck className="w-4 h-4" />
              <span>هرم الحماية المالية: 3 إلى 6 أشهر مصاريف</span>
            </strong>
            <div className="grid grid-cols-3 gap-2 text-center text-[12px]">
              <div className="p-2.5 rounded-xl bg-white/5 border border-white/10">
                <span className="block text-[#34d399] font-extrabold text-[15px]">3 شهور</span>
                <span className="text-[#cbd5e1]">دخل ثابت</span>
              </div>
              <div className="p-2.5 rounded-xl bg-white/5 border border-white/10">
                <span className="block text-[#e6b85c] font-extrabold text-[15px]">6 شهور</span>
                <span className="text-[#cbd5e1]">عمل حر / متزوج</span>
              </div>
              <div className="p-2.5 rounded-xl bg-white/5 border border-white/10">
                <span className="block text-[#60a5fa] font-extrabold text-[15px]">سيولة يومية</span>
                <span className="text-[#cbd5e1]">صندوق نقدي</span>
              </div>
            </div>
          </div>
        </div>
      </motion.div>
    );
  }

  if (visualKey === 'concept_debt') {
    return (
      <div className="mt-5 grid grid-cols-1 md:grid-cols-2 gap-4">
        <div className="p-5 rounded-2xl bg-[#0b1320] text-white border border-white/10">
          <strong className="block text-[14px] text-[#f87171] mb-2">طريقة الانهيار (Avalanche) — الأوفر مالياً</strong>
          <svg viewBox="0 0 280 95" style={{ direction: 'ltr' }} className="w-full h-24">
            <rect x="14" y="12" width="200" height="20" rx="5" fill="#f87171" />
            <text x="222" y="26" textAnchor="start" fill="#fca5a5" fontSize="10.5">28% بطاقة ائتمان</text>
            <rect x="14" y="40" width="140" height="20" rx="5" fill="#fbbf24" />
            <text x="162" y="54" textAnchor="start" fill="#fde68a" fontSize="10.5">18% قرض شخصي</text>
            <rect x="14" y="68" width="90" height="20" rx="5" fill="#34d399" />
            <text x="112" y="82" textAnchor="start" fill="#a7f3d0" fontSize="10.5">0% قرض عائلي</text>
          </svg>
        </div>
        <div className="p-5 rounded-2xl bg-[#0b1320] text-white border border-white/10">
          <strong className="block text-[14px] text-[#34d399] mb-2">كرة الثلج (Snowball) — الأسرع نفسياً</strong>
          <p className="text-[12.5px] text-[#cbd5e1] leading-relaxed m-0">
            ابدأ بسداد أصغر دين بالكامل أولاً لتحرر قسطه الشهري، ثم حوّل هذا القسط للدين التالي وهكذا حتى تصفير الديون.
          </p>
        </div>
      </div>
    );
  }

  if (visualKey === 'concept_stock' || visualKey === 'concept_fund_index') {
    return (
      <motion.div
        initial={{ opacity: 0, y: 10 }}
        animate={{ opacity: 1, y: 0 }}
        transition={MEEZAN_SPRING}
        className="mt-5 rounded-2xl overflow-hidden border border-[var(--border)] bg-[#0b1320] text-white"
      >
        <div className="grid grid-cols-1 md:grid-cols-12 items-center">
          <div className="md:col-span-5 h-44 md:h-full bg-[#071019]">
            <img
              src="/learn/stocks-funds.jpg"
              alt="الأسهم وصناديق الاستثمار"
              className="w-full h-full object-cover"
              onError={(e) => {
                (e.currentTarget as HTMLImageElement).style.display = 'none';
              }}
            />
          </div>
          <div className="md:col-span-7 p-5">
            <strong className="flex items-center gap-2 text-[14px] text-[#e6b85c] mb-3">
              <Layers className="w-4 h-4" />
              <span>{visualKey === 'concept_stock' ? 'السهم = حصة ملكية حقيقية في شركة' : 'الفرق بين الصندوق النشط وصندوق المؤشر'}</span>
            </strong>
            <div className="grid grid-cols-2 gap-2.5 text-[12.5px]">
              <div className="p-3 rounded-xl bg-white/5 border border-white/10">
                <strong className="block text-[#34d399] mb-1">
                  {visualKey === 'concept_stock' ? 'أرباح موزعة' : 'صندوق المؤشر (EGX33)'}
                </strong>
                <span className="text-[#cbd5e1]">
                  {visualKey === 'concept_stock' ? 'توزيعات نقدية دورية من صافي أرباح الشركة.' : 'ينسخ أداء المؤشر بتكلفة إدارية منخفضة.'}
                </span>
              </div>
              <div className="p-3 rounded-xl bg-white/5 border border-white/10">
                <strong className="block text-[#e6b85c] mb-1">
                  {visualKey === 'concept_stock' ? 'نمو رأسمالي' : 'الصندوق النشط'}
                </strong>
                <span className="text-[#cbd5e1]">
                  {visualKey === 'concept_stock' ? 'ارتفاع سعر السهم مع توسع أرباح الشركة.' : 'مدير محترف يختار الأسهم بهدف التفوق على السوق.'}
                </span>
              </div>
            </div>
          </div>
        </div>
      </motion.div>
    );
  }

  if (visualKey === 'concept_invest_vs_spec') {
    return (
      <div className="mt-5 grid grid-cols-1 md:grid-cols-2 gap-4">
        <div className="p-5 rounded-2xl bg-[#0b1320] text-white border border-[#10b981]/30">
          <strong className="flex items-center gap-1.5 text-[14px] text-[#10b981] mb-2">
            <TrendingUp className="w-4 h-4" />
            <span>الاستثمار (Investor)</span>
          </strong>
          <ul className="text-[12.5px] text-[#cbd5e1] space-y-1.5 pr-4 m-0">
            <li>أفق زمني: 3 إلى 10+ سنوات</li>
            <li>القرار مبني على: الأرباح، القيمة العادلة، والتوزيعات</li>
            <li>تأثير الضوضاء اليومية: منخفض</li>
          </ul>
        </div>
        <div className="p-5 rounded-2xl bg-[#0b1320] text-white border border-[#f87171]/30">
          <strong className="flex items-center gap-1.5 text-[14px] text-[#f87171] mb-2">
            <AlertTriangle className="w-4 h-4" />
            <span>المضاربة السريعة (Speculator)</span>
          </strong>
          <ul className="text-[12.5px] text-[#cbd5e1] space-y-1.5 pr-4 m-0">
            <li>أفق زمني: ساعات أو أيام قليلة</li>
            <li>القرار مبني على: حركة السعر والزخم اللحظي</li>
            <li>بدون وقف خسارة: مخاطرة مرتفعة جداً</li>
          </ul>
        </div>
      </div>
    );
  }

  if (visualKey === 'concept_fundamental_peg') {
    return (
      <div className="mt-5 p-5 rounded-2xl bg-[#0b1320] text-white border border-white/10">
        <strong className="flex items-center gap-2 text-[14px] text-[#e6b85c] mb-3">
          <Scale className="w-4 h-4" />
          <span>قاعدة مضاعف النمو (PEG = P/E ÷ Growth%)</span>
        </strong>
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-3 text-[12.5px]">
          <div className="p-3 rounded-xl bg-[#10b981]/15 border border-[#10b981]/30">
            <strong className="block text-[#10b981] num-ltr">PEG &lt; 1.0</strong>
            <span className="text-[#cbd5e1]">فرصة جذابة: نمو الأرباح يسبق سعر السهم.</span>
          </div>
          <div className="p-3 rounded-xl bg-[#fbbf24]/15 border border-[#fbbf24]/30">
            <strong className="block text-[#fbbf24] num-ltr">PEG ≈ 1.0</strong>
            <span className="text-[#cbd5e1]">تقييم عادل متوازن مع النمو المتوقع.</span>
          </div>
          <div className="p-3 rounded-xl bg-[#f87171]/15 border border-[#f87171]/30">
            <strong className="block text-[#f87171] num-ltr">PEG &gt; 2.0</strong>
            <span className="text-[#cbd5e1]">سعر مرتفع مقارنة بوتيرة النمو الحالية.</span>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="mt-5 p-5 rounded-2xl bg-[#0b1320] text-white border border-white/10">
      <strong className="block text-[14px] text-[#e6b85c] mb-3">
        دورة سيولة صانع السوق (التجميع ← الانطلاق ← التصريف)
      </strong>
      <svg viewBox="0 0 420 110" style={{ direction: 'ltr' }} className="w-full h-28">
        <path
          d="M 18 85 L 95 85 L 125 82 L 195 30 L 285 28 L 315 36 L 395 82"
          fill="none"
          stroke="#10b981"
          strokeWidth="3"
        />
        <rect x="20" y="72" width="90" height="22" rx="4" fill="#10b981" fillOpacity="0.16" />
        <text x="65" y="18" textAnchor="middle" fill="#34d399" fontSize="10.5" fontWeight="bold">1. التجميع (Accumulation)</text>
        <text x="170" y="60" textAnchor="middle" fill="#e6b85c" fontSize="10.5" fontWeight="bold">2. الانطلاق</text>
        <text x="275" y="18" textAnchor="middle" fill="#f87171" fontSize="10.5" fontWeight="bold">3. التصريف (Distribution)</text>
      </svg>
    </div>
  );
}
