'use client';

import React from 'react';
import Link from 'next/link';
import { useAppSettings } from '@/lib/useAppSettings';
import { BrandLogo } from './BrandLogo';

export interface SiteHeaderProps {
  active?: 'home' | 'markets' | 'learn';
  dark?: boolean;
  hideCta?: boolean;
  onGetAppClick?: () => void;
}

export function SiteHeader({
  active,
  dark = false,
  hideCta = false,
  onGetAppClick,
}: SiteHeaderProps) {
  const { locale, toggleLocale } = useAppSettings();
  const isAr = locale === 'ar';

  return (
    <header
      className={`meezan-site-header relative z-30 transition-colors duration-400 ${
        dark ? 'text-white' : 'text-[#06150F]'
      }`}
    >
      <div className="meezan-wrap flex items-center gap-4 py-4 sm:gap-8 sm:py-6 md:gap-11">
        <Link
          href="/"
          aria-current={active === 'home' ? 'page' : undefined}
          className="inline-flex min-h-[48px] shrink-0 items-center gap-3 font-heading text-[22px] font-semibold tracking-tight sm:text-[24px]"
        >
          <BrandLogo size={27} />
          <span>{isAr ? 'ميزان' : 'Meezan'}</span>
        </Link>

        <nav
          aria-label={isAr ? 'القائمة الرئيسية' : 'Main navigation'}
          className="flex items-center gap-4 text-[16px] font-medium sm:gap-9 sm:text-[17px]"
        >
          <Link
            href="/learn"
            aria-current={active === 'learn' ? 'page' : undefined}
            className={`inline-flex min-h-[48px] items-center transition-opacity hover:opacity-75 ${
              active === 'learn'
                ? 'underline decoration-2 underline-offset-8'
                : ''
            }`}
          >
            {isAr ? 'الأكاديمية' : 'Academy'}
          </Link>
          <Link
            href="/markets"
            aria-current={active === 'markets' ? 'page' : undefined}
            className={`inline-flex min-h-[48px] items-center transition-opacity hover:opacity-75 ${
              active === 'markets'
                ? 'underline decoration-2 underline-offset-8'
                : ''
            }`}
          >
            {isAr ? 'الأسواق' : 'Markets'}
          </Link>
        </nav>

        <div className="ms-auto flex items-center gap-2 sm:gap-3">
          <button
            type="button"
            onClick={toggleLocale}
            aria-label={isAr ? 'Switch language to English' : 'تبديل اللغة إلى العربية'}
            className={`inline-flex min-h-[44px] min-w-[44px] items-center justify-center rounded-full border px-3 text-[14px] font-semibold transition-colors ${
              dark
                ? 'border-white/25 bg-white/10 text-white hover:bg-white/20'
                : 'border-[#06150F]/15 bg-black/5 text-[#06150F] hover:bg-black/10'
            }`}
          >
            {isAr ? 'EN' : 'عربي'}
          </button>

          {!hideCta &&
            (onGetAppClick ? (
              <button
                type="button"
                onClick={onGetAppClick}
                className={`meezan-header-cta hidden min-h-[50px] items-center justify-center rounded-full px-6 font-heading text-[17px] font-semibold transition-all duration-300 active:scale-[0.97] sm:inline-flex ${
                  dark
                    ? 'bg-white text-[#06150F] hover:bg-white/90'
                    : 'bg-[#06150F] text-white hover:bg-[#06281E]'
                }`}
              >
                {isAr ? 'حمّل الأبلكيشن' : 'Get the app'}
              </button>
            ) : (
              <Link
                href="/#get"
                className={`meezan-header-cta hidden min-h-[50px] items-center justify-center rounded-full px-6 font-heading text-[17px] font-semibold transition-all duration-300 active:scale-[0.97] sm:inline-flex ${
                  dark
                    ? 'bg-white text-[#06150F] hover:bg-white/90'
                    : 'bg-[#06150F] text-white hover:bg-[#06281E]'
                }`}
              >
                {isAr ? 'حمّل الأبلكيشن' : 'Get the app'}
              </Link>
            ))}
        </div>
      </div>
    </header>
  );
}
