'use client';

import React from 'react';
import Link from 'next/link';
import { useAppSettings } from '@/lib/useAppSettings';
import { BrandLogo } from './BrandLogo';

export function SiteFooter() {
  const { locale } = useAppSettings();
  const isAr = locale === 'ar';

  return (
    <footer className="bg-[#06281E] text-[15px] text-[#B9D9CD]">
      <div className="meezan-wrap flex flex-col gap-6 py-8 md:flex-row md:flex-wrap md:items-center md:justify-between">
        <div className="flex flex-wrap items-center gap-x-8 gap-y-3">
          <Link
            href="/"
            className="inline-flex min-h-[44px] items-center gap-3 font-heading text-[20px] font-semibold text-white"
          >
            <BrandLogo size={21} />
            <span>{isAr ? 'ميزان' : 'Meezan'}</span>
          </Link>

          <nav
            aria-label={isAr ? 'روابط التذييل' : 'Footer navigation'}
            className="flex flex-wrap items-center gap-x-6 gap-y-2 text-[15px] font-medium text-[#D3EAE1]"
          >
            <Link
              href="/markets"
              className="inline-flex min-h-[44px] items-center transition-colors hover:text-white"
            >
              {isAr ? 'الأسواق' : 'Markets'}
            </Link>
            <Link
              href="/learn"
              className="inline-flex min-h-[44px] items-center transition-colors hover:text-white"
            >
              {isAr ? 'الأكاديمية' : 'Academy'}
            </Link>
            <Link
              href="/privacy"
              className="inline-flex min-h-[44px] items-center transition-colors hover:text-white"
            >
              {isAr ? 'الخصوصية' : 'Privacy'}
            </Link>
            <Link
              href="/terms"
              className="inline-flex min-h-[44px] items-center transition-colors hover:text-white"
            >
              {isAr ? 'الشروط والأحكام' : 'Terms'}
            </Link>
          </nav>
        </div>

        <p className="max-w-2xl leading-relaxed text-[#B9D9CD]">
          {isAr
            ? 'ميزان أداة تحليل وتخطيط مالي، ومش توصية بشراء أو بيع. أرقام المرتب والمصاريف أمثلة.'
            : 'Meezan is a financial analysis and planning tool, not buy or sell advice. Salary and expense figures are illustrative examples.'}
        </p>
      </div>
    </footer>
  );
}
