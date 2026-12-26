'use client';

import React, { useMemo, useState } from 'react';
import Link from 'next/link';
import { ChevronRight, Search } from 'lucide-react';
import { AppPromoBanner } from '@/components/ui/AppPromoBanner';
import { Num } from '@/components/ui/Num';
import { SiteFooter } from '@/components/ui/SiteFooter';
import { SiteHeader } from '@/components/ui/SiteHeader';
import { GLOSSARY_TERMS } from '../data/glossaryData';
import type { GlossaryCategory } from '../data/types';

const CATEGORIES: { id: GlossaryCategory | 'all'; label: string }[] = [
  { id: 'all', label: 'كل المصطلحات' },
  { id: 'planning', label: 'التخطيط والميزانية' },
  { id: 'banking', label: 'البنوك والقروض' },
  { id: 'investing', label: 'البورصة والصناديق' },
  { id: 'valuation', label: 'التقييم والمضاعفات' },
  { id: 'shariah', label: 'الشريعة والزكاة' },
];

export function GlossaryView() {
  const [query, setQuery] = useState('');
  const [category, setCategory] = useState<GlossaryCategory | 'all'>('all');
  const [openId, setOpenId] = useState<string | null>(GLOSSARY_TERMS[0]?.id ?? null);

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    return GLOSSARY_TERMS.filter((item) => {
      if (category !== 'all' && item.category !== category) return false;
      if (!q) return true;
      return (
        item.term.toLowerCase().includes(q) ||
        item.enTerm.toLowerCase().includes(q) ||
        item.shortAnswer.toLowerCase().includes(q) ||
        item.egpExample.toLowerCase().includes(q)
      );
    });
  }, [query, category]);

  return (
    <div className="min-h-screen bg-white text-[#06150F]">
      <SiteHeader active="learn" />

      <main className="pb-16 pt-6">
        <div className="meezan-wrap space-y-8">
          <Link
            href="/learn"
            className="inline-flex min-h-[42px] items-center gap-1 text-[15px] font-semibold text-[#06150F]/70 hover:text-[#06281E]"
          >
            <ChevronRight size={18} aria-hidden="true" />
            <span>العودة إلى الأكاديمية</span>
          </Link>

          <header className="max-w-3xl space-y-3">
            <p className="font-heading text-[14px] font-semibold text-[#0A6B4C]">
              القاموس المالي المصري · <Num>{GLOSSARY_TERMS.length}</Num> مصطلح
            </p>
            <h1 className="font-heading text-[34px] font-semibold leading-tight text-[#06150F] sm:text-[50px]">
              كل مصطلح مالي بالبلدي، وبمثال بالجنيه المصري.
            </h1>
            <p className="text-[17px] leading-relaxed text-[#06150F]/75 sm:text-[19px]">
              من الفايدة الثابتة والمتناقصة (APR) لحد أذون الخزانة، القيمة العادلة، التطهير،
              وقاعدة الـ 4% — بدون كلام كتب معقد.
            </p>
          </header>

          <div className="space-y-4">
            <div className="relative flex items-center">
              <Search
                size={20}
                aria-hidden="true"
                className="pointer-events-none absolute start-4 text-[#06150F]/50"
              />
              <label htmlFor="glossary-search" className="sr-only">
                ابحث في القاموس المالي
              </label>
              <input
                id="glossary-search"
                type="search"
                value={query}
                onChange={(e) => setQuery(e.target.value)}
                placeholder="ابحث عن مصطلح (مثل: APR، أذون، DTI، P/E، زكاة)..."
                className="min-h-[54px] w-full rounded-full border border-[#C4D3CB] bg-[#EFF5F1] pe-6 ps-12 text-[16px] text-[#06150F] placeholder:text-[#43534B] focus:border-[#06281E] focus:bg-white focus:outline-none"
              />
            </div>

            <div className="flex gap-2 overflow-x-auto pb-1" role="group" aria-label="تصنيف المصطلحات">
              {CATEGORIES.map((cat) => {
                const active = category === cat.id;
                return (
                  <button
                    key={cat.id}
                    type="button"
                    onClick={() => setCategory(cat.id)}
                    aria-pressed={active}
                    className={`min-h-[42px] shrink-0 rounded-full px-4 text-[14px] font-semibold transition-colors ${
                      active
                        ? 'bg-[#06281E] text-white'
                        : 'bg-[#EFF5F1] text-[#06150F] hover:bg-[#E2ECE6]'
                    }`}
                  >
                    {cat.label}
                  </button>
                );
              })}
            </div>
          </div>

          {/* Bold Accordion matching the landing page's "الكل بينصحك" section */}
          {filtered.length === 0 ? (
            <div className="rounded-[28px] border border-[#C4D3CB] bg-[#EFF5F1] p-8 text-center text-[16px] text-[#06150F]/75">
              مفيش مصطلح مطابق لبحثك حالياً. جرّب كلمة تانية.
            </div>
          ) : (
            <div className="border-b-2 border-[#06150F]">
              {filtered.map((item) => {
                const isOpen = openId === item.id;
                return (
                  <div key={item.id} className="border-t-2 border-[#06150F]">
                    <button
                      type="button"
                      aria-expanded={isOpen}
                      aria-controls={`glossary-panel-${item.id}`}
                      onClick={() => setOpenId(isOpen ? null : item.id)}
                      className="flex min-h-[76px] w-full items-center justify-between gap-4 py-5 text-start transition-opacity hover:opacity-80"
                    >
                      <div className="space-y-1">
                        <span className="block font-heading text-[20px] font-semibold leading-snug text-[#06150F] sm:text-[24px]">
                          {item.term}
                        </span>
                        <span className="block text-[14px] font-medium text-[#43534B]">
                          <Num>{item.enTerm}</Num>
                        </span>
                      </div>

                      <span
                        aria-hidden="true"
                        className="relative inline-flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-[#EFF5F1]"
                      >
                        <svg width="18" height="18" viewBox="0 0 18 18" fill="none">
                          <rect x="2" y="8" width="14" height="2" rx="1" fill="#06150F" />
                          <rect
                            x="8"
                            y="2"
                            width="2"
                            height="14"
                            rx="1"
                            fill="#06150F"
                            className="landing-acc-vbar"
                          />
                        </svg>
                      </span>
                    </button>

                    <div
                      id={`glossary-panel-${item.id}`}
                      className={`landing-acc-panel ${isOpen ? 'on' : ''}`}
                    >
                      <div className="pb-6">
                        <div className="space-y-4 pe-2">
                          <p className="text-[18px] font-semibold leading-relaxed text-[#06281E]">
                            {item.shortAnswer}
                          </p>
                          <p className="text-[16px] leading-relaxed text-[#06150F]/80">
                            {item.details}
                          </p>
                          <div className="rounded-[22px] bg-[#EFF5F1] p-4 sm:p-5">
                            <span className="block font-heading text-[13px] font-semibold text-[#0A6B4C]">
                              مثال بالأرقام بالجنيه المصري
                            </span>
                            <p className="mt-1.5 text-[16px] font-medium leading-relaxed text-[#06150F]">
                              {item.egpExample}
                            </p>
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                );
              })}
            </div>
          )}

          <AppPromoBanner
            title="مش محتاج تحسب المعادلات دي بإيدك"
            subtitle="تطبيق ميزان فيه حاسبات جاهزة للـ APR الحقيقي، أذون الخزانة، التطهير، الزكاة، وقرارات الكاش مقابل التقسيط بأرقامك."
          />
        </div>
      </main>

      <SiteFooter />
    </div>
  );
}
