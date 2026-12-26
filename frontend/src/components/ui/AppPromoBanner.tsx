'use client';

import React, { useState } from 'react';
import { useAppSettings } from '@/lib/useAppSettings';

export interface AppPromoBannerProps {
  title: string;
  subtitle: string;
}

export function AppPromoBanner({ title, subtitle }: AppPromoBannerProps) {
  const { locale } = useAppSettings();
  const isAr = locale === 'ar';
  const [clicked, setClicked] = useState(false);

  return (
    <section
      aria-label={title}
      className="rounded-[28px] bg-[#06281E] p-6 text-white sm:p-8 md:p-10"
    >
      <div className="flex flex-col items-start justify-between gap-6 md:flex-row md:items-center">
        <div className="max-w-xl space-y-2">
          <h2 className="font-heading text-[24px] font-semibold leading-snug text-white sm:text-[30px]">
            {title}
          </h2>
          <p className="text-[16px] leading-relaxed text-[#C7E2D7] sm:text-[18px]">
            {subtitle}
          </p>
        </div>

        <div className="shrink-0">
          <button
            type="button"
            onClick={() => setClicked(true)}
            aria-label={isAr ? 'Google Play، قريب' : 'Google Play, coming soon'}
            className="meezan-play-btn"
          >
            <svg viewBox="0 0 34 38" aria-hidden="true">
              <path d="M2 1.500v35L19 19z" fill="#00C3FF" />
              <path d="M2 1.500L19 19l6-6z" fill="#00E676" />
              <path d="M2 36.500L19 19l6 6z" fill="#FF3A44" />
              <path
                d="M25 13l8 4.500c1.300.8 1.300 2.200 0 3L25 25l-6-6z"
                fill="#FFD400"
              />
            </svg>
            <span>
              <small>GET IT ON</small>
              <b>Google Play</b>
            </span>
          </button>
          <p
            className="mt-2.5 text-[14px] font-semibold text-[#6EE7B7]"
            role="status"
          >
            {clicked
              ? isAr
                ? 'لسه منزلش. قريب جداً على Google Play.'
                : 'Not out yet. Launching soon on Google Play.'
              : isAr
                ? 'قريب على Google Play'
                : 'Coming soon on Google Play'}
          </p>
        </div>
      </div>
    </section>
  );
}
