'use client';

import React, { useState } from 'react';
import { useAppSettings } from '@/lib/useAppSettings';

export function GooglePlayButton() {
  const { locale } = useAppSettings();
  const isAr = locale === 'ar';
  const [clicked, setClicked] = useState(false);

  return (
    <div>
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
        className="mt-2.5 min-h-[1.65em] text-[15px] font-semibold sm:text-[16px]"
        role="status"
      >
        {clicked ? (
          isAr ? (
            <>
              لسه منزلش. لحد ما ينزل، شوف{' '}
              <a
                href="#said"
                className="underline underline-offset-[5px]"
              >
                الأرقام بتقول إيه
              </a>
              .
            </>
          ) : (
            <>
              Not out yet. Until it launches, see{' '}
              <a
                href="#said"
                className="underline underline-offset-[5px]"
              >
                what the numbers say
              </a>
              .
            </>
          )
        ) : isAr ? (
          'قريب على Google Play'
        ) : (
          'Coming soon on Google Play'
        )}
      </p>
    </div>
  );
}
